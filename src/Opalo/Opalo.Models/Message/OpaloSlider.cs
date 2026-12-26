using System;

namespace Opalo.Models.Message
{
    [Serializable]
    public class OpaloSlider : IpcMessage
    {
        public string Name { get; set; }
        public double Value { get; set; }
        public double Step { get; set; }
        public OpaloSlider() : base(MessageType.lp_slider)
        {
        }
    }
}
