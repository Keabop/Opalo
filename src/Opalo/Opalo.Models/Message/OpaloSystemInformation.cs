using Opalo.Models.Services;
using System;

namespace Opalo.Models.Message
{
    [Serializable]
    public class OpaloSystemInformation : IpcMessage
    {
        public HardwareUsageEventArgs Info { get; set; }
        public OpaloSystemInformation() : base(MessageType.cmd_reload)
        {
        }
    }
}
