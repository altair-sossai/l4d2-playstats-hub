using L4D2PlayStats.Hub.Web.Models.BanReports;

namespace L4D2PlayStats.Hub.Web.Services.Contracts;

public interface IBanReportViewService
{
    Task<BanReportsIndexModel> IndexAsync(string? tab, long? player, int page, int closedPage, int minePage, CancellationToken cancellationToken = default);
    Task<BanReportPageModel?> PageAsync(int reportId, int page, CancellationToken cancellationToken = default);
    Task<BanReportButtonModel?> ButtonAsync(long communityId, CancellationToken cancellationToken = default);
}
