#nullable enable
using System.Drawing;
using System.Windows.Forms;

namespace GmailSenderWinForms;

partial class MainForm
{
    private System.ComponentModel.IContainer? components = null;

    private Label lblFrom = null!;
    private TextBox txtFrom = null!;
    private Label lblPassword = null!;
    private TextBox txtPassword = null!;
    private CheckBox chkShowPassword = null!;
    private Label lblTo = null!;
    private TextBox txtTo = null!;
    private Label lblSubject = null!;
    private TextBox txtSubject = null!;
    private Label lblBody = null!;
    private TextBox txtBody = null!;
    private Label lblAttachments = null!;
    private ListBox lstAttachments = null!;
    private Button btnAddFile = null!;
    private Button btnRemoveFile = null!;
    private Label lblStatus = null!;
    private Button btnSend = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblFrom = new Label();
        txtFrom = new TextBox();
        lblPassword = new Label();
        txtPassword = new TextBox();
        chkShowPassword = new CheckBox();
        lblTo = new Label();
        txtTo = new TextBox();
        lblSubject = new Label();
        txtSubject = new TextBox();
        lblBody = new Label();
        txtBody = new TextBox();
        lblAttachments = new Label();
        lstAttachments = new ListBox();
        btnAddFile = new Button();
        btnRemoveFile = new Button();
        lblStatus = new Label();
        btnSend = new Button();

        SuspendLayout();

        // Form
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(540, 445);
        MinimumSize = new Size(500, 440);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Gửi Email (Gmail SMTP)";

        // Email gui
        lblFrom.AutoSize = true;
        lblFrom.Location = new Point(16, 19);
        lblFrom.Text = "Email gửi:";

        txtFrom.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtFrom.Location = new Point(116, 16);
        txtFrom.Size = new Size(408, 23);
        txtFrom.TabIndex = 0;

        // App Password
        lblPassword.AutoSize = true;
        lblPassword.Location = new Point(16, 51);
        lblPassword.Text = "App Password:";

        txtPassword.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtPassword.Location = new Point(116, 48);
        txtPassword.Size = new Size(342, 23);
        txtPassword.UseSystemPasswordChar = true;
        txtPassword.TabIndex = 1;

        chkShowPassword.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        chkShowPassword.Location = new Point(466, 50);
        chkShowPassword.Size = new Size(58, 20);
        chkShowPassword.Text = "Hiện";
        chkShowPassword.TabIndex = 2;
        chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;

        // Email nhan
        lblTo.AutoSize = true;
        lblTo.Location = new Point(16, 83);
        lblTo.Text = "Email nhận:";

        txtTo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtTo.Location = new Point(116, 80);
        txtTo.Size = new Size(408, 23);
        txtTo.TabIndex = 3;

        // Tieu de
        lblSubject.AutoSize = true;
        lblSubject.Location = new Point(16, 115);
        lblSubject.Text = "Tiêu đề:";

        txtSubject.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtSubject.Location = new Point(116, 112);
        txtSubject.Size = new Size(408, 23);
        txtSubject.TabIndex = 4;

        // Noi dung
        lblBody.AutoSize = true;
        lblBody.Location = new Point(16, 147);
        lblBody.Text = "Nội dung:";

        txtBody.AcceptsReturn = true;
        txtBody.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        txtBody.Location = new Point(116, 144);
        txtBody.Multiline = true;
        txtBody.ScrollBars = ScrollBars.Vertical;
        txtBody.Size = new Size(408, 156);
        txtBody.TabIndex = 5;

        // Tep dinh kem
        lblAttachments.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        lblAttachments.AutoSize = true;
        lblAttachments.Location = new Point(16, 314);
        lblAttachments.Text = "Đính kèm:";

        lstAttachments.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lstAttachments.FormattingEnabled = true;
        lstAttachments.Location = new Point(116, 312);
        lstAttachments.Size = new Size(314, 79);
        lstAttachments.TabIndex = 6;

        btnAddFile.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnAddFile.Location = new Point(438, 312);
        btnAddFile.Size = new Size(86, 28);
        btnAddFile.Text = "Chọn tệp...";
        btnAddFile.TabIndex = 7;
        btnAddFile.Click += btnAddFile_Click;

        btnRemoveFile.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnRemoveFile.Location = new Point(438, 346);
        btnRemoveFile.Size = new Size(86, 28);
        btnRemoveFile.Text = "Xóa tệp";
        btnRemoveFile.TabIndex = 8;
        btnRemoveFile.Click += btnRemoveFile_Click;

        // Trang thai & nut Gui
        lblStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lblStatus.AutoEllipsis = true;
        lblStatus.ForeColor = SystemColors.GrayText;
        lblStatus.Location = new Point(16, 408);
        lblStatus.Size = new Size(414, 20);
        lblStatus.Text = "SMTP: smtp.gmail.com:587 (STARTTLS)";

        btnSend.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnSend.Location = new Point(438, 401);
        btnSend.Size = new Size(86, 30);
        btnSend.Text = "Gửi";
        btnSend.TabIndex = 9;
        btnSend.Click += btnSend_Click;

        Controls.AddRange(new Control[]
        {
            lblFrom, txtFrom,
            lblPassword, txtPassword, chkShowPassword,
            lblTo, txtTo,
            lblSubject, txtSubject,
            lblBody, txtBody,
            lblAttachments, lstAttachments, btnAddFile, btnRemoveFile,
            lblStatus, btnSend
        });

        ResumeLayout(false);
        PerformLayout();
    }
}
