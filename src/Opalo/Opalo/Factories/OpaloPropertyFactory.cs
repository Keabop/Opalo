using Opalo.Common;
using Opalo.Common.Services;
using Opalo.Models;
using Opalo.Models.Enums;
using System.IO;

namespace Opalo.Factories
{
    public class OpaloPropertyFactory : IOpaloPropertyFactory
    {
        public string CreateOpaloPropertyFolder(LibraryModel model, DisplayMonitor display, WallpaperArrangement arrangement, IUserSettingsService userSettings)
        {
            // Customisation not supported.
            if (model.OpaloPropertyPath is null)
                return null;

            string propertyCopyPath = null;
            var dataFolder = Path.Combine(userSettings.Settings.WallpaperDir, Constants.CommonPartialPaths.WallpaperSettingsDir);
            try
            {
                // Create a directory with the wallpaper foldername in SaveData/wpdata/, copy opaloproperties.json into this.
                // Further modifications are done to the copy file.
                string wallpaperDataDirectoryPath = null;
                switch (arrangement)
                {
                    case WallpaperArrangement.per:
                        wallpaperDataDirectoryPath = Path.Combine(dataFolder, new DirectoryInfo(model.OpaloInfoFolderPath).Name, display.Index.ToString());
                        break;
                    case WallpaperArrangement.span:
                        wallpaperDataDirectoryPath = Path.Combine(dataFolder, new DirectoryInfo(model.OpaloInfoFolderPath).Name, "span");
                        break;
                    case WallpaperArrangement.duplicate:
                        wallpaperDataDirectoryPath = Path.Combine(dataFolder, new DirectoryInfo(model.OpaloInfoFolderPath).Name, "duplicate");
                        break;
                }
                Directory.CreateDirectory(wallpaperDataDirectoryPath);
                // Copy the original file if not found..
                propertyCopyPath = Path.Combine(wallpaperDataDirectoryPath, "OpaloProperties.json");
                if (!File.Exists(propertyCopyPath))
                    File.Copy(model.OpaloPropertyPath, propertyCopyPath);
            }
            catch { /* Ignore, file related issue so consider wallpaper uncustomisable. */ }

            return propertyCopyPath;
        }
    }
}
