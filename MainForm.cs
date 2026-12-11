using NT106_EmailSender.Services;
using NT106_EmailSender.Ui;

namespace NT106_EmailSender;

public sealed class MainForm : Form
{
    private readonly SegmentedTabs _tabs;

    // Tab 1: Soạn thư
    private readonly Panel _composePage;
    private readonly RoundTextBox _txtFrom;
    private readonly RoundTextBox _txtPassword;
    private readonly ComboBox _cboPort;
    private readonly RoundTextBox _txtTo;
    private readonly RoundTextBox _txtSubject;
    private readonly RoundTextBox _txtBody;
    private readonly RoundButton _btnAddFiles;
    private readonly RoundButton _btnClearFiles;
    private readonly Label _lblAttachInfo;
    private readonly FlowLayoutPanel _attachChips;
    private readonly Label _lblStatus;
    private readonly LinkLabel _lnkViewLog;
    private readonly RoundButton _btnSend;

    // Tab 2: Nhật ký SMTP
    private readonly RoundPanel _logCard;
    private readonly RichTextBox _rtbLog;
    private readonly RoundButton _btnCopyLog;
    private readonly RoundButton _btnSaveLog;

    private readonly List<string> _attachments = [];
    private string _lastProtocolLog = string.Empty;

    private int Px(int logicalPixels) => LogicalToDeviceUnits(logicalPixels);

    public MainForm()
    {
        Text = "NT106 Mail — Gửi Email SMTP (MailKit)";
        BackColor = Theme.PageBg;
        Font = Theme.BodyFont;
        AutoScaleMode = AutoScaleMode.Dpi;
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(Px(790), Px(620));
        MinimumSize = new Size(Px(680), Px(540));
        DoubleBuffered = true;

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            Padding = new Padding(Px(20), Px(14), Px(20), Px(16)),
            BackColor = Theme.PageBg
        };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
        Controls.Add(root);

        // 1. Header phong cách Lab05 Bài 3
        var headerRow = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 2,
            BackColor = Theme.PageBg,
            Margin = new Padding(0, 0, 0, Px(12))
        };
        headerRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        headerRow.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

        headerRow.Controls.Add(BuildTitleBlock(), 0, 0);

        _tabs = new SegmentedTabs
        {
            Size = new Size(Px(240), Px(38)),
            Margin = new Padding(Px(14), Px(14), 0, 0),
            Anchor = AnchorStyles.Right | AnchorStyles.Bottom,
            Tabs = ["Soạn thư", "Nhật ký SMTP"]
        };
        _tabs.SelectedIndexChanged += (_, _) => SwitchTab(_tabs.SelectedIndex);
        headerRow.Controls.Add(_tabs, 1, 0);
        root.Controls.Add(headerRow, 0, 0);

        // Host chuyển giữa 2 tab
        var pageHost = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Theme.PageBg,
            Margin = Padding.Empty
        };
        root.Controls.Add(pageHost, 0, 1);

        // 2. Trang Soạn thư
        _composePage = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Theme.PageBg
        };
        pageHost.Controls.Add(_composePage);

        var composeStack = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = Theme.PageBg
        };
        composeStack.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        composeStack.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        composeStack.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
        _composePage.Controls.Add(composeStack);

        // --- CARD 1: TÀI KHOẢN GMAIL SMTP ---
        var authCard = new RoundPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            CornerRadius = 12,
            FillColor = Theme.Surface,
            BorderColor = Theme.CardBorder,
            Padding = new Padding(Px(16), Px(12), Px(16), Px(14)),
            Margin = new Padding(0, 0, 0, Px(10))
        };
        composeStack.Controls.Add(authCard, 0, 0);

        var authGrid = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 3,
            RowCount = 3,
            BackColor = Theme.Surface
        };
        authGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 41f));
        authGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 39f));
        authGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20f));
        authCard.Controls.Add(authGrid);

        var lblAuthHeading = new Label
        {
            Text = "Tài khoản Gmail SMTP (smtp.gmail.com)",
            Font = Theme.HeadingFont,
            ForeColor = Theme.Primary,
            AutoSize = true,
            Margin = new Padding(0, 0, 0, Px(6))
        };
        authGrid.Controls.Add(lblAuthHeading, 0, 0);
        authGrid.SetColumnSpan(lblAuthHeading, 3);

        authGrid.Controls.Add(CreateFieldLabel("Gmail gửi *", new Padding(0, 0, Px(10), Px(3))), 0, 1);
        authGrid.Controls.Add(CreateFieldLabel("App password (16 ký tự) *", new Padding(0, 0, Px(10), Px(3))), 1, 1);
        authGrid.Controls.Add(CreateFieldLabel("Cổng bảo mật", new Padding(0, 0, 0, Px(3))), 2, 1);

        _txtFrom = new RoundTextBox
        {
            Dock = DockStyle.Fill,
            Height = Px(36),
            Margin = new Padding(0, 0, Px(10), 0),
            Placeholder = "your-email@gmail.com",
            Value = Environment.GetEnvironmentVariable("NT106_GMAIL_USER") ?? string.Empty
        };
        authGrid.Controls.Add(_txtFrom, 0, 2);

        _txtPassword = new RoundTextBox
        {
            Dock = DockStyle.Fill,
            Height = Px(36),
            Margin = new Padding(0, 0, Px(10), 0),
            Placeholder = "Dán App password",
            IsPassword = true
        };
        authGrid.Controls.Add(_txtPassword, 1, 2);

        _cboPort = new ComboBox
        {
            Dock = DockStyle.Fill,
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = Theme.BodyFont,
            BackColor = Theme.InputBg,
            ForeColor = Theme.TextPrimary,
            Margin = new Padding(0, Px(3), 0, 0)
        };
        _cboPort.Items.AddRange(["587 (STARTTLS)", "465 (SSL/TLS)"]);
        _cboPort.SelectedIndex = 0;
        authGrid.Controls.Add(_cboPort, 2, 2);

        // --- CARD 2: SOẠN THƯ & ĐÍNH KÈM ---
        var mailCard = new RoundPanel
        {
            Dock = DockStyle.Fill,
            CornerRadius = 12,
            FillColor = Theme.Surface,
            BorderColor = Theme.CardBorder,
            Padding = new Padding(Px(16), Px(12), Px(16), Px(14)),
            Margin = Padding.Empty
        };
        composeStack.Controls.Add(mailCard, 0, 1);

        var mailLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 7,
            BackColor = Theme.Surface
        };
        mailLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        mailLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize)); // 0: Heading
        mailLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize)); // 1: Người nhận + Chủ đề
        mailLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize)); // 2: Label Nội dung
        mailLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f)); // 3: Nội dung co giãn tự nhiên
        mailLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize)); // 4: Chips đính kèm
        mailLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize)); // 5: Trạng thái
        mailLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize)); // 6: Thanh nút dưới cùng
        mailCard.Controls.Add(mailLayout);

        mailLayout.Controls.Add(new Label
        {
            Text = "Nội dung email",
            Font = Theme.HeadingFont,
            ForeColor = Theme.Primary,
            AutoSize = true,
            Margin = new Padding(0, 0, 0, Px(6))
        }, 0, 0);

        var metaGrid = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 2,
            RowCount = 2,
            BackColor = Theme.Surface,
            Margin = new Padding(0, 0, 0, Px(8))
        };
        metaGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
        metaGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));

        metaGrid.Controls.Add(CreateFieldLabel("Người nhận *", new Padding(0, 0, Px(10), Px(3))), 0, 0);
        metaGrid.Controls.Add(CreateFieldLabel("Chủ đề (tiếng Việt) *", new Padding(0, 0, 0, Px(3))), 1, 0);

        _txtTo = new RoundTextBox
        {
            Dock = DockStyle.Fill,
            Height = Px(36),
            Margin = new Padding(0, 0, Px(10), 0),
            Placeholder = "nguoinhan@gmail.com (cách nhau bằng dấu phẩy)"
        };
        metaGrid.Controls.Add(_txtTo, 0, 1);

        _txtSubject = new RoundTextBox
        {
            Dock = DockStyle.Fill,
            Height = Px(36),
            Margin = Padding.Empty,
            Placeholder = "Ví dụ: Báo cáo thực hành Chương 5 — NT106"
        };
        metaGrid.Controls.Add(_txtSubject, 1, 1);
        mailLayout.Controls.Add(metaGrid, 0, 1);

        mailLayout.Controls.Add(CreateFieldLabel("Nội dung thư", new Padding(0, 0, 0, Px(3))), 0, 2);

        _txtBody = new RoundTextBox
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 0, 0, Px(8)),
            IsMultiline = true,
            Placeholder = "Nhập nội dung email tiếng Việt có dấu..."
        };
        mailLayout.Controls.Add(_txtBody, 0, 3);

        _attachChips = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            MaximumSize = new Size(Px(720), Px(64)),
            AutoScroll = true,
            BackColor = Theme.Surface,
            Margin = new Padding(0, 0, 0, Px(6)),
            Visible = false
        };
        mailLayout.Controls.Add(_attachChips, 0, 4);

        var statusRow = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 2,
            BackColor = Theme.Surface,
            Margin = new Padding(0, 0, 0, Px(6))
        };
        statusRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        statusRow.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

        _lblStatus = new Label
        {
            AutoSize = true,
            Font = Theme.SmallFont,
            ForeColor = Theme.TextSecondary,
            Text = string.Empty,
            Margin = new Padding(0, Px(1), Px(8), Px(1))
        };
        statusRow.Controls.Add(_lblStatus, 0, 0);

        _lnkViewLog = new LinkLabel
        {
            Text = "Xem nhật ký SMTP →",
            Font = Theme.LabelFont,
            LinkColor = Theme.Primary,
            ActiveLinkColor = Theme.PrimaryHover,
            LinkBehavior = LinkBehavior.HoverUnderline,
            AutoSize = true,
            Visible = false,
            Margin = new Padding(0, Px(1), 0, Px(1))
        };
        _lnkViewLog.LinkClicked += (_, _) => _tabs.SelectedIndex = 1;
        statusRow.Controls.Add(_lnkViewLog, 1, 0);
        mailLayout.Controls.Add(statusRow, 0, 5);

        // Thanh hành động dưới cùng AutoSize để không bao giờ bị cắt mất nút
        var actionBar = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 4,
            BackColor = Theme.Surface,
            Margin = Padding.Empty
        };
        actionBar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        actionBar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        actionBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        actionBar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

        _btnAddFiles = new RoundButton
        {
            Text = "+ Đính kèm tệp",
            Variant = ButtonVariant.Outline,
            Font = Theme.ButtonFont,
            Size = new Size(Px(140), Px(38)),
            CornerRadius = 8,
            Margin = new Padding(0, Px(2), Px(8), Px(2))
        };
        _btnAddFiles.Click += OnAddFilesClick;
        actionBar.Controls.Add(_btnAddFiles, 0, 0);

        _btnClearFiles = new RoundButton
        {
            Text = "Xóa tệp",
            Variant = ButtonVariant.Subtle,
            Font = Theme.SmallFont,
            Size = new Size(Px(82), Px(38)),
            CornerRadius = 8,
            Margin = new Padding(0, Px(2), Px(10), Px(2)),
            Enabled = false
        };
        _btnClearFiles.Click += (_, _) =>
        {
            _attachments.Clear();
            RefreshAttachmentChips();
        };
        actionBar.Controls.Add(_btnClearFiles, 1, 0);

        _lblAttachInfo = new Label
        {
            Text = "0 tệp · 0 KB / 25 MB",
            Font = Theme.SmallFont,
            ForeColor = Theme.TextSecondary,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft
        };
        actionBar.Controls.Add(_lblAttachInfo, 2, 0);

        _btnSend = new RoundButton
        {
            Text = "Gửi email  →",
            Variant = ButtonVariant.Primary,
            Font = Theme.ButtonFont,
            Size = new Size(Px(162), Px(38)),
            CornerRadius = 9,
            Margin = new Padding(Px(10), Px(2), 0, Px(2))
        };
        _btnSend.Click += OnSendClick;
        actionBar.Controls.Add(_btnSend, 3, 0);
        mailLayout.Controls.Add(actionBar, 0, 6);

        // 3. Trang Nhật ký SMTP (Tab 2)
        _logCard = new RoundPanel
        {
            Dock = DockStyle.Fill,
            CornerRadius = 12,
            FillColor = Theme.Surface,
            BorderColor = Theme.CardBorder,
            Padding = new Padding(Px(16), Px(12), Px(16), Px(14)),
            Visible = false
        };
        pageHost.Controls.Add(_logCard);

        var logLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 4,
            BackColor = Theme.Surface
        };
        logLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        logLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        logLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        logLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
        logLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        _logCard.Controls.Add(logLayout);

        logLayout.Controls.Add(new Label
        {
            Text = "Nhật ký giao thức SMTP (MailKit ProtocolLogger)",
            Font = Theme.HeadingFont,
            ForeColor = Theme.Primary,
            AutoSize = true,
            Margin = new Padding(0, 0, 0, Px(3))
        }, 0, 0);

        logLayout.Controls.Add(new Label
        {
            Text = "Hiển thị đầy đủ EHLO, STARTTLS, AUTH (đã che mật khẩu), MAIL FROM, RCPT TO, DATA và mã 250.",
            Font = Theme.SmallFont,
            ForeColor = Theme.TextSecondary,
            AutoSize = true,
            Margin = new Padding(0, 0, 0, Px(10))
        }, 0, 1);

        var logFrame = new RoundPanel
        {
            Dock = DockStyle.Fill,
            CornerRadius = 10,
            FillColor = Theme.LogBg,
            BorderColor = Theme.BorderDefault,
            Padding = new Padding(Px(10)),
            Margin = new Padding(0, 0, 0, Px(10))
        };
        logLayout.Controls.Add(logFrame, 0, 2);

        _rtbLog = new RichTextBox
        {
            Dock = DockStyle.Fill,
            BorderStyle = BorderStyle.None,
            ReadOnly = true,
            BackColor = Theme.LogBg,
            ForeColor = Theme.TextPrimary,
            Font = Theme.MonoFont,
            WordWrap = true,
            ScrollBars = RichTextBoxScrollBars.Vertical,
            Text = "Chưa có nhật ký SMTP. Hãy gửi một email ở tab \"Soạn thư\"."
        };
        logFrame.Controls.Add(_rtbLog);

        var logBtnBar = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            FlowDirection = FlowDirection.RightToLeft,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            WrapContents = false,
            BackColor = Theme.Surface,
            Margin = Padding.Empty
        };

        _btnSaveLog = new RoundButton
        {
            Text = "Lưu ra tệp .txt",
            Variant = ButtonVariant.Subtle,
            Font = Theme.ButtonFont,
            Size = new Size(Px(146), Px(38)),
            CornerRadius = 8,
            Margin = new Padding(Px(10), 0, 0, 0),
            Enabled = false
        };
        _btnSaveLog.Click += OnSaveLogClick;
        logBtnBar.Controls.Add(_btnSaveLog);

        _btnCopyLog = new RoundButton
        {
            Text = "Sao chép nhật ký",
            Variant = ButtonVariant.Outline,
            Font = Theme.ButtonFont,
            Size = new Size(Px(158), Px(38)),
            CornerRadius = 8,
            Margin = Padding.Empty,
            Enabled = false
        };
        _btnCopyLog.Click += (_, _) =>
        {
            if (!string.IsNullOrEmpty(_lastProtocolLog))
            {
                Clipboard.SetText(_lastProtocolLog);
                MessageBox.Show("Đã sao chép nhật ký SMTP vào Clipboard.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        };
        logBtnBar.Controls.Add(_btnCopyLog);
        logLayout.Controls.Add(logBtnBar, 0, 3);
    }

    private Control BuildTitleBlock()
    {
        var container = new TableLayoutPanel
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 2,
            RowCount = 3,
            BackColor = Theme.PageBg,
            Margin = Padding.Empty
        };
        container.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        container.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

        var accentBar = new Panel
        {
            Width = Px(5),
            Height = Px(54),
            BackColor = Theme.Primary,
            Margin = new Padding(0, Px(2), Px(12), Px(2))
        };
        container.Controls.Add(accentBar, 0, 0);
        container.SetRowSpan(accentBar, 3);

        var lblTag = new Label
        {
            Text = "NT106 CHƯƠNG 5  •  EMAIL SERVER",
            Font = Theme.BrandTagFont,
            ForeColor = Theme.Primary,
            BackColor = Theme.PrimaryTint,
            Padding = new Padding(Px(6), Px(2), Px(6), Px(2)),
            AutoSize = true,
            Margin = new Padding(0, 0, 0, Px(3))
        };
        container.Controls.Add(lblTag, 1, 0);

        container.Controls.Add(new Label
        {
            Text = "Gửi Email SMTP (MailKit)",
            Font = Theme.BrandFont,
            ForeColor = Theme.TextPrimary,
            AutoSize = true,
            Margin = new Padding(0, 0, 0, Px(2))
        }, 1, 1);

        container.Controls.Add(new Label
        {
            Text = "Gửi thư tiếng Việt UTF-8 và tệp đính kèm bằng Gmail App Password",
            Font = Theme.SmallFont,
            ForeColor = Theme.TextSecondary,
            AutoSize = true,
            Margin = Padding.Empty
        }, 1, 2);

        return container;
    }

    private static Label CreateFieldLabel(string text, Padding margin) => new()
    {
        Text = text,
        Font = Theme.LabelFont,
        ForeColor = Theme.TextSecondary,
        AutoSize = true,
        Margin = margin
    };

    private void SwitchTab(int index)
    {
        _composePage.Visible = index == 0;
        _logCard.Visible = index == 1;
    }

    private void OnAddFilesClick(object? sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog
        {
            Title = "Chọn tệp đính kèm",
            Multiselect = true,
            Filter = "Tất cả tệp (*.*)|*.*"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        foreach (var file in dialog.FileNames)
        {
            if (!_attachments.Contains(file, StringComparer.OrdinalIgnoreCase))
            {
                _attachments.Add(file);
            }
        }

        RefreshAttachmentChips();
    }

    private void RefreshAttachmentChips()
    {
        _attachChips.SuspendLayout();
        _attachChips.Controls.Clear();

        long totalBytes = 0;
        foreach (var path in _attachments)
        {
            long size = File.Exists(path) ? new FileInfo(path).Length : 0;
            totalBytes += size;
            _attachChips.Controls.Add(CreateAttachmentChip(path, size));
        }

        _attachChips.Visible = _attachments.Count > 0;
        _attachChips.ResumeLayout(true);

        bool overLimit = totalBytes > MailSender.MaxTotalAttachmentBytes;
        _lblAttachInfo.Text = $"{_attachments.Count} tệp · {Theme.FormatFileSize(totalBytes)} / 25 MB";
        _lblAttachInfo.ForeColor = overLimit ? Theme.Error : Theme.TextSecondary;
        _btnClearFiles.Enabled = _attachments.Count > 0;
    }

    private Control CreateAttachmentChip(string filePath, long sizeBytes)
    {
        var chip = new RoundPanel
        {
            Height = Px(28),
            CornerRadius = 14,
            FillColor = Theme.PrimaryTint,
            BorderColor = Theme.BorderDefault,
            Margin = new Padding(0, 0, Px(6), Px(4))
        };

        string shortName = Path.GetFileName(filePath);
        if (shortName.Length > 26) shortName = shortName[..23] + "...";

        var lbl = new Label
        {
            Text = $"{shortName} ({Theme.FormatFileSize(sizeBytes)})",
            Font = Theme.SmallFont,
            ForeColor = Theme.TextPrimary,
            AutoSize = true,
            BackColor = Theme.PrimaryTint
        };
        lbl.Location = new Point(Px(10), (chip.Height - lbl.PreferredHeight) / 2);

        var btnRemove = new Label
        {
            Text = "✕",
            Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
            ForeColor = Theme.Primary,
            AutoSize = false,
            Size = new Size(Px(20), Px(20)),
            TextAlign = ContentAlignment.MiddleCenter,
            Cursor = Cursors.Hand,
            BackColor = Theme.PrimaryTint
        };
        btnRemove.Location = new Point(lbl.Right + Px(2), (chip.Height - btnRemove.Height) / 2);
        btnRemove.Click += (_, _) =>
        {
            _attachments.Remove(filePath);
            RefreshAttachmentChips();
        };

        chip.Width = btnRemove.Right + Px(6);
        chip.Controls.Add(lbl);
        chip.Controls.Add(btnRemove);
        return chip;
    }

    private async void OnSendClick(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(_txtSubject.Value))
        {
            SetStatus("Vui lòng nhập chủ đề email.", isError: true);
            return;
        }

        int port = _cboPort.SelectedIndex == 1 ? 465 : 587;
        SetSendingState(true);
        SetStatus($"Đang kết nối smtp.gmail.com:{port} và gửi email...", isError: false, neutral: true);

        var request = new MailRequest(
            FromEmail: _txtFrom.Value,
            AppPassword: _txtPassword.Value,
            Port: port,
            ToRaw: _txtTo.Value,
            Subject: _txtSubject.Value,
            Body: _txtBody.Value,
            AttachmentPaths: [.. _attachments]
        );

        try
        {
            var result = await MailSender.SendAsync(request);
            if (!string.IsNullOrWhiteSpace(result.ProtocolLog))
            {
                UpdateProtocolLog(result.ProtocolLog);
                _lnkViewLog.Visible = true;
            }
            SetStatus(result.Message, isError: !result.Success);
        }
        finally
        {
            SetSendingState(false);
        }
    }

    private void SetSendingState(bool sending)
    {
        _btnSend.Enabled = !sending;
        _btnAddFiles.Enabled = !sending;
        _btnClearFiles.Enabled = !sending && _attachments.Count > 0;
        _cboPort.Enabled = !sending;
        _btnSend.Text = sending ? "Đang gửi..." : "Gửi email  →";
        Cursor = sending ? Cursors.WaitCursor : Cursors.Default;
    }

    private void SetStatus(string text, bool isError, bool neutral = false)
    {
        _lblStatus.Text = text;
        _lblStatus.ForeColor = neutral
            ? Theme.TextSecondary
            : isError ? Theme.Error : Theme.Success;
    }

    private void UpdateProtocolLog(string rawLog)
    {
        _lastProtocolLog = rawLog;
        _btnCopyLog.Enabled = true;
        _btnSaveLog.Enabled = true;

        _rtbLog.SuspendLayout();
        _rtbLog.Clear();

        foreach (var line in rawLog.Replace("\r\n", "\n").Split('\n'))
        {
            Color lineColor = Theme.TextPrimary;
            if (line.Contains("C: ")) lineColor = Theme.Primary;
            else if (line.Contains("S: ")) lineColor = Theme.ServerLogText;

            _rtbLog.SelectionStart = _rtbLog.TextLength;
            _rtbLog.SelectionLength = 0;
            _rtbLog.SelectionColor = lineColor;
            _rtbLog.AppendText(line + Environment.NewLine);
        }

        _rtbLog.SelectionStart = 0;
        _rtbLog.ScrollToCaret();
        _rtbLog.ResumeLayout();
    }

    private void OnSaveLogClick(object? sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(_lastProtocolLog)) return;

        using var dialog = new SaveFileDialog
        {
            Title = "Lưu nhật ký SMTP",
            Filter = "Text file (*.txt)|*.txt",
            FileName = $"smtp-log-{DateTime.Now:yyyyMMdd-HHmmss}.txt"
        };

        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            File.WriteAllText(dialog.FileName, _lastProtocolLog);
            MessageBox.Show("Đã lưu nhật ký SMTP thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
