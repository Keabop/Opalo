using Opalo.Common.Services;
using Opalo.Models;
using Opalo.Models.Enums;

namespace Opalo.Factories
{
    public interface IOpaloPropertyFactory
    {
        string CreateOpaloPropertyFolder(LibraryModel model, DisplayMonitor display, WallpaperArrangement arrangement, IUserSettingsService userSettings);
    }
}