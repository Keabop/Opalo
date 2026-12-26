using System;

namespace Opalo.Models.Message
{
    [Serializable]
    public class OpaloMessageHwnd : IpcMessage
    {
        public long Hwnd { get; set; }
        public OpaloMessageHwnd() : base(MessageType.msg_hwnd)
        {
        }
    }
}
