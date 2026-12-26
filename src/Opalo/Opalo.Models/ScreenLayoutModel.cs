using CommunityToolkit.Mvvm.ComponentModel;
using System.Drawing;

namespace Opalo.Models
{
    public partial class ScreenLayoutModel : ObservableObject
    {
        public ScreenLayoutModel(DisplayMonitor screen, string screenImagePath, string opaloPropertyFilePath, string screenTitle)
        {
            this.Screen = screen;
            this.ScreenImagePath = screenImagePath;
            this.OpaloPropertyPath = opaloPropertyFilePath;
            this.ScreenTitle = screenTitle;
        }

        [ObservableProperty]
        private DisplayMonitor screen;

        [ObservableProperty]
        private Rectangle normalizedBounds;

        [ObservableProperty]
        private bool isSelected;

        [ObservableProperty]
        private string screenImagePath;

        [ObservableProperty]
        private string opaloPropertyPath;

        [ObservableProperty]
        private string screenTitle;
    }
}
