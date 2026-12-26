using Newtonsoft.Json;

namespace Opalo.Models.OpaloControls
{
    public class TextboxModel : ControlModel
    {
        [JsonProperty("value")]
        public string Value { get; set; }

        public TextboxModel() : base("textbox") { }
    }
}
