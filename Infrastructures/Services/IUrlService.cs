using Saga.Domain.Enums;
using Saga.DomainShared.Constants;
using System.Web;

namespace Saga.WebApi.Infrastructures.Services;

public interface IUrlService
{
    string GetNewPermitUrl(ApprovalCategory category, Guid employeeKey);
    string GetPermitDetailUrl(ApprovalCategory category);
    string GetLoginRedirectUrl(string returnUrl);
    string GetPermitApproverUrl(Guid approvalTransactionKey);
}

public class UrlService : IUrlService
{
    private readonly string baseUrl;

    public UrlService(IConfiguration _configuration)
    {
        baseUrl = AppGlobalization.BaseAppUrl;

        baseUrl = baseUrl.TrimEnd('/');
    }

    public string GetNewPermitUrl(ApprovalCategory category, Guid employeeKey)
    {
        var controllerAction = AppGlobalization.GetNewPermitBaseUrl(category);
        return $"{baseUrl}{controllerAction}?employeeKey={employeeKey}";
    }

    public string GetPermitDetailUrl(ApprovalCategory category)
    {
        var controllerAction = AppGlobalization.GetPermitDetailBaseUrl(category);
        return $"{baseUrl}{controllerAction}";
    }

    public string GetLoginRedirectUrl(string returnUrl)
    {
        var loginUrl = AppGlobalization.LoginUrl;
        return $"{baseUrl}{loginUrl.TrimEnd('/')}?returnUrl={HttpUtility.UrlEncode(returnUrl)}";
    }

    public string GetPermitApproverUrl(Guid approvalTransactionKey)
    {
        var attendanceApprovalUrl = AppGlobalization.AttendanceApprovalUrl;
        return $"{baseUrl}{attendanceApprovalUrl}?highlight={approvalTransactionKey}";
    }
}
