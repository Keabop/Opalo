using System;

namespace Opalo.Models.Message
{
    [Serializable]
    public class OpaloCloseCmd : IpcMessage
    {
        public OpaloCloseCmd() : base(MessageType.cmd_close)
        {
        }
    }
}
