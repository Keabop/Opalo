using Opalo.Common.Services;
using Opalo.Core;
using Opalo.Models;
using Opalo.Models.Enums;
using System;
using System.Drawing;

namespace Opalo.Factories
{
    public interface IWallpaperPluginFactory
    {
        IWallpaper CreateWallpaper(LibraryModel model,
            DisplayMonitor display,
            WallpaperArrangement arrangement,
            bool isWindowed = false);
        IWallpaper CreateDwmThumbnailWallpaper(
            LibraryModel model,
            IntPtr thumbnailSrc,
            Rectangle targetRect,
            DisplayMonitor display);
    }
}