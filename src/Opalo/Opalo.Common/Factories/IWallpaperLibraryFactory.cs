using Opalo.Models;
using Opalo.Models.Enums;
using System.Threading.Tasks;

namespace Opalo.Common.Factories
{
    public interface IWallpaperLibraryFactory
    {
        OpaloInfoModel GetMetadata(string folderPath);
        LibraryModel CreateFromDirectory(string folderPath);
        LibraryModel CreateFromMetadata(OpaloInfoModel metadata);
        OpaloInfoModel CreateWallpaperPackage(string filePath, string destDirectory, WallpaperType type, string arguments = null);
        Task<OpaloInfoModel> CreateMediaWallpaperPackageAsync(string filePath, string destDirectory, bool copyFileToDest);
        Task ConvertAbsoluteToRelativePathAsync(OpaloInfoModel metadata, string folderPath);
    }
}