using CommunityToolkit.Mvvm.ComponentModel;
using Opalo.Models.Enums;

namespace Opalo.Models
{
    public partial class ApplicationRulesModel : ObservableObject
    {
        public ApplicationRulesModel(string appName, AppRules rule)
        {
            AppName = appName;
            Rule = rule;
        }

        [ObservableProperty]
        private string appName;

        [ObservableProperty]
        private AppRules rule;
    }
}
