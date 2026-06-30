namespace Scutum.IIoT.Helpers
{
    /// <summary>
    /// 通用操作结果（含通信错误标记）。
    /// </summary>
    public class ResultInfomation<T>
    {
        public bool IsSucceed { get; set; } = false;
        public bool IsCommunicationError { get; set; } = false;
        public short Code { get; set; } = 0;
        public string Message { get; set; } = "";
        public T Result { get; set; }
    }
}
