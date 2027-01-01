using System.Net;
using L4D2PlayStats.Hub.Core.Modules.Abandons.Settings;
using L4D2PlayStats.Hub.Core.Modules.Incidents.Settings;
using L4D2PlayStats.Hub.Core.Modules.Penalties.Enums;
using L4D2PlayStats.Hub.Core.Modules.Rules.Settings;
using L4D2PlayStats.Hub.Core.Modules.Settings.Models;
using L4D2PlayStats.Hub.Tests.Support;

namespace L4D2PlayStats.Hub.Tests.Web;

[TestClass]
public class RulesPagesTests
{
    private const string Page = "/rules";
    private const string AdminPage = "/admin/rules";
    private const string Abandons = "id=\"abandons\"";

    [TestMethod]
    public async Task ThePageAndItsLinkOnlyExistWithTheModuleOn()
    {
        using var factory = new HubWebFactory();
        using var visitor = factory.Client();

        await factory.CompleteSetupAsync();
        await factory.SaveAsync(new ModuleSettings { Rules = false });

        Assert.AreEqual(HttpStatusCode.NotFound, (await visitor.GetAsync(Page)).StatusCode);
        Assert.DoesNotContain("href=\"/rules\"", await visitor.GetStringAsync("/"));

        await factory.SaveAsync(new ModuleSettings { Rules = true });

        Assert.Contains("href=\"/rules\"", await visitor.GetStringAsync("/"));

        var page = await visitor.GetStringAsync(Page);

        Assert.Contains("The rules were not written yet.", page);
        Assert.DoesNotContain(Abandons, page);
    }

    [TestMethod]
    [DataRow("pt-BR", "Regras em português", "Não abandone a partida no meio", "Você não voltou em 7 minutos")]
    [DataRow("en-US", "Rules in English", "Do not leave the match halfway", "You did not come back in 7 minutes")]
    [DataRow("es-ES", "Rules in English", "No abandones la partida a la mitad", "No volviste en 7 minutos")]
    public async Task ThePageShowsTheTextOfTheLanguageAndTheAbandonRuleWithItsValues(string culture, string text, string title, string time)
    {
        using var factory = new HubWebFactory();
        using var visitor = factory.Client();

        await factory.CompleteSetupAsync();
        await factory.SaveAsync(new ModuleSettings { Rules = true, Abandons = true, Bans = true });
        await factory.SaveAsync(new RulesSettings { Rules = "Rules in English", RulesPortuguese = "Regras em português" });
        await factory.SaveAsync(new AbandonSettings { Mode = PenaltyMode.Apply, MinutesToReturn = 7, SecondPoints = 321 });

        visitor.DefaultRequestHeaders.AcceptLanguage.ParseAdd(culture);

        var page = WebUtility.HtmlDecode(await visitor.GetStringAsync(Page));

        Assert.Contains(text, page);
        Assert.Contains(title, page);
        Assert.Contains(time, page);
        Assert.Contains("-150 XP", page);
        Assert.Contains("-321 XP", page);
        Assert.Contains("-500 XP", page);
    }

    [TestMethod]
    public async Task ThePageSaysWhenTheAbandonRuleIsStillBeingTested()
    {
        const string warning = "This rule is being tested";

        using var factory = new HubWebFactory();
        using var visitor = factory.Client();

        await factory.CompleteSetupAsync();
        await factory.SaveAsync(new ModuleSettings { Rules = true, Abandons = true, Bans = true });

        Assert.Contains(warning, await visitor.GetStringAsync(Page));

        await factory.SaveAsync(new AbandonSettings { Mode = PenaltyMode.Apply });

        Assert.DoesNotContain(warning, await visitor.GetStringAsync(Page));
    }

    [TestMethod]
    [DataRow("pt-BR", "Não atire no seu time", "Com 25 de dano")]
    [DataRow("en-US", "Do not hurt your own team", "At 25 of damage")]
    [DataRow("es-ES", "No hieras a tu propio equipo", "Con 25 de daño")]
    public async Task ThePageShowsTheFriendlyFireRuleWithItsValues(string culture, string title, string limit)
    {
        using var factory = new HubWebFactory();
        using var visitor = factory.Client();

        await factory.CompleteSetupAsync();
        await factory.SaveAsync(new ModuleSettings { Rules = true, Incidents = true, Bans = true });
        await factory.SaveAsync(new IncidentSettings { DamageToStop = 25, SecondPoints = 321 });

        visitor.DefaultRequestHeaders.AcceptLanguage.ParseAdd(culture);

        var page = WebUtility.HtmlDecode(await visitor.GetStringAsync(Page));

        Assert.Contains(title, page);
        Assert.Contains(limit, page);
        Assert.Contains("-321 XP", page);
        Assert.Contains("alert alert-info", page);
        Assert.DoesNotContain(Abandons, page);

        await factory.SaveAsync(new IncidentSettings { TeamDamageMode = PenaltyMode.Apply });

        Assert.DoesNotContain("alert alert-info", await visitor.GetStringAsync(Page));
    }

    [TestMethod]
    public async Task AnAdministratorWritesTheRulesAndTheTextIsSafe()
    {
        using var factory = new HubWebFactory();
        using var administrator = factory.Client(HubWebFactory.Administrator);

        await factory.CompleteSetupAsync();
        await factory.SaveAsync(new ModuleSettings { Rules = true });

        var answer = await HubWebFactory.PostFormAsync(administrator, AdminPage, AdminPage, [new("Rules", "## Be nice\n\n<script>alert(1)</script>")]);
        var page = await administrator.GetStringAsync(Page);

        Assert.AreEqual(HttpStatusCode.Redirect, answer.StatusCode);
        Assert.Contains("Be nice", page);
        Assert.DoesNotContain("<script>alert(1)", page);
    }
}
