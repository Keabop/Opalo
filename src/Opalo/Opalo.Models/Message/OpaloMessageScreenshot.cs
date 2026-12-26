using System;

namespace Opalo.Models.Message
{
    [Serializable]
    public class OpaloMessageScreenshot : IpcMessage
    {
        public string FileName { get; set; }
        public bool Success { get; set; }
        public OpaloMessageScreenshot() : base(MessageType.msg_screenshot)
        {
        }
    }
}
