using Newtonsoft.Json;

namespace Opalo.Models.OpaloControls
{
    public class CheckboxModel : ControlModel
    {
        [JsonProperty("value")]
        public bool Value { get; set; }

        public CheckboxModel() : base("checkbox") { }
    }
}
