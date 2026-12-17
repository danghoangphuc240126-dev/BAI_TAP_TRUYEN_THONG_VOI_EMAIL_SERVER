using System.Net;
using System.Net.Mail;
using System.Net.Mime;
using System.Text;

namespace GmailSenderWinForms;

public partial class MainForm : Form
{
    private const string SmtpHost = "smtp.gmail.com";
    private const int SmtpPort = 587;

    private readonly List<string> _attachments = new();

    public MainForm()
    {
        InitializeComponent();
    }

    private void chkShowPassword_CheckedChanged(object? sender, EventArgs e)
    {
        txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
    }

    private void btnAddFile_Click(object? sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog
        {
            Title = "Chọn tệp đính kèm",
            Multiselect = true
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        foreach (string path in dialog.FileNames)
        {
            if (!_attachments.Contains(path, StringComparer.OrdinalIgnoreCase))
            {
                _attachments.Add(path);
                lstAttachments.Items.Add(Path.GetFileName(path));
            }
        }
    }

    private void btnRemoveFile_Click(object? sender, EventArgs e)
    {
        int index = lstAttachments.SelectedIndex;
        if (index < 0 || index >= _attachments.Count)
            return;

        _attachments.RemoveAt(index);
        lstAttachments.Items.RemoveAt(index);
    }

    private async void btnSend_Click(object? sender, EventArgs e)
    {
        string from = txtFrom.Text.Trim();
        string password = txtPassword.Text.Replace(" ", "").Trim();
        string subject = txtSubject.Text.Trim();
        string body = txtBody.Text;
        List<string> recipients = ParseRecipients(txtTo.Text);

        if (!IsValidEmail(from))
        {
            MessageBox.Show(this, "Email người gửi không hợp lệ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtFrom.Focus();
            return;
        }

        if (string.IsNullOrEmpty(password))
        {
            MessageBox.Show(this, "Vui lòng nhập App Password.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtPassword.Focus();
            return;
        }

        if (recipients.Count == 0 || recipients.Any(addr => !IsValidEmail(addr)))
        {
            MessageBox.Show(this, "Email người nhận không hợp lệ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtTo.Focus();
            return;
        }

        if (string.IsNullOrEmpty(subject))
        {
            MessageBox.Show(this, "Vui lòng nhập tiêu đề email.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtSubject.Focus();
            return;
        }

        SetBusy(true);
        lblStatus.ForeColor = SystemColors.ControlText;
        lblStatus.Text = "Đang gửi email...";

        try
        {
            await SendMailAsync(from, password, recipients, subject, body);
            lblStatus.ForeColor = Color.DarkGreen;
            lblStatus.Text = $"Đã gửi lúc {DateTime.Now:HH:mm:ss dd/MM/yyyy}";
            MessageBox.Show(this, "Gửi email thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (SmtpException ex)
        {
            lblStatus.ForeColor = Color.DarkRed;
            lblStatus.Text = "Gửi thất bại (lỗi SMTP).";
            MessageBox.Show(this, $"Lỗi SMTP: {ex.Message}\nHãy kiểm tra lại Gmail và App Password.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        catch (Exception ex)
        {
            lblStatus.ForeColor = Color.DarkRed;
            lblStatus.Text = "Gửi thất bại.";
            MessageBox.Show(this, $"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            SetBusy(false);
        }
    }

    private async Task SendMailAsync(string from, string password, List<string> recipients, string subject, string body)
    {
        using var message = new MailMessage
        {
            From = new MailAddress(from),
            Subject = subject,
            SubjectEncoding = Encoding.UTF8,
            Body = body,
            BodyEncoding = Encoding.UTF8,
            HeadersEncoding = Encoding.UTF8
        };

        foreach (string recipient in recipients)
        {
            message.To.Add(recipient);
        }

        foreach (string path in _attachments)
        {
            if (!File.Exists(path))
                throw new FileNotFoundException($"Không tìm thấy tệp: {path}", path);

            var attachment = new Attachment(path)
            {
                Name = Path.GetFileName(path),
                NameEncoding = Encoding.UTF8,
                TransferEncoding = TransferEncoding.Base64
            };
            message.Attachments.Add(attachment);
        }

        using var client = new SmtpClient(SmtpHost, SmtpPort)
        {
            EnableSsl = true,
            UseDefaultCredentials = false,
            Credentials = new NetworkCredential(from, password),
            Timeout = 30000
        };

        await client.SendMailAsync(message);
    }

    private void SetBusy(bool busy)
    {
        btnSend.Enabled = !busy;
        btnAddFile.Enabled = !busy;
        btnRemoveFile.Enabled = !busy;
        Cursor = busy ? Cursors.WaitCursor : Cursors.Default;
    }

    private static List<string> ParseRecipients(string input)
    {
        return input
            .Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries)
            .Select(s => s.Trim())
            .Where(s => s.Length > 0)
            .ToList();
    }

    private static bool IsValidEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return false;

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
}
