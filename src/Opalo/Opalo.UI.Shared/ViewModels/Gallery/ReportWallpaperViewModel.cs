using CommunityToolkit.Mvvm.ComponentModel;
using Opalo.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Opalo.UI.Shared.ViewModels
{
    public partial class ReportWallpaperViewModel : ObservableObject
    {
        public ReportWallpaperViewModel(LibraryModel obj)
        {
            this.Model = obj;
        }

        [ObservableProperty]
        private LibraryModel model;
    }
}
