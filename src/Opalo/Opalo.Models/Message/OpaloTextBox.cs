using System;

namespace Opalo.Models.Message
{
    [Serializable]
    public class OpaloTextBox : IpcMessage
    {
        public string Name { get; set; }
        public string Value { get; set; }
        public OpaloTextBox() : base(MessageType.lp_textbox)
        {
        }
    }
}
