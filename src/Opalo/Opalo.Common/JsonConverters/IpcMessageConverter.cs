using System;
using Opalo.Models.Message;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Opalo.Common.JsonConverters
{
    public class IpcMessageConverter : JsonConverter
    {
        public override bool CanConvert(Type objectType)
        {
            return objectType == typeof(IpcMessage);
        }

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            JObject jo = JObject.Load(reader);
            return (MessageType)jo["Type"].Value<int>() switch
            {
                MessageType.cmd_reload => jo.ToObject<OpaloReloadCmd>(serializer),
                MessageType.cmd_close => jo.ToObject<OpaloCloseCmd>(serializer),
                MessageType.cmd_screenshot => jo.ToObject<OpaloScreenshotCmd>(serializer),
                MessageType.cmd_suspend => jo.ToObject<OpaloSuspendCmd>(serializer),
                MessageType.cmd_resume => jo.ToObject<OpaloResumeCmd>(serializer),
                MessageType.cmd_volume => jo.ToObject<OpaloVolumeCmd>(serializer),
                MessageType.lsp_perfcntr => jo.ToObject<OpaloSystemInformation>(serializer),
                MessageType.lsp_nowplaying => jo.ToObject<OpaloSystemNowPlaying>(serializer),
                MessageType.lp_slider => jo.ToObject<OpaloSlider>(serializer),
                MessageType.lp_textbox => jo.ToObject<OpaloTextBox>(serializer),
                MessageType.lp_dropdown => jo.ToObject<OpaloDropdown>(serializer),
                MessageType.lp_fdropdown => jo.ToObject<OpaloFolderDropdown>(serializer),
                MessageType.lp_button => jo.ToObject<OpaloButton>(serializer),
                MessageType.lp_cpicker => jo.ToObject<OpaloColorPicker>(serializer),
                MessageType.lp_chekbox => jo.ToObject<OpaloCheckbox>(serializer),
                MessageType.msg_console => jo.ToObject<OpaloMessageConsole>(serializer),
                MessageType.msg_hwnd => jo.ToObject<OpaloMessageHwnd>(serializer),
                MessageType.msg_screenshot => jo.ToObject<OpaloMessageScreenshot>(serializer),
                MessageType.msg_wploaded => jo.ToObject<OpaloMessageWallpaperLoaded>(serializer),
                MessageType.lp_dropdown_scaler => jo.ToObject<OpaloDropdownScaler>(serializer),
                _ => null,
            };
        }

        public override bool CanWrite
        {
            get { return false; }
        }

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            throw new NotImplementedException();
        }
    }
}
