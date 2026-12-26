using System;

namespace Opalo.Models.Message
{
    [Serializable]
    public class OpaloColorPicker : IpcMessage
    {
        public string Name { get; set; }
        public string Value { get; set; }
        public OpaloColorPicker() : base(MessageType.lp_cpicker)
        {
        }
    }
}
