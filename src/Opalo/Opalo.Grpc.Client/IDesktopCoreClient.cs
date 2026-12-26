using Opalo.Models;
using Opalo.Models.Enums;
using Opalo.Models.Message;
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace Opalo.Grpc.Client
{
    public interface IDesktopCoreClient : IDisposable
    {
        ReadOnlyCollection<WallpaperData> Wallpapers { get; }
        string BaseDirectory { get; }
        Version AssemblyVersion { get; }
        bool IsCoreInitialized { get; }

        Task CloseAllWallpapers();
        Task CloseWallpaper(DisplayMonitor monitor);
        Task CloseWallpaper(LibraryModel item);
        Task CloseWallpaper(WallpaperType type);
        Task SetWallpaper(LibraryModel item, DisplayMonitor display);
        Task SetWallpaper(string opaloInfoPath, string monitorId);
        Task<bool> EditWallpaper(string opaloInfoPath);
        Task<string> CreateWallpaper(string filePath, WallpaperType type, string arguments = null);
        void SendMessageWallpaper(LibraryModel obj, IpcMessage msg);
        void SendMessageWallpaper(DisplayMonitor display, LibraryModel obj, IpcMessage msg);
        Task PreviewWallpaper(string opaloInfoPath);
        Task TakeScreenshot(string monitorId, string savePath);

        event EventHandler WallpaperChanged;
        event EventHandler<Exception> WallpaperError;
    }

    public class WallpaperData
    {
        public string OpaloInfoFolderPath { get; set; }
        public string OpaloPropertyCopyPath { get; set; }
        public string ThumbnailPath { get; set; }
        public string PreviewPath { get; set; }
        public DisplayMonitor Display { get; set; }
        public WallpaperType Category { get; set; }
    }

    public class WallpaperUpdatedData
    {
        public OpaloInfoModel Info { get; set; }
        public UpdateWallpaperType Category { get; set; }
        public string InfoPath { get; set; }
    }
}