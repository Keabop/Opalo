using Opalo.Models;
using Opalo.Models.Enums;

namespace Opalo.Common.Factories
{
    public interface IApplicationsRulesFactory
    {
        ApplicationRulesModel CreateAppPauseRule(string appPath, AppRules rule);

        AppMusicExclusionRuleModel CreateAppMusicExclusionRule(string appPath);
    }
}