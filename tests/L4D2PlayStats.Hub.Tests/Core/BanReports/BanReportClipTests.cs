using L4D2PlayStats.Hub.Core.Data;
using L4D2PlayStats.Hub.Core.Modules.BanReports;
using L4D2PlayStats.Hub.Core.Modules.BanReports.Exceptions;
using L4D2PlayStats.Hub.Core.Modules.BanReports.Models;
using L4D2PlayStats.Hub.Core.Modules.BanReports.Queries.Contracts;
using L4D2PlayStats.Hub.Core.Modules.BanReports.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Bans.Enums;
using L4D2PlayStats.Hub.Core.Modules.Bans.Models;
using L4D2PlayStats.Hub.Core.Modules.Clips.Exceptions;
using L4D2PlayStats.Hub.Core.Modules.Clips.Models;
using L4D2PlayStats.Hub.Core.Modules.Clips.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Settings.Models;
using L4D2PlayStats.Hub.Core.Modules.Settings.Services.Contracts;
using L4D2PlayStats.Hub.Tests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using CoreConsts = L4D2PlayStats.Hub.Core.AppConsts;

namespace L4D2PlayStats.Hub.Tests.Core.BanReports;

[TestClass]
public class BanReportClipTests
{
    private const long Alice = 76561198000000001;
    private const long Accused = 76561198000000002;
    private const long Second = 76561198000000003;
    private static readonly BanActor Administrator = new(HubWebFactory.Administrator, "Admin");
    private static readonly BanProposal Proposal = new(BanScopes.Servers, 1440, null, "Griefing");

    [TestMethod]
    public async Task ARequestKeepsTheClipThatProvesIt()
    {
        using var hub = await CreateAsync();
        var clipId = await ClipAsync(hub, Alice, false, Alice, Accused);

        var report = await AskAsync(hub, Alice, clipId);

        Assert.AreEqual(clipId, (await FindAsync(hub, report.Id)).ClipId);
    }

    [TestMethod]
    public async Task TheClipIsOneOfTheRequesterOrOneShownToEveryoneAndShowsTheAccused()
    {
        using var hub = await CreateAsync();
        var mine = await ClipAsync(hub, Alice, false, Alice, Accused);
        var shown = await ClipAsync(hub, Second, true, Second, Accused);
        var hidden = await ClipAsync(hub, Second, false, Second, Accused);
        var withoutTheAccused = await ClipAsync(hub, Alice, true, Alice, Second);

        var offered = await RunAsync<IClipService, IEnumerable<int>>(hub, async clips => (await clips.OfAccusedAsync(Alice, Accused, 1, 20)).Items.Select(clip => clip.Id));

        CollectionAssert.AreEquivalent(new[] { mine, shown }, offered.ToArray());

        foreach (var clipId in new[] { hidden, withoutTheAccused, 9999 })
        {
            var exception = await Assert.ThrowsExactlyAsync<BanReportException>(() => AskAsync(hub, Alice, clipId));

            Assert.AreEqual(CoreConsts.BanReportClipMessage, exception.Message);
        }

        await AskAsync(hub, Alice, shown);
    }

    [TestMethod]
    public async Task AClipWhoseVideoIsStillToComeProvesNothingYet()
    {
        using var hub = await CreateAsync();
        var clipId = await ClipAsync(hub, Alice, true, Alice, Accused);

        await hub.RunAsync(services => services.GetRequiredService<HubDbContext>().Clips.ExecuteUpdateAsync(clips => clips.SetProperty(clip => clip.Prepared, false)));

        await Assert.ThrowsExactlyAsync<BanReportException>(() => AskAsync(hub, Alice, clipId));
    }

    [TestMethod]
    public async Task TheAuthorDoesNotChangeNorDeleteTheClipOfAnOpenRequest()
    {
        using var hub = await CreateAsync();
        var clipId = await ClipAsync(hub, Alice, false, Alice, Accused);
        var report = await AskAsync(hub, Alice, clipId);

        Assert.AreEqual(report.Id, await HoldingAsync(hub, clipId, Alice));
        Assert.AreEqual(CoreConsts.ClipInBanRequestMessage, await ClipErrorAsync(hub, clips => clips.DeleteAsync(clipId, Alice)));
        Assert.AreEqual(CoreConsts.ClipInBanRequestMessage, await ClipErrorAsync(hub, clips => clips.UpdateAsync(clipId, Alice, new ClipEdit { SecondsBefore = 5, SecondsAfter = 5 })));

        await RunAsync<IBanReportService>(hub, reports => reports.RefuseAsync(report.Id, "No proof", Administrator));
        await RunAsync<IClipService>(hub, clips => clips.DeleteAsync(clipId, Alice));

        Assert.IsNull((await FindAsync(hub, report.Id)).ClipId);
    }

    [TestMethod]
    public async Task TheAuthorOfAClipUsedBySomeoneElseLearnsNothingUntilTheRequestIsPublic()
    {
        using var hub = await CreateAsync();
        var clipId = await ClipAsync(hub, Accused, true, Accused, Alice);
        var report = await AskAsync(hub, Alice, clipId);

        Assert.IsNull(await HoldingAsync(hub, clipId, Accused));
        Assert.IsFalse(await RunAsync<IBanReportClipQuery, bool>(hub, query => query.IsPublicAsync(clipId)));

        await RunAsync<IBanReportService>(hub, reports => reports.OpenVoteAsync(report.Id, Proposal, 72, Administrator));

        Assert.IsTrue(await RunAsync<IBanReportClipQuery, bool>(hub, query => query.IsPublicAsync(clipId)));
        Assert.AreEqual(CoreConsts.ClipInBanRequestMessage, await ClipErrorAsync(hub, clips => clips.DeleteAsync(clipId, Accused)));
    }

    [TestMethod]
    public async Task TheRequestStaysWhenTheAdministrationRemovesItsClip()
    {
        using var hub = await CreateAsync();
        var clipId = await ClipAsync(hub, Alice, true, Alice, Accused);
        var report = await AskAsync(hub, Alice, clipId);

        await RunAsync<IClipService>(hub, clips => clips.RemoveAsync(clipId, null));

        var kept = await FindAsync(hub, report.Id);

        Assert.IsNull(kept.ClipId);
        Assert.AreEqual("Reason", kept.Reason);
    }

    private static async Task<TestHub> CreateAsync()
    {
        var hub = new TestHub();

        await hub.RunAsync(services => services.GetRequiredService<ISettingsService>().SaveAsync(new ModuleSettings { Ranking = true, LiveServer = true, Clips = true, Bans = true, BanRequests = true }));
        await hub.RunAsync(services => services.PlayAsync(new DateTime(2026, 11, 14, 21, 0, 0), [Alice, Accused], [Second]));

        return hub;
    }

    private static Task<int> ClipAsync(TestHub hub, long authorId, bool published, params long[] players)
    {
        return hub.RunAsync(services => services.AddClipAsync(hub.Clock.UtcNow, authorId, published, players));
    }

    private static Task<BanReport> AskAsync(TestHub hub, long requesterId, int clipId)
    {
        return RunAsync<IBanReportService, BanReport>(hub, reports => reports.AskAsync(requesterId, "Player", Accused, "Reason", clipId));
    }

    private static async Task<BanReport> FindAsync(TestHub hub, int reportId)
    {
        return (await RunAsync<IBanReportService, BanReport?>(hub, reports => reports.FindAsync(reportId)))!;
    }

    private static Task<int?> HoldingAsync(TestHub hub, int clipId, long authorId)
    {
        return RunAsync<IBanReportClipQuery, int?>(hub, query => query.HoldingAsync(clipId, authorId));
    }

    private static async Task<string> ClipErrorAsync(TestHub hub, Func<IClipService, Task> action)
    {
        var exception = await Assert.ThrowsExactlyAsync<ClipException>(() => RunAsync(hub, action));

        return exception.Message;
    }

    private static Task RunAsync<TService>(TestHub hub, Func<TService, Task> action) where TService : notnull
    {
        return hub.RunAsync(services => action(services.GetRequiredService<TService>()));
    }

    private static Task<TResult> RunAsync<TService, TResult>(TestHub hub, Func<TService, Task<TResult>> action) where TService : notnull
    {
        return hub.RunAsync(services => action(services.GetRequiredService<TService>()));
    }
}
