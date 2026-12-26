using System;

namespace Opalo.Models.Message
{
    [Serializable]
    public class OpaloMessageWallpaperLoaded : IpcMessage
    {
        public bool Success { get; set; }
        public OpaloMessageWallpaperLoaded() : base(MessageType.msg_wploaded)
        {
        }
    }
}
