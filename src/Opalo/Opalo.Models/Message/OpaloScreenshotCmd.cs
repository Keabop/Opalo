using System;

namespace Opalo.Models.Message
{
    [Serializable]
    public class OpaloScreenshotCmd : IpcMessage
    {
        public ScreenshotFormat Format { get; set; }
        public string FilePath { get; set; }
        public uint Delay { get; set; }
        public OpaloScreenshotCmd() : base(MessageType.cmd_screenshot)
        {
        }
    }
}
