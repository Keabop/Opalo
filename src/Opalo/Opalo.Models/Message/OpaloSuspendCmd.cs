using System;

namespace Opalo.Models.Message
{
    [Serializable]
    public class OpaloSuspendCmd : IpcMessage
    {
        public OpaloSuspendCmd() : base(MessageType.cmd_suspend)
        {
        }
    }
}
