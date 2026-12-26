using Opalo.Models.Services;
using System;

namespace Opalo.Models.Message
{
    [Serializable]
    public class OpaloSystemNowPlaying : IpcMessage
    {
        public NowPlayingEventArgs Info { get; set; }
        public OpaloSystemNowPlaying() : base(MessageType.lsp_nowplaying)
        {
        }
    }
}
