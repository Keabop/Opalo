using System;

namespace Opalo.Models.Message
{
    [Serializable]
    public class OpaloButton : IpcMessage
    {
        public string Name { get; set; }
        public bool IsDefault { get; set; }
        public OpaloButton() : base(MessageType.lp_button)
        {
        }
    }
}
