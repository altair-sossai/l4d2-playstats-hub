using L4D2PlayStats.Hub.Core.Infrastructure.Contracts;
using L4D2PlayStats.Hub.Core.Infrastructure.Helpers;

namespace L4D2PlayStats.Hub.Core.Modules.Rules.Settings;

public class RulesSettings : INormalizable
{
    public string? Rules { get; set; }
    public string? RulesPortuguese { get; set; }
    public string? RulesSpanish { get; set; }

    public string? For(string language)
    {
        var translated = language switch
        {
            AppConsts.PortugueseLanguage => RulesPortuguese,
            AppConsts.SpanishLanguage => RulesSpanish,
            _ => Rules
        };

        return translated ?? Rules ?? RulesPortuguese ?? RulesSpanish;
    }

    public void Normalize()
    {
        Rules = Text.Clip(Rules, AppConsts.RulesTextMaxLength);
        RulesPortuguese = Text.Clip(RulesPortuguese, AppConsts.RulesTextMaxLength);
        RulesSpanish = Text.Clip(RulesSpanish, AppConsts.RulesTextMaxLength);
    }
}
