using MailKit.Net.Smtp;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using MimeKit;
using Saga.Domain.Entities.Applications;
using Saga.Domain.Entities.Transactions;
using Saga.DomainShared.Models;
using Saga.Persistence.Context;
using System.Reflection;

namespace Saga.WebApi.Infrastructures.Services;

public interface IEmailService
{
    Task<bool> SendEmailAsync(LogMailSender mailLog);
    Task<string> GetPermitDetailHtml(EmailNotifModel model);
    Task<string> GetPermitApproverDetailHtml(EmailNotifModel model);
    Task<string> GetApprovedSubmissionHtml(EmailNotifModel model);
    Task<string> GetRejectedSubmissionHtml(EmailNotifModel model);
    Task<string> GetResetPasswordHtml(EmailNotifModel model);
    Task<string> GetUserRegistrationHtml(EmailNotifModel model);
}

public class EmailService : IEmailService
{
    private EmailConfig _emailConfig;
    private readonly IDataContext _context;
    private readonly IRazorRendererHelper _razorRenderer;
    private readonly ILogger<EmailService> _logger;

    public EmailService(IOptions<EmailConfig> emailConfig,
                        IDataContext context,
                        IRazorRendererHelper razorRenderer,
                        ILogger<EmailService> logger)
    {
        _emailConfig = emailConfig.Value;
        _context = context;
        _razorRenderer = razorRenderer;
        _logger = logger;
    }

    public async Task<bool> SendEmailAsync(LogMailSender mailLog)
    {
        try
        {
            _emailConfig = await _context.EmailConfigs.FirstOrDefaultAsync(x => x.IsActive);

            if (_emailConfig == null)
                return false;

            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(mailLog.SenderName, mailLog.SenderEmail));

            var receiverMails = mailLog.ReceiverEmail.Split(",");
            var receiverNames = mailLog.ReceiverName.Split(",");

            for (var i = 0; i < receiverMails.Length; i++)
            {
                message.To.Add(new MailboxAddress(receiverNames[i], receiverMails[i]));
            }

            message.Subject = mailLog.Subject;
            message.Body = new TextPart("html") { Text = mailLog.Body };

            using var client = new SmtpClient();
            await client.ConnectAsync(_emailConfig.Host, _emailConfig.Port, _emailConfig.Port == 465);
            await client.AuthenticateAsync(_emailConfig.Username, _emailConfig.Password);
            await client.SendAsync(message);
            await client.DisconnectAsync(true);

            return true;
        }
        catch
        {
            return false;
        }
    }

    public async Task<string> GetPermitDetailHtml(EmailNotifModel model)
    {
        try
        {
            string htmlContent = await _razorRenderer.RenderViewToString("~/Infrastructures/Views/EmailNotifications/PermitDetail.cshtml", model);
            return htmlContent;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error rendering permit detail template: {Error}", ex.Message);
            throw;
        }
    }

    public async Task<string> GetPermitApproverDetailHtml(EmailNotifModel model)
    {
        try
        {
            string htmlContent = await _razorRenderer.RenderViewToString("~/Infrastructures/Views/EmailNotifications/PermitApproverDetail.cshtml", model);
            return htmlContent;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error rendering permit approver detail template: {Error}", ex.Message);
            throw;
        }
    }

    public async Task<string> GetApprovedSubmissionHtml(EmailNotifModel model)
    {
        try
        {
            string htmlContent = await _razorRenderer.RenderViewToString("~/Infrastructures/Views/EmailNotifications/ApprovedSubmission.cshtml", model);
            return htmlContent;
        }
        catch (Exception ex)
        {
            _logger.LogError("Error rendering approved submission template: {Error}", ex.Message);
            throw;
        }
    }

    public async Task<string> GetRejectedSubmissionHtml(EmailNotifModel model)
    {
        try
        {
            var htmlContent = await _razorRenderer.RenderViewToString("~/Infrastructures/Views/EmailNotifications/RejectedSubmission.cshtml", model);
            return htmlContent;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error rendering rejected submission template: {Error}", ex.Message);
            throw;
        }
    }

    public async Task<string> GetResetPasswordHtml(EmailNotifModel model)
    {
        try
        {
            var htmlContent = await _razorRenderer.RenderViewToString("~/Infrastructures/Views/EmailNotifications/ResetPassword.cshtml", model);
            return htmlContent;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error rendering reset password template: {Error}", ex.Message);
            throw;
        }
    }

    public async Task<string> GetUserRegistrationHtml(EmailNotifModel model)
    {
        try
        {
            var htmlContent = await _razorRenderer.RenderViewToString("~/Infrastructures/Views/EmailNotifications/UserRegistration.cshtml", model);
            return htmlContent;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error rendering user registration template: {Error}", ex.Message);
            throw;
        }
    }
}
