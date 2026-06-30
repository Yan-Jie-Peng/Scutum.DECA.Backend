using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;

namespace Scutum.IIoT.SouthboundInterface
{
    /// <summary>
    /// 同一 IP:Port 共享一条 Modbus TCP 连接与事务号，避免多设备实例互踢连接。
    /// </summary>
    internal static class ModbusTcpEndpointRegistry
    {
        public const int SocketTimeoutMs = 10000;

        private sealed class EndpointState
        {
            /// <summary>保护 ActiveInstances、Socket 赋值/关闭等共享状态的轻量锁。</summary>
            public readonly object SyncRoot = new();
            /// <summary>
            /// 串行化同端点的 Socket I/O（Send/Receive），避免多设备实例并发操作同一 Socket 导致响应交叉错乱。
            /// 与 SyncRoot 完全分离，保证 HandleCycleConnectionHealth 等状态更新不被 I/O 阻塞。
            /// </summary>
            public readonly SemaphoreSlim IoGate = new(1, 1);
            public Socket? Socket;
            public int ActiveInstances;
            /// <summary>使用 int + Interlocked 替代 ushort + lock，实现无锁原子递增。</summary>
            public int TransactionId = 1;
        }

        private static readonly ConcurrentDictionary<string, EndpointState> Endpoints = new();

        private static string Key(string ip, int port) => $"{ip}:{port}";

        private static EndpointState GetOrCreate(string ip, int port) =>
            Endpoints.GetOrAdd(Key(ip, port), _ => new EndpointState());

        public static object GetSyncRoot(string ip, int port) => GetOrCreate(ip, port).SyncRoot;

        public static SemaphoreSlim GetIoGate(string ip, int port) => GetOrCreate(ip, port).IoGate;

        public static void RegisterInstance(string ip, int port)
        {
            var state = GetOrCreate(ip, port);
            lock (state.SyncRoot)
            {
                state.ActiveInstances++;
            }
        }

        public static void UnregisterInstance(string ip, int port)
        {
            var key = Key(ip, port);
            if (!Endpoints.TryGetValue(key, out var state))
            {
                return;
            }

            lock (state.SyncRoot)
            {
                if (state.ActiveInstances > 0)
                {
                    state.ActiveInstances--;
                }

                if (state.ActiveInstances <= 0)
                {
                    CloseSocketInternal(state);
                    Endpoints.TryRemove(key, out _);
                }
            }
        }

        /// <summary>
        /// 无锁原子递增事务标识符。ushort 范围 1~65535，0 无效（Modbus 协议约定）。
        /// 使用 int + Interlocked 实现，不再持有 SyncRoot 锁。
        /// </summary>
        public static ushort NextTransactionId(string ip, int port)
        {
            var state = GetOrCreate(ip, port);
            int newId = Interlocked.Increment(ref state.TransactionId);
            if ((newId & 0xFFFF) == 0)
            {
                Interlocked.CompareExchange(ref state.TransactionId, 1, newId);
            }
            return (ushort)(newId & 0xFFFF);
        }

        /// <summary>
        /// 获取或建立连接。Socket.Connect 阻塞 I/O 在锁外执行，锁内仅做原子性赋值。
        /// </summary>
        public static bool TryEnsureConnected(string ip, int port, out Socket? socket)
        {
            var state = GetOrCreate(ip, port);

            // 快速路径：已有可用连接（轻量锁，仅读取 Socket 引用）
            lock (state.SyncRoot)
            {
                if (state.Socket != null && state.Socket.Connected)
                {
                    socket = state.Socket;
                    return true;
                }
            }

            // 重连路径：在锁外执行阻塞 I/O（Socket.Connect 最长 10s）
            try
            {
                var endpointIp = IPAddress.Parse(ip);
                var newSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp)
                {
                    SendTimeout = SocketTimeoutMs,
                    ReceiveTimeout = SocketTimeoutMs,
                    NoDelay = true
                };
                newSocket.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.KeepAlive, true);
                newSocket.Connect(new IPEndPoint(endpointIp, port));

                // 连接成功后，原子性赋值；若其他线程已抢先连接成功则丢弃当前连接
                lock (state.SyncRoot)
                {
                    if (state.Socket != null && state.Socket.Connected)
                    {
                        CloseSocket(newSocket);
                        socket = state.Socket;
                        return true;
                    }

                    CloseSocketInternal(state);
                    state.Socket = newSocket;
                    socket = newSocket;
                    return true;
                }
            }
            catch
            {
                lock (state.SyncRoot)
                {
                    socket = state.Socket;
                    return socket != null && socket.Connected;
                }
            }
        }

        public static void CloseEndpoint(string ip, int port)
        {
            if (!Endpoints.TryGetValue(Key(ip, port), out var state))
            {
                return;
            }

            lock (state.SyncRoot)
            {
                CloseSocketInternal(state);
            }
        }

        private static void CloseSocketInternal(EndpointState state)
        {
            if (state.Socket == null)
            {
                return;
            }

            var socket = state.Socket;
            state.Socket = null;

            CloseSocket(socket);
        }

        private static void CloseSocket(Socket? s)
        {
            if (s == null)
            {
                return;
            }

            try
            {
                if (s.Connected)
                {
                    s.Shutdown(SocketShutdown.Both);
                }
            }
            catch
            {
            }

            try
            {
                s.Close();
            }
            catch
            {
            }

            try
            {
                s.Dispose();
            }
            catch
            {
            }
        }
    }
}
