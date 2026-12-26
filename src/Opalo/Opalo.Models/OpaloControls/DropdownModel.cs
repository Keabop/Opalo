using Newtonsoft.Json;

namespace Opalo.Models.OpaloControls
{
    public class DropdownModel : ControlModel, IDropdownItem
    {
        [JsonProperty("value")]
        public int Value { get; set; }

        [JsonProperty("items")]
        public string[] Items { get; set; }

        public DropdownModel() : base("dropdown") { }
    }
}
