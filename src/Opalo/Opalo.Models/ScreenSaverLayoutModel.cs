using Opalo.Models.Enums;
using System.Collections.Generic;

namespace Opalo.Models
{
    public class ScreenSaverLayoutModel
    {
        public WallpaperArrangement Layout { get; set; }
        public List<WallpaperLayoutModel> Wallpapers { get; set; }
    }
}
