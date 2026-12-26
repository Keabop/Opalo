using Newtonsoft.Json;

namespace Opalo.Models.OpaloControls
{
    public class ColorPickerModel : ControlModel
    {
        [JsonProperty("value")]
        public string Value { get; set; }

        public ColorPickerModel() : base("color") { }
    }
}
