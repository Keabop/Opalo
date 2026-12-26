using System;

namespace Opalo.Models.Message
{
    [Serializable]
    public class OpaloMessageConsole : IpcMessage
    {
        public string Message { get; set; }
        public ConsoleMessageType Category { get; set; }
        public OpaloMessageConsole() : base(MessageType.msg_console)
        {
        }
    }
}
