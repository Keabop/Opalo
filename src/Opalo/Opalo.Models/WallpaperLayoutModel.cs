using Newtonsoft.Json;

namespace Opalo.Models
{
    /// <summary>
    /// Wallpaper arragement on display.
    /// </summary>
    public class WallpaperLayoutModel
    {
        [JsonProperty(PropertyName = "OpaloScreen")] //backward compatibility < v1.9
        public DisplayMonitor Display { get; set; }
        public string OpaloInfoPath { get; set; }

        /*
        [JsonConstructor]
        public WallpaperLayoutModel(string DeviceId, string DeviceName, int BitsPerPixel, Rectangle Bounds, Rectangle WorkingArea, string opaloInfoPath)
        {
            Display = new DisplayMonitor(DeviceId, DeviceName, BitsPerPixel, Bounds, WorkingArea);
            this.OpaloInfoPath = opaloInfoPath;
        }
        */

        public WallpaperLayoutModel(DisplayMonitor Display, string opaloInfoPath)
        {
            this.Display = Display;
            this.OpaloInfoPath = opaloInfoPath;
        }
    }
}
