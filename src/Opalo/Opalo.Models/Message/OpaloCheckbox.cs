using System;

namespace Opalo.Models.Message
{
    [Serializable]
    public class OpaloCheckbox : IpcMessage
    {
        public string Name { get; set; }
        public bool Value { get; set; }
        public OpaloCheckbox() : base(MessageType.lp_chekbox)
        {
        }
    }
}
