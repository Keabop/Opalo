using System;

namespace Opalo.Models.Message
{
    [Serializable]
    public class OpaloDropdown : IpcMessage
    {
        public string Name { get; set; }
        public int Value { get; set; }
        public OpaloDropdown() : base(MessageType.lp_dropdown)
        {
        }
    }
}
