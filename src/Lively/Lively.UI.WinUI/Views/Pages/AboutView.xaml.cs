using Microsoft.UI.Xaml.Controls;
using System;

namespace Lively.UI.WinUI.Views.Pages
{
    /// <summary>About Opalo: identity, what it includes, who makes it and the required credits.</summary>
    public sealed partial class AboutView : Page
    {
        public AboutView()
        {
            this.InitializeComponent();
            var v = typeof(App).Assembly.GetName().Version;
            VersionText.Text = v == null ? "Opalo" : $"Versión {v.Major}.{v.Minor}.{v.Build}";
            CopyrightText.Text = $"© {DateTime.Now.Year} Opalo";
        }
    }
}
