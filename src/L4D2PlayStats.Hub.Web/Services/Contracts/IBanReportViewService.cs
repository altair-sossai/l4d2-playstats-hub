using L4D2PlayStats.Hub.Core.Infrastructure.Models;
using L4D2PlayStats.Hub.Core.Modules.BanReports;
using L4D2PlayStats.Hub.Web.Models;
using L4D2PlayStats.Hub.Web.Models.BanReports;

namespace L4D2PlayStats.Hub.Web.Services.Contracts;

public interface IBanReportViewService
{
    Task<BanReportsIndexModel> IndexAsync(bool ask, long? player, int openPage, int closedPage, int minePage, CancellationToken cancellationToken = default);
    Task<PagedListModel<BanReportRow>> RowsAsync(Page<BanReport> reports, CancellationToken cancellationToken = default);
    Task<BanReportPageModel?> PageAsync(int reportId, int page, CancellationToken cancellationToken = default);
    Task<BanReportButtonModel?> ButtonAsync(long communityId, CancellationToken cancellationToken = default);
}
