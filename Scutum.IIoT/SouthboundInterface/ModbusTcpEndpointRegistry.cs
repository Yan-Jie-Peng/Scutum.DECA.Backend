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
            public readonly object SyncRoot = new();
            public Socket? Socket;
            public int ActiveInstances;
            public ushort TransactionId = 1;
        }

        private static readonly ConcurrentDictionary<string, EndpointState> Endpoints = new();

        private static string Key(string ip, int port) => $"{ip}:{port}";

        private static EndpointState GetOrCreate(string ip, int port) =>
            Endpoints.GetOrAdd(Key(ip, port), _ => new EndpointState());

        public static object GetSyncRoot(string ip, int port) => GetOrCreate(ip, port).SyncRoot;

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

        public static ushort NextTransactionId(string ip, int port)
        {
            var state = GetOrCreate(ip, port);
            lock (state.SyncRoot)
            {
                if (state.TransactionId == 0)
                {
                    state.TransactionId = 1;
                }

                return state.TransactionId++;
            }
        }

        /// <summary>
        /// 在端点锁内建立或复用连接。
        /// </summary>
        public static bool TryEnsureConnected(string ip, int port, out Socket? socket)
        {
            var state = GetOrCreate(ip, port);
            lock (state.SyncRoot)
            {
                if (state.Socket != null && state.Socket.Connected)
                {
                    socket = state.Socket;
                    return true;
                }

                CloseSocketInternal(state);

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
                    state.Socket = newSocket;
                    socket = newSocket;
                    return newSocket.Connected;
                }
                catch
                {
                    CloseSocketInternal(state);
                    socket = null;
                    return false;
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

            try
            {
                if (socket.Connected)
                {
                    socket.Shutdown(SocketShutdown.Both);
                }
            }
            catch
            {
            }

            try
            {
                socket.Close();
            }
            catch
            {
            }

            try
            {
                socket.Dispose();
            }
            catch
            {
            }
        }
    }
}
