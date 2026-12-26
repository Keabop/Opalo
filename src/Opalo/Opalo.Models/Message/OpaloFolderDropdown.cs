using System;

namespace Opalo.Models.Message
{
    [Serializable]
    public class OpaloFolderDropdown : IpcMessage
    {
        public string Name { get; set; }
        public string Value { get; set; }
        public OpaloFolderDropdown() : base(MessageType.lp_fdropdown)
        {
        }
    }
}
