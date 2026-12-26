using System;

namespace Opalo.Models.Message
{
    [Serializable]
    public class OpaloDropdownScaler : IpcMessage
    {
        public string Name { get; set; }
        public int Value { get; set; }
        public OpaloDropdownScaler() : base(MessageType.lp_dropdown_scaler)
        {
        }
    }
}
