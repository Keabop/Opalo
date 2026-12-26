using Opalo.UI.Shared.ViewModels;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;

namespace Opalo.UI.WinUI.Views.OpaloProperty
{
    public sealed partial class OpaloPropertiesView : Page
    {
        private CustomiseWallpaperViewModel viewModel;

        // Default constructor for Frame.
        public OpaloPropertiesView()
        {
            this.InitializeComponent();
        }

        // Dialog constructor.
        public OpaloPropertiesView(CustomiseWallpaperViewModel viewModel) : this()
        {
            this.viewModel = viewModel;
            this.DataContext = this.viewModel;
        }

        // Frame constructor.
        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            this.viewModel = e.Parameter as CustomiseWallpaperViewModel;
            this.DataContext = this.viewModel;
        }

        //protected override void OnNavigatedFrom(NavigationEventArgs e)
        //{
        //    viewModel.OnClose();
        //}
    }
}
