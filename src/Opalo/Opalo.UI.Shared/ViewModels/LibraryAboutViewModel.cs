using Opalo.Common;
using Opalo.Common.Helpers.Files;
using Opalo.Models;
using Opalo.Models.Enums;
using System;

namespace Opalo.UI.Shared.ViewModels
{
    internal class LibraryAboutViewModel
    {
        public LibraryAboutViewModel(LibraryModel obj)
        {
            Title = obj.Title;
            Desc = obj.Desc;
            Author = obj.Author;
            SrcWebsite = LinkUtil.TrySanitizeUrl(obj.OpaloInfo.Contact, out Uri uri) ? uri : null;
            Type = obj.OpaloInfo.Type;
            Contact = obj.OpaloInfo.Contact;
            IsInstalled = !obj.OpaloInfo.IsAbsolutePath;

            try
            {
                DirectorySize = FileUtil.SizeSuffix(FileUtil.GetDirectorySize(obj.OpaloInfoFolderPath), 2);
            }
            catch (Exception ex)
            {
                DirectorySize = ex.Message;
            }
        }

        public string Title { get; }
        public string Desc { get; }
        public string Author { get; }
        public Uri SrcWebsite { get; }
        public WallpaperType Type { get; }
        public string Contact { get; }
        public bool IsInstalled { get; }
        public string DirectorySize { get; }
    }
}
