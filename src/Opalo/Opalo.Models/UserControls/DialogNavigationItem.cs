using CommunityToolkit.Mvvm.ComponentModel;
using Opalo.Models.Enums;

namespace Opalo.Models.UserControls
{
    public partial class DialogNavigationItem : ObservableObject
    {
        [ObservableProperty]
        private string name;

        [ObservableProperty]
        private string glyph;

        [ObservableProperty]
        private bool isVisible = true;

        [ObservableProperty]
        private DialogPageType pageType;
    }
}
