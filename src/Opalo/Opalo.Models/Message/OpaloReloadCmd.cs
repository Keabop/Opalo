using System;

namespace Opalo.Models.Message
{
    [Serializable]
    public class OpaloReloadCmd : IpcMessage
    {
        public OpaloReloadCmd() : base(MessageType.cmd_reload)
        {
        }
    }
}
