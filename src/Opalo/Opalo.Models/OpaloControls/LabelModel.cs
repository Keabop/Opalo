using Newtonsoft.Json;

namespace Opalo.Models.OpaloControls
{
    public class LabelModel : ControlModel
    {
        [JsonProperty("value")]
        public string Value { get; set; }

        public LabelModel() : base("label") { }
    }
}
