using System;

namespace Opalo.Models.Message
{
    [Serializable]
    public class OpaloResumeCmd : IpcMessage
    {
        public OpaloResumeCmd() : base(MessageType.cmd_resume)
        {
        }
    }
}
