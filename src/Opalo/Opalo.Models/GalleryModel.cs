using CommunityToolkit.Mvvm.ComponentModel;
using Opalo.Models.Gallery.API;

namespace Opalo.Models
{
    public partial class GalleryModel : ObservableObject
    {
        public GalleryModel(WallpaperDto data, bool isInstalled)
        {
            OpaloInfo = new OpaloInfoModel()
            {
                Title = data.Title,
                Desc = data.Description,
                Thumbnail = data.Thumbnail,
                Preview = data.Preview,
                Contact = data.Contact,
                AppVersion = data.AppVersion,
                Id = data.Id,
            };
            //Image = data.Preview ?? data.Thumbnail;
            this.IsInstalled = isInstalled;
        }

        public GalleryModel(OpaloInfoModel data, bool isInstalled)
        {
            OpaloInfo = new OpaloInfoModel(data);
            //Image = data.Preview ?? data.Thumbnail;
            this.IsInstalled = isInstalled;
        }

        [ObservableProperty]
        private OpaloInfoModel opaloInfo;

        [ObservableProperty]
        private string image;

        [ObservableProperty]
        private bool isDownloading;

        [ObservableProperty]
        private float downloadingProgress;

        [ObservableProperty]
        private string downloadingProgressText = "-/- MB";

        [ObservableProperty]
        private bool isInstalled;

        [ObservableProperty]
        private bool isSelected;
    }
}
