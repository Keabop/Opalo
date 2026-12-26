using System;

namespace Opalo.Models.Message
{
    [Serializable]
    public class OpaloVolumeCmd : IpcMessage
    {
        public int Volume { get; set; }
        public OpaloVolumeCmd() : base(MessageType.cmd_volume)
        {
        }
    }
}
