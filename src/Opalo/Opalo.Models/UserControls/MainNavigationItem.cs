using CommunityToolkit.Mvvm.ComponentModel;
using Opalo.Models.Enums;

namespace Opalo.Models.UserControls
{
    public partial class MainNavigationItem : ObservableObject
    {
        [ObservableProperty]
        private string name;

        [ObservableProperty]
        private string glyph;

        /// <summary>One line under the page title (settings pages).</summary>
        [ObservableProperty]
        private string description;

        [ObservableProperty]
        private bool isAlert;

        [ObservableProperty]
        private int alert;

        [ObservableProperty]
        private ContentPageType pageType;
    }
}
