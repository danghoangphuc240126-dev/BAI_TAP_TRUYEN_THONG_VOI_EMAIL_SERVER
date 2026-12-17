using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Net;
using System.Net.Mail;
using System.Net.Mime;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GmailSenderWinForms;

public partial class MainForm : Form
{
    private readonly List<string> _attachmentPaths = new();

    public MainForm()
    {
        InitializeComponent();
        LoadDefaults();
    }

    private void LoadDefaults()
    {
        txtSmtpHost.Text = "smtp.gmail.com";
        numSmtpPort.Value = 587;
        chkEnableSsl.Checked = true;
        UpdateAttachmentSummary();
        UpdateStatus("Sẵn sàng gửi email qua Gmail SMTP (STARTTLS).", Color.FromArgb(40, 90, 140));
    }

    private void chkShowPassword_CheckedChanged(object? sender, EventArgs e)
    {
        txtAppPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
    }

    private void btnAddAttachment_Click(object? sender, EventArgs e)
    {
        using var ofd = new OpenFileDialog
        {
            Title = "Chọn tệp đính kèm",
            Multiselect = true,
            Filter = "Tất cả các tệp (*.*)|*.*|Tài liệu (*.pdf;*.docx;*.txt)|*.pdf;*.docx;*.txt|Hình ảnh (*.png;*.jpg;*.jpeg)|*.png;*.jpg;*.jpeg"
        };

        if (ofd.ShowDialog(this) != DialogResult.OK)
            return;

        foreach (string filePath in ofd.FileNames)
        {
            if (!_attachmentPaths.Contains(filePath, StringComparer.OrdinalIgnoreCase))
            {
                _attachmentPaths.Add(filePath);
                var info = new FileInfo(filePath);
                lstAttachments.Items.Add($"{info.Name} ({FormatFileSize(info.Length)})");
            }
        }

        UpdateAttachmentSummary();
    }

    private void btnRemoveAttachment_Click(object? sender, EventArgs e)
    {
        int idx = lstAttachments.SelectedIndex;
        if (idx < 0 || idx >= _attachmentPaths.Count)
            return;

        _attachmentPaths.RemoveAt(idx);
        lstAttachments.Items.RemoveAt(idx);
        UpdateAttachmentSummary();
    }

    private void btnClearAttachments_Click(object? sender, EventArgs e)
    {
        _attachmentPaths.Clear();
        lstAttachments.Items.Clear();
        UpdateAttachmentSummary();
    }

    private void btnClearForm_Click(object? sender, EventArgs e)
    {
        txtTo.Clear();
        txtCc.Clear();
        txtSubject.Clear();
        txtBody.Clear();
        _attachmentPaths.Clear();
        lstAttachments.Items.Clear();
        UpdateAttachmentSummary();
        UpdateStatus("Đã làm mới nội dung email.", Color.FromArgb(40, 90, 140));
    }

    private async void btnSend_Click(object? sender, EventArgs e)
    {
        if (!ValidateInputs(out string errorMessage))
        {
            MessageBox.Show(this, errorMessage, "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        SetSendingState(true);
        UpdateStatus($"Đang kết nối {txtSmtpHost.Text.Trim()}:{(int)numSmtpPort.Value} và gửi email...", Color.FromArgb(180, 100, 0));

        try
        {
            await SendEmailAsync();

            string timeStr = DateTime.Now.ToString("HH:mm:ss dd/MM/yyyy");
            UpdateStatus($"Gửi email thành công lúc {timeStr}!", Color.FromArgb(20, 128, 60));
            MessageBox.Show(
                this,
                $"Email đã được gửi thành công đến:\n{txtTo.Text.Trim()}\n\nSố tệp đính kèm: {_attachmentPaths.Count}\nThời gian: {timeStr}",
                "Gửi Email Thành Công",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        catch (SmtpException ex)
        {
            UpdateStatus("Gửi email thất bại (Lỗi SMTP).", Color.Crimson);
            MessageBox.Show(
                this,
                $"Lỗi kết nối/xác thực SMTP:\n{ex.Message}\n\nLưu ý: Với tài khoản Gmail, hãy đảm bảo đã bật 2-Step Verification và sử dụng App Password (16 ký tự).",
                "Lỗi SMTP",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        catch (Exception ex)
        {
            UpdateStatus("Gửi email thất bại.", Color.Crimson);
            MessageBox.Show(
                this,
                $"Đã xảy ra lỗi khi gửi email:\n{ex.Message}",
                "Lỗi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            SetSendingState(false);
        }
    }

    private bool ValidateInputs(out string error)
    {
        if (string.IsNullOrWhiteSpace(txtSmtpHost.Text))
        {
            error = "Vui lòng nhập địa chỉ SMTP Server.";
            return false;
        }

        if (string.IsNullOrWhiteSpace(txtFrom.Text) || !IsValidEmail(txtFrom.Text.Trim()))
        {
            error = "Vui lòng nhập địa chỉ Gmail người gửi hợp lệ.";
            return false;
        }

        if (string.IsNullOrWhiteSpace(txtAppPassword.Text))
        {
            error = "Vui lòng nhập App Password của tài khoản Gmail.";
            return false;
        }

        if (string.IsNullOrWhiteSpace(txtTo.Text))
        {
            error = "Vui lòng nhập ít nhất một địa chỉ email người nhận (To).";
            return false;
        }

        foreach (string addr in SplitAddresses(txtTo.Text))
        {
            if (!IsValidEmail(addr))
            {
                error = $"Địa chỉ người nhận không hợp lệ: {addr}";
                return false;
            }
        }

        if (!string.IsNullOrWhiteSpace(txtCc.Text))
        {
            foreach (string addr in SplitAddresses(txtCc.Text))
            {
                if (!IsValidEmail(addr))
                {
                    error = $"Địa chỉ CC không hợp lệ: {addr}";
                    return false;
                }
            }
        }

        if (string.IsNullOrWhiteSpace(txtSubject.Text))
        {
            error = "Vui lòng nhập tiêu đề email.";
            return false;
        }

        error = string.Empty;
        return true;
    }

    private async Task SendEmailAsync()
    {
        string smtpHost = txtSmtpHost.Text.Trim();
        int smtpPort = (int)numSmtpPort.Value;
        bool enableSsl = chkEnableSsl.Checked;
        string fromAddress = txtFrom.Text.Trim();
        string displayName = txtDisplayName.Text.Trim();
        string appPassword = txtAppPassword.Text.Replace(" ", string.Empty).Trim();

        using var message = new MailMessage
        {
            From = string.IsNullOrWhiteSpace(displayName)
                ? new MailAddress(fromAddress)
                : new MailAddress(fromAddress, displayName, Encoding.UTF8),
            Subject = txtSubject.Text.Trim(),
            SubjectEncoding = Encoding.UTF8,
            Body = txtBody.Text,
            BodyEncoding = Encoding.UTF8,
            HeadersEncoding = Encoding.UTF8,
            IsBodyHtml = chkIsHtml.Checked
        };

        foreach (string toAddr in SplitAddresses(txtTo.Text))
        {
            message.To.Add(new MailAddress(toAddr));
        }

        if (!string.IsNullOrWhiteSpace(txtCc.Text))
        {
            foreach (string ccAddr in SplitAddresses(txtCc.Text))
            {
                message.CC.Add(new MailAddress(ccAddr));
            }
        }

        foreach (string filePath in _attachmentPaths)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException($"Không tìm thấy tệp đính kèm: {filePath}", filePath);

            var attachment = new Attachment(filePath, MediaTypeNames.Application.Octet)
            {
                Name = Path.GetFileName(filePath),
                NameEncoding = Encoding.UTF8
            };
            message.Attachments.Add(attachment);
        }

        using var smtpClient = new SmtpClient(smtpHost, smtpPort)
        {
            EnableSsl = enableSsl,
            DeliveryMethod = SmtpDeliveryMethod.Network,
            UseDefaultCredentials = false,
            Credentials = new NetworkCredential(fromAddress, appPassword),
            Timeout = 30000
        };

        await smtpClient.SendMailAsync(message);
    }

    private void SetSendingState(bool isSending)
    {
        btnSend.Enabled = !isSending;
        btnClearForm.Enabled = !isSending;
        btnAddAttachment.Enabled = !isSending;
        btnRemoveAttachment.Enabled = !isSending;
        btnClearAttachments.Enabled = !isSending;
        btnSend.Text = isSending ? "Đang gửi..." : "Gửi Email";
        Cursor = isSending ? Cursors.WaitCursor : Cursors.Default;
    }

    private void UpdateAttachmentSummary()
    {
        long totalBytes = 0;
        foreach (string path in _attachmentPaths)
        {
            if (File.Exists(path))
                totalBytes += new FileInfo(path).Length;
        }

        lblAttachmentInfo.Text = _attachmentPaths.Count == 0
            ? "Chưa có tệp đính kèm nào (tối đa ~25 MB với Gmail)."
            : $"Đã chọn {_attachmentPaths.Count} tệp ({FormatFileSize(totalBytes)}).";
    }

    private void UpdateStatus(string message, Color color)
    {
        lblStatus.Text = message;
        lblStatus.ForeColor = color;
    }

    private static IEnumerable<string> SplitAddresses(string raw)
    {
        string[] parts = raw.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries);
        foreach (string p in parts)
        {
            string trimmed = p.Trim();
            if (!string.IsNullOrEmpty(trimmed))
                yield return trimmed;
        }
    }

    private static bool IsValidEmail(string email)
    {
        try
        {
            var addr = new MailAddress(email);
            return string.Equals(addr.Address, email, StringComparison.OrdinalIgnoreCase);
        }
        catch
        {
            return false;
        }
    }

    private static string FormatFileSize(long bytes)
    {
        if (bytes < 1024) return $"{bytes} B";
        if (bytes < 1024 * 1024) return $"{bytes / 1024.0:F1} KB";
        return $"{bytes / (1024.0 * 1024.0):F2} MB";
    }
}
