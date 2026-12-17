#nullable enable
using System.Drawing;
using System.Windows.Forms;

namespace GmailSenderWinForms;

partial class MainForm
{
    private System.ComponentModel.IContainer? components = null;

    private Panel pnlHeader = null!;
    private Label lblTitle = null!;
    private Label lblSubtitle = null!;

    private GroupBox grpSmtp = null!;
    private Label lblSmtpHost = null!;
    private TextBox txtSmtpHost = null!;
    private Label lblSmtpPort = null!;
    private NumericUpDown numSmtpPort = null!;
    private CheckBox chkEnableSsl = null!;
    private Label lblFrom = null!;
    private TextBox txtFrom = null!;
    private Label lblDisplayName = null!;
    private TextBox txtDisplayName = null!;
    private Label lblAppPassword = null!;
    private TextBox txtAppPassword = null!;
    private CheckBox chkShowPassword = null!;

    private GroupBox grpContent = null!;
    private Label lblTo = null!;
    private TextBox txtTo = null!;
    private Label lblCc = null!;
    private TextBox txtCc = null!;
    private Label lblSubject = null!;
    private TextBox txtSubject = null!;
    private Label lblBody = null!;
    private CheckBox chkIsHtml = null!;
    private TextBox txtBody = null!;

    private GroupBox grpAttachments = null!;
    private ListBox lstAttachments = null!;
    private Button btnAddAttachment = null!;
    private Button btnRemoveAttachment = null!;
    private Button btnClearAttachments = null!;
    private Label lblAttachmentInfo = null!;

    private Panel pnlFooter = null!;
    private Label lblStatus = null!;
    private Button btnClearForm = null!;
    private Button btnSend = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        pnlHeader = new Panel();
        lblTitle = new Label();
        lblSubtitle = new Label();

        grpSmtp = new GroupBox();
        lblSmtpHost = new Label();
        txtSmtpHost = new TextBox();
        lblSmtpPort = new Label();
        numSmtpPort = new NumericUpDown();
        chkEnableSsl = new CheckBox();
        lblFrom = new Label();
        txtFrom = new TextBox();
        lblDisplayName = new Label();
        txtDisplayName = new TextBox();
        lblAppPassword = new Label();
        txtAppPassword = new TextBox();
        chkShowPassword = new CheckBox();

        grpContent = new GroupBox();
        lblTo = new Label();
        txtTo = new TextBox();
        lblCc = new Label();
        txtCc = new TextBox();
        lblSubject = new Label();
        txtSubject = new TextBox();
        lblBody = new Label();
        chkIsHtml = new CheckBox();
        txtBody = new TextBox();

        grpAttachments = new GroupBox();
        lstAttachments = new ListBox();
        btnAddAttachment = new Button();
        btnRemoveAttachment = new Button();
        btnClearAttachments = new Button();
        lblAttachmentInfo = new Label();

        pnlFooter = new Panel();
        lblStatus = new Label();
        btnClearForm = new Button();
        btnSend = new Button();

        ((System.ComponentModel.ISupportInitialize)numSmtpPort).BeginInit();
        pnlHeader.SuspendLayout();
        grpSmtp.SuspendLayout();
        grpContent.SuspendLayout();
        grpAttachments.SuspendLayout();
        pnlFooter.SuspendLayout();
        SuspendLayout();

        // Form
        Text = "Gmail SMTP Client - Gửi Email Tiếng Việt & Tệp Đính Kèm";
        ClientSize = new Size(820, 740);
        MinimumSize = new Size(820, 740);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(245, 247, 251);
        Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);

        // Header
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Height = 68;
        pnlHeader.BackColor = Color.FromArgb(24, 62, 118);

        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold, GraphicsUnit.Point);
        lblTitle.ForeColor = Color.White;
        lblTitle.Location = new Point(20, 10);
        lblTitle.Text = "ỨNG DỤNG GỬI EMAIL QUA GMAIL SMTP";

        lblSubtitle.AutoSize = true;
        lblSubtitle.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        lblSubtitle.ForeColor = Color.FromArgb(205, 224, 248);
        lblSubtitle.Location = new Point(22, 41);
        lblSubtitle.Text = "Hỗ trợ tiếng Việt (UTF-8) và đính kèm nhiều tệp tin | Đặng Hoàng Phúc - MSSV: 25521417";

        pnlHeader.Controls.Add(lblTitle);
        pnlHeader.Controls.Add(lblSubtitle);

        // Group 1: SMTP Config
        grpSmtp.Text = "Cấu hình máy chủ SMTP && Tài khoản Gmail";
        grpSmtp.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
        grpSmtp.ForeColor = Color.FromArgb(24, 62, 118);
        grpSmtp.Location = new Point(18, 80);
        grpSmtp.Size = new Size(784, 152);
        grpSmtp.BackColor = Color.White;

        var regularFont = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);

        lblSmtpHost.Text = "SMTP Server:";
        lblSmtpHost.Font = regularFont;
        lblSmtpHost.ForeColor = Color.Black;
        lblSmtpHost.Location = new Point(16, 30);
        lblSmtpHost.AutoSize = true;

        txtSmtpHost.Font = regularFont;
        txtSmtpHost.Location = new Point(132, 27);
        txtSmtpHost.Size = new Size(275, 26);

        lblSmtpPort.Text = "Port:";
        lblSmtpPort.Font = regularFont;
        lblSmtpPort.ForeColor = Color.Black;
        lblSmtpPort.Location = new Point(425, 30);
        lblSmtpPort.AutoSize = true;

        numSmtpPort.Font = regularFont;
        numSmtpPort.Location = new Point(470, 27);
        numSmtpPort.Size = new Size(80, 26);
        numSmtpPort.Minimum = 1;
        numSmtpPort.Maximum = 65535;
        numSmtpPort.Value = 587;

        chkEnableSsl.Text = "Bật STARTTLS / SSL";
        chkEnableSsl.Font = regularFont;
        chkEnableSsl.ForeColor = Color.Black;
        chkEnableSsl.Location = new Point(575, 29);
        chkEnableSsl.AutoSize = true;
        chkEnableSsl.Checked = true;

        lblFrom.Text = "Gmail gửi:";
        lblFrom.Font = regularFont;
        lblFrom.ForeColor = Color.Black;
        lblFrom.Location = new Point(16, 68);
        lblFrom.AutoSize = true;

        txtFrom.Font = regularFont;
        txtFrom.Location = new Point(132, 65);
        txtFrom.Size = new Size(275, 26);
        txtFrom.PlaceholderText = "yourname@gmail.com";

        lblDisplayName.Text = "Tên hiển thị:";
        lblDisplayName.Font = regularFont;
        lblDisplayName.ForeColor = Color.Black;
        lblDisplayName.Location = new Point(425, 68);
        lblDisplayName.AutoSize = true;

        txtDisplayName.Font = regularFont;
        txtDisplayName.Location = new Point(522, 65);
        txtDisplayName.Size = new Size(243, 26);
        txtDisplayName.PlaceholderText = "Ví dụ: Đặng Hoàng Phúc";

        lblAppPassword.Text = "App Password:";
        lblAppPassword.Font = regularFont;
        lblAppPassword.ForeColor = Color.Black;
        lblAppPassword.Location = new Point(16, 106);
        lblAppPassword.AutoSize = true;

        txtAppPassword.Font = regularFont;
        txtAppPassword.Location = new Point(132, 103);
        txtAppPassword.Size = new Size(275, 26);
        txtAppPassword.UseSystemPasswordChar = true;
        txtAppPassword.PlaceholderText = "Nhập 16 ký tự App Password";

        chkShowPassword.Text = "Hiện mật khẩu";
        chkShowPassword.Font = regularFont;
        chkShowPassword.ForeColor = Color.Black;
        chkShowPassword.Location = new Point(425, 105);
        chkShowPassword.AutoSize = true;
        chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;

        grpSmtp.Controls.AddRange(new Control[]
        {
            lblSmtpHost, txtSmtpHost, lblSmtpPort, numSmtpPort, chkEnableSsl,
            lblFrom, txtFrom, lblDisplayName, txtDisplayName,
            lblAppPassword, txtAppPassword, chkShowPassword
        });

        // Group 2: Email Content
        grpContent.Text = "Nội dung Email (UTF-8 Tiếng Việt)";
        grpContent.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
        grpContent.ForeColor = Color.FromArgb(24, 62, 118);
        grpContent.Location = new Point(18, 244);
        grpContent.Size = new Size(784, 286);
        grpContent.BackColor = Color.White;

        lblTo.Text = "Người nhận:";
        lblTo.Font = regularFont;
        lblTo.ForeColor = Color.Black;
        lblTo.Location = new Point(16, 30);
        lblTo.AutoSize = true;

        txtTo.Font = regularFont;
        txtTo.Location = new Point(132, 27);
        txtTo.Size = new Size(348, 26);
        txtTo.PlaceholderText = "recipient@gmail.com (nhiều email cách nhau dấu phẩy)";

        lblCc.Text = "CC:";
        lblCc.Font = regularFont;
        lblCc.ForeColor = Color.Black;
        lblCc.Location = new Point(495, 30);
        lblCc.AutoSize = true;

        txtCc.Font = regularFont;
        txtCc.Location = new Point(528, 27);
        txtCc.Size = new Size(237, 26);
        txtCc.PlaceholderText = "Tùy chọn";

        lblSubject.Text = "Tiêu đề:";
        lblSubject.Font = regularFont;
        lblSubject.ForeColor = Color.Black;
        lblSubject.Location = new Point(16, 68);
        lblSubject.AutoSize = true;

        txtSubject.Font = regularFont;
        txtSubject.Location = new Point(132, 65);
        txtSubject.Size = new Size(633, 26);
        txtSubject.PlaceholderText = "Nhập tiêu đề email có dấu tiếng Việt...";

        lblBody.Text = "Nội dung:";
        lblBody.Font = regularFont;
        lblBody.ForeColor = Color.Black;
        lblBody.Location = new Point(16, 104);
        lblBody.AutoSize = true;

        chkIsHtml.Text = "Định dạng\nHTML";
        chkIsHtml.Font = regularFont;
        chkIsHtml.ForeColor = Color.Black;
        chkIsHtml.Location = new Point(16, 138);
        chkIsHtml.AutoSize = true;

        txtBody.Font = regularFont;
        txtBody.Location = new Point(132, 102);
        txtBody.Size = new Size(633, 168);
        txtBody.Multiline = true;
        txtBody.ScrollBars = ScrollBars.Vertical;
        txtBody.AcceptsReturn = true;
        txtBody.PlaceholderText = "Nhập nội dung email tiếng Việt...";

        grpContent.Controls.AddRange(new Control[]
        {
            lblTo, txtTo, lblCc, txtCc,
            lblSubject, txtSubject, lblBody, chkIsHtml, txtBody
        });

        // Group 3: Attachments
        grpAttachments.Text = "Tệp đính kèm";
        grpAttachments.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
        grpAttachments.ForeColor = Color.FromArgb(24, 62, 118);
        grpAttachments.Location = new Point(18, 542);
        grpAttachments.Size = new Size(784, 128);
        grpAttachments.BackColor = Color.White;

        lstAttachments.Font = regularFont;
        lstAttachments.Location = new Point(16, 28);
        lstAttachments.Size = new Size(575, 68);

        btnAddAttachment.Text = "+ Thêm tệp...";
        btnAddAttachment.Font = regularFont;
        btnAddAttachment.Location = new Point(608, 28);
        btnAddAttachment.Size = new Size(157, 30);
        btnAddAttachment.BackColor = Color.FromArgb(232, 240, 254);
        btnAddAttachment.ForeColor = Color.FromArgb(24, 62, 118);
        btnAddAttachment.FlatStyle = FlatStyle.Flat;
        btnAddAttachment.FlatAppearance.BorderColor = Color.FromArgb(165, 195, 238);
        btnAddAttachment.Click += btnAddAttachment_Click;

        btnRemoveAttachment.Text = "Xóa tệp";
        btnRemoveAttachment.Font = regularFont;
        btnRemoveAttachment.Location = new Point(608, 64);
        btnRemoveAttachment.Size = new Size(76, 30);
        btnRemoveAttachment.BackColor = Color.WhiteSmoke;
        btnRemoveAttachment.FlatStyle = FlatStyle.Flat;
        btnRemoveAttachment.FlatAppearance.BorderColor = Color.Silver;
        btnRemoveAttachment.Click += btnRemoveAttachment_Click;

        btnClearAttachments.Text = "Xóa hết";
        btnClearAttachments.Font = regularFont;
        btnClearAttachments.Location = new Point(689, 64);
        btnClearAttachments.Size = new Size(76, 30);
        btnClearAttachments.BackColor = Color.WhiteSmoke;
        btnClearAttachments.FlatStyle = FlatStyle.Flat;
        btnClearAttachments.FlatAppearance.BorderColor = Color.Silver;
        btnClearAttachments.Click += btnClearAttachments_Click;

        lblAttachmentInfo.Font = new Font("Segoe UI", 8.5F, FontStyle.Italic, GraphicsUnit.Point);
        lblAttachmentInfo.ForeColor = Color.DimGray;
        lblAttachmentInfo.Location = new Point(16, 102);
        lblAttachmentInfo.AutoSize = true;

        grpAttachments.Controls.AddRange(new Control[]
        {
            lstAttachments, btnAddAttachment, btnRemoveAttachment, btnClearAttachments, lblAttachmentInfo
        });

        // Footer
        pnlFooter.Dock = DockStyle.Bottom;
        pnlFooter.Height = 56;
        pnlFooter.BackColor = Color.White;
        pnlFooter.Padding = new Padding(18, 10, 18, 10);

        lblStatus.Font = new Font("Segoe UI", 9.2F, FontStyle.Regular, GraphicsUnit.Point);
        lblStatus.Location = new Point(18, 18);
        lblStatus.Size = new Size(495, 24);
        lblStatus.Text = "Sẵn sàng.";

        btnClearForm.Text = "Làm mới";
        btnClearForm.Font = regularFont;
        btnClearForm.Location = new Point(530, 10);
        btnClearForm.Size = new Size(115, 36);
        btnClearForm.BackColor = Color.FromArgb(242, 244, 247);
        btnClearForm.ForeColor = Color.FromArgb(40, 40, 40);
        btnClearForm.FlatStyle = FlatStyle.Flat;
        btnClearForm.FlatAppearance.BorderColor = Color.Silver;
        btnClearForm.Click += btnClearForm_Click;

        btnSend.Text = "Gửi Email";
        btnSend.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
        btnSend.Location = new Point(655, 10);
        btnSend.Size = new Size(147, 36);
        btnSend.BackColor = Color.FromArgb(24, 98, 200);
        btnSend.ForeColor = Color.White;
        btnSend.FlatStyle = FlatStyle.Flat;
        btnSend.FlatAppearance.BorderSize = 0;
        btnSend.Click += btnSend_Click;

        pnlFooter.Controls.AddRange(new Control[] { lblStatus, btnClearForm, btnSend });

        Controls.Add(grpAttachments);
        Controls.Add(grpContent);
        Controls.Add(grpSmtp);
        Controls.Add(pnlHeader);
        Controls.Add(pnlFooter);

        ((System.ComponentModel.ISupportInitialize)numSmtpPort).EndInit();
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        grpSmtp.ResumeLayout(false);
        grpSmtp.PerformLayout();
        grpContent.ResumeLayout(false);
        grpContent.PerformLayout();
        grpAttachments.ResumeLayout(false);
        grpAttachments.PerformLayout();
        pnlFooter.ResumeLayout(false);
        ResumeLayout(false);
    }
}
