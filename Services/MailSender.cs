using System.Text;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace NT106_EmailSender.Services;

public sealed record MailRequest(
    string FromEmail,
    string AppPassword,
    int Port,
    string ToRaw,
    string Subject,
    string Body,
    IReadOnlyList<string> AttachmentPaths
);

public sealed record MailSendResult(
    bool Success,
    string Message,
    string ProtocolLog
);

public static class MailSender
{
    public const string GmailSmtpHost = "smtp.gmail.com";
    public const int DefaultSmtpPort = 587;
    public const long MaxTotalAttachmentBytes = 25L * 1024 * 1024; // 25 MB

    public static async Task<MailSendResult> SendAsync(MailRequest request, CancellationToken cancellationToken = default)
    {
        if (!MailboxAddress.TryParse(request.FromEmail.Trim(), out var fromAddress))
        {
            return new MailSendResult(false, "Địa chỉ Gmail người gửi không hợp lệ.", string.Empty);
        }

        var cleanedPassword = request.AppPassword.Replace(" ", string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(cleanedPassword))
        {
            return new MailSendResult(false, "Vui lòng nhập App password (16 ký tự).", string.Empty);
        }

        var recipients = ParseRecipients(request.ToRaw, out var invalidRecipient);
        if (invalidRecipient is not null)
        {
            return new MailSendResult(false, $"Địa chỉ người nhận không hợp lệ: {invalidRecipient}", string.Empty);
        }
        if (recipients.Count == 0)
        {
            return new MailSendResult(false, "Vui lòng nhập ít nhất một địa chỉ email người nhận.", string.Empty);
        }

        long totalBytes = 0;
        foreach (var path in request.AttachmentPaths)
        {
            if (!File.Exists(path))
            {
                return new MailSendResult(false, $"Không tìm thấy tệp đính kèm: {Path.GetFileName(path)}", string.Empty);
            }
            totalBytes += new FileInfo(path).Length;
        }
        if (totalBytes > MaxTotalAttachmentBytes)
        {
            return new MailSendResult(false, "Tổng dung lượng tệp đính kèm vượt quá giới hạn 25 MB của Gmail.", string.Empty);
        }

        var message = new MimeMessage();
        message.From.Add(fromAddress);
        foreach (var rcpt in recipients)
        {
            message.To.Add(rcpt);
        }

        message.Subject = request.Subject.Trim();

        var builder = new BodyBuilder
        {
            TextBody = request.Body
        };

        foreach (var path in request.AttachmentPaths)
        {
            await builder.Attachments.AddAsync(path, cancellationToken);
        }

        message.Body = builder.ToMessageBody();

        var socketOptions = request.Port == 465
            ? SecureSocketOptions.SslOnConnect
            : SecureSocketOptions.StartTls;

        using var logStream = new MemoryStream();
        try
        {
            using var logger = new ProtocolLogger(logStream, leaveOpen: true)
            {
                RedactSecrets = true,
                LogTimestamps = true
            };
            using var smtp = new SmtpClient(logger);
            smtp.Timeout = 30_000;

            await smtp.ConnectAsync(GmailSmtpHost, request.Port, socketOptions, cancellationToken);
            await smtp.AuthenticateAsync(fromAddress.Address, cleanedPassword, cancellationToken);
            await smtp.SendAsync(message, cancellationToken);
            await smtp.DisconnectAsync(true, cancellationToken);

            var logText = Encoding.UTF8.GetString(logStream.ToArray());
            return new MailSendResult(
                true,
                $"Đã gửi email thành công tới {recipients.Count} người nhận (cổng {request.Port}).",
                logText
            );
        }
        catch (AuthenticationException)
        {
            var logText = Encoding.UTF8.GetString(logStream.ToArray());
            return new MailSendResult(
                false,
                "Xác thực thất bại (535). Kiểm tra lại Gmail và App password 16 ký tự.",
                logText
            );
        }
        catch (SmtpCommandException ex)
        {
            var logText = Encoding.UTF8.GetString(logStream.ToArray());
            return new MailSendResult(
                false,
                $"Lỗi lệnh SMTP ({(int)ex.StatusCode}): {ex.Message}",
                logText
            );
        }
        catch (Exception ex)
        {
            var logText = Encoding.UTF8.GetString(logStream.ToArray());
            return new MailSendResult(
                false,
                $"Không thể gửi email: {ex.Message}",
                logText
            );
        }
    }

    private static List<MailboxAddress> ParseRecipients(string raw, out string? invalid)
    {
        invalid = null;
        var result = new List<MailboxAddress>();
        if (string.IsNullOrWhiteSpace(raw))
        {
            return result;
        }

        var parts = raw.Split([',', ';'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        foreach (var part in parts)
        {
            if (!MailboxAddress.TryParse(part, out var addr))
            {
                invalid = part;
                return [];
            }
            result.Add(addr);
        }

        return result;
    }
}
