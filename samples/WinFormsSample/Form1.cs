using LucideSharp.WinForms;

namespace WinFormsSample;

public partial class Form1 : Form
{
    private readonly LucideIcon _previewIcon;
    private readonly ComboBox _iconCombo;
    private readonly TrackBar _sizeTrack;
    private readonly TrackBar _strokeTrack;
    private readonly ComboBox _rendererCombo;
    private readonly ComboBox _flipCombo;
    private readonly CheckBox _spinCheck;
    private readonly Button _colorButton;
    private readonly ToolStripStatusLabel _statusLabel;
    private readonly ToolStrip _toolStrip;

    public Form1()
    {
        InitializeComponent();
        Text = "LucideSharp WinForms Sample";
        Font = new Font("Segoe UI", 9F);
        BackColor = Color.FromArgb(248, 249, 252);
        ClientSize = LogicalToDeviceUnits(new Size(960, 540));
        MinimumSize = LogicalToDeviceUnits(new Size(840, 540));
        StartPosition = FormStartPosition.CenterScreen;

        var title = new Label
        {
            Text = "LucideSharp Demo",
            Font = new Font("Segoe UI Semibold", 18F),
            AutoSize = true,
            Margin = Scaled(6, 0, 6, 8)
        };

        var previewCard = CreateCard("LucideIcon control");
        _previewIcon = new LucideIcon
        {
            Kind = LucideKind.Heart,
            IconSize = 96,
            ForeColor = Color.FromArgb(220, 38, 38),
            Dock = DockStyle.Fill,
            ContextMenuStrip = CreatePreviewMenu()
        };
        AddRow(previewCard, _previewIcon, SizeType.Percent);
        AddRow(previewCard, new Label
        {
            Text = "Right-click the icon for a menu",
            ForeColor = Color.DimGray,
            AutoSize = true,
            Anchor = AnchorStyles.None
        });

        var settingsCard = CreateCard("Settings", columns: 2);
        _iconCombo = AddLabeledCombo(settingsCard, "Icon", LucideKind.Heart, LucideKind.Star, LucideKind.Settings, LucideKind.Search, LucideKind.LoaderCircle);
        _iconCombo.SelectedIndexChanged += (_, _) =>
        {
            _previewIcon.Kind = (LucideKind)_iconCombo.SelectedItem!;
            UpdateStatus();
        };

        _sizeTrack = AddLabeledTrackBar(settingsCard, "Size", 16, 128, 96, tickFrequency: 16);
        _sizeTrack.ValueChanged += (_, _) =>
        {
            _previewIcon.IconSize = _sizeTrack.Value;
            UpdateStatus();
        };

        _strokeTrack = AddLabeledTrackBar(settingsCard, "Stroke width", 1, 4, 2, tickFrequency: 1);
        _strokeTrack.ValueChanged += (_, _) =>
        {
            _previewIcon.StrokeWidth = _strokeTrack.Value;
            UpdateStatus();
        };

        _rendererCombo = AddLabeledCombo(settingsCard, "Renderer", RenderEngine.SvgSkia, RenderEngine.ClassicSvg);
        _rendererCombo.SelectedIndexChanged += (_, _) =>
        {
            _previewIcon.RenderEngine = (RenderEngine)_rendererCombo.SelectedItem!;
            UpdateStatus();
        };

        _flipCombo = AddLabeledCombo(settingsCard, "Flip", FlipMode.None, FlipMode.Horizontal, FlipMode.Vertical, FlipMode.Both);
        _flipCombo.SelectedIndexChanged += (_, _) =>
        {
            _previewIcon.Flip = (FlipMode)_flipCombo.SelectedItem!;
            UpdateStatus();
        };

        _spinCheck = new CheckBox
        {
            Text = "Spin",
            AutoSize = true,
            Anchor = AnchorStyles.Left
        };
        _spinCheck.CheckedChanged += (_, _) =>
        {
            _previewIcon.Spin = _spinCheck.Checked;
            UpdateStatus();
        };

        _colorButton = new Button
        {
            Text = "Pick color…",
            AutoSize = true,
            Padding = Scaled(8, 2, 8, 2),
            Anchor = AnchorStyles.Left
        };
        _colorButton.Click += (_, _) =>
        {
            using var dialog = new ColorDialog { Color = _previewIcon.ForeColor, FullOpen = true };
            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                _previewIcon.ForeColor = dialog.Color;
                UpdateStatus();
            }
        };
        AddRow(settingsCard, _spinCheck, _colorButton);
        AddFiller(settingsCard);

        var staticCard = CreateCard("Static API");
        var staticPicture = new PictureBox
        {
            Dock = DockStyle.Fill,
            SizeMode = PictureBoxSizeMode.CenterImage,
            Image = Lucide.GetImage(LucideKind.Star, 72, Color.Goldenrod)
        };
        AddRow(staticCard, staticPicture, SizeType.Percent);

        var refreshStaticButton = new Button
        {
            Text = "Refresh static image",
            AutoSize = true,
            Padding = Scaled(8, 2, 8, 2),
            Dock = DockStyle.Fill
        };
        refreshStaticButton.Click += (_, _) =>
        {
            staticPicture.Image?.Dispose();
            staticPicture.Image = Lucide.GetImage(
                (LucideKind)_iconCombo.SelectedItem!,
                _sizeTrack.Value,
                _previewIcon.ForeColor,
                _strokeTrack.Value,
                0f,
                (FlipMode)_flipCombo.SelectedItem!,
                (RenderEngine)_rendererCombo.SelectedItem!);
        };
        AddRow(staticCard, refreshStaticButton);

        var clearCacheButton = new Button
        {
            Text = "Clear bitmap cache",
            AutoSize = true,
            Padding = Scaled(8, 2, 8, 2),
            Dock = DockStyle.Fill
        };
        clearCacheButton.Click += (_, _) =>
        {
            Lucide.ClearCache();
            UpdateStatus("Bitmap cache cleared.");
        };
        AddRow(staticCard, clearCacheButton);

        _toolStrip = new ToolStrip
        {
            Dock = DockStyle.Top,
            GripStyle = ToolStripGripStyle.Hidden,
            Padding = Scaled(8, 2, 8, 2)
        };

        _toolStrip.Items.Add(new IconToolStripButton
        {
            Text = "Home",
            Kind = LucideKind.Heart,
            IconColor = Color.IndianRed,
            IconSize = 20,
            DisplayStyle = ToolStripItemDisplayStyle.Image
        });
        _toolStrip.Items.Add(new IconToolStripButton
        {
            Text = "Search",
            Kind = LucideKind.Search,
            IconColor = Color.SteelBlue,
            IconSize = 20,
            DisplayStyle = ToolStripItemDisplayStyle.Image
        });
        _toolStrip.Items.Add(new IconToolStripButton
        {
            Text = "Settings",
            Kind = LucideKind.Settings,
            IconColor = Color.DimGray,
            IconSize = 20,
            DisplayStyle = ToolStripItemDisplayStyle.Image
        });
        var moreMenu = new IconDropDownButton
        {
            Text = "More",
            Kind = LucideKind.Ellipsis,
            IconColor = Color.SlateGray,
            IconSize = 20,
            DisplayStyle = ToolStripItemDisplayStyle.Image
        };
        moreMenu.DropDownItems.Add(new IconToolStripMenuItem("Option A", LucideKind.Circle)
        {
            IconColor = Color.SteelBlue,
            IconSize = 16
        });
        moreMenu.DropDownItems.Add(new IconToolStripMenuItem("Option B", LucideKind.Square)
        {
            IconColor = Color.SeaGreen,
            IconSize = 16
        });
        _toolStrip.Items.Add(moreMenu);

        var saveSplit = new IconToolStripSplitButton
        {
            Text = "Save",
            Kind = LucideKind.Save,
            IconColor = Color.ForestGreen,
            IconSize = 20,
            DisplayStyle = ToolStripItemDisplayStyle.Image
        };
        saveSplit.DropDownItems.Add(new IconToolStripMenuItem("Save", LucideKind.Save)
        {
            IconColor = Color.ForestGreen,
            IconSize = 16
        });
        saveSplit.DropDownItems.Add(new IconToolStripMenuItem("Save As…", LucideKind.FileDown)
        {
            IconColor = Color.DimGray,
            IconSize = 16
        });
        saveSplit.DropDownItems.Add(new IconToolStripMenuItem("Export", LucideKind.Upload)
        {
            IconColor = Color.SteelBlue,
            IconSize = 16
        });
        _toolStrip.Items.Add(saveSplit);

        _toolStrip.Items.Add(new ToolStripSeparator());
        _toolStrip.Items.Add(new ToolStripLabel("ToolStrip icons via IconToolStripButton / IconDropDownButton / IconToolStripSplitButton"));

        var buttonRow = new FlowLayoutPanel
        {
            AutoSize = true,
            Dock = DockStyle.Fill,
            Margin = Scaled(6, 10, 6, 0)
        };

        foreach (var kind in new[] { LucideKind.Heart, LucideKind.Star, LucideKind.Settings, LucideKind.Search })
        {
            var button = new IconButton
            {
                Text = kind.ToString(),
                Kind = kind,
                IconColor = Color.White,
                IconSize = 20,
                Size = LogicalToDeviceUnits(new Size(130, 36)),
                TextImageRelation = TextImageRelation.ImageBeforeText,
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Margin = Scaled(0, 0, 12, 0)
            };
            button.FlatAppearance.BorderSize = 0;
            button.Click += (_, _) =>
            {
                _iconCombo.SelectedItem = kind;
                _previewIcon.Kind = kind;
                UpdateStatus();
            };
            buttonRow.Controls.Add(button);
        }

        var cards = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1, Margin = Padding.Empty };
        cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30));
        cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42));
        cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28));
        cards.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        cards.Controls.AddRange(new Control[] { previewCard, settingsCard, staticCard });

        var page = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, Padding = Scaled(14, 12, 14, 12) };
        AddRow(page, title);
        AddRow(page, cards, SizeType.Percent);
        AddRow(page, buttonRow);

        _statusLabel = new ToolStripStatusLabel { ForeColor = Color.DimGray };
        var statusStrip = new StatusStrip();
        statusStrip.Items.Add(_statusLabel);

        // Docking starts with the control added last, so the page fills what the strips leave over.
        Controls.Add(page);
        Controls.Add(statusStrip);
        Controls.Add(_toolStrip);

        UpdateStatus();
    }

    /// <summary>Ordinary menu items that get their icons from one <see cref="LucideMenuIcons"/> component.</summary>
    private ContextMenuStrip CreatePreviewMenu()
    {
        components ??= new System.ComponentModel.Container();
        var menu = new ContextMenuStrip(components);
        var icons = new LucideMenuIcons(components) { IconColor = Color.SteelBlue };

        var pickColor = new ToolStripMenuItem("Pick color…", null, (_, _) => _colorButton.PerformClick());
        var toggleSpin = new ToolStripMenuItem("Toggle spin", null, (_, _) => _spinCheck.Checked = !_spinCheck.Checked);
        var clearCache = new ToolStripMenuItem("Clear bitmap cache", null, (_, _) =>
        {
            Lucide.ClearCache();
            UpdateStatus("Bitmap cache cleared.");
        });
        menu.Items.AddRange(new ToolStripItem[] { pickColor, toggleSpin, new ToolStripSeparator(), clearCache });

        icons.SetKind(pickColor, LucideKind.Palette);
        icons.SetKind(toggleSpin, LucideKind.RefreshCw);
        icons.SetKind(clearCache, LucideKind.Trash_2);
        icons.SetIconColor(clearCache, Color.Firebrick);
        return menu;
    }

    private Padding Scaled(int left, int top, int right, int bottom) => new(
        LogicalToDeviceUnits(left), LogicalToDeviceUnits(top), LogicalToDeviceUnits(right), LogicalToDeviceUnits(bottom));

    /// <summary>Creates a white, bordered table with a heading. Add content with <c>AddRow</c>.</summary>
    private TableLayoutPanel CreateCard(string heading, int columns = 1)
    {
        var card = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = columns,
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            Margin = Scaled(6, 0, 6, 0),
            Padding = Scaled(12, 10, 12, 10)
        };
        if (columns == 2)
        {
            card.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        }

        card.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        var label = new Label
        {
            Text = heading,
            Font = new Font("Segoe UI Semibold", 11F),
            AutoSize = true,
            Margin = Scaled(3, 0, 3, 10)
        };
        AddRow(card, label);
        card.SetColumnSpan(label, columns);
        return card;
    }

    private static void AddRow(TableLayoutPanel table, Control control, SizeType height = SizeType.AutoSize)
    {
        table.RowStyles.Add(new RowStyle(height, 100));
        table.Controls.Add(control, 0, table.RowCount++);
    }

    private static void AddRow(TableLayoutPanel table, Control left, Control right)
    {
        var row = table.RowCount;
        AddRow(table, left);
        table.Controls.Add(right, 1, row);
    }

    /// <summary>Takes the remaining height, so that the rows above stay together.</summary>
    private static void AddFiller(TableLayoutPanel table) =>
        AddRow(table, new Panel { Size = Size.Empty, Margin = Padding.Empty }, SizeType.Percent);

    private ComboBox AddLabeledCombo<T>(TableLayoutPanel card, string label, params T[] items)
    {
        var combo = new ComboBox
        {
            Dock = DockStyle.Fill,
            Margin = Scaled(3, 6, 3, 6),
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        combo.Items.AddRange(items.Cast<object>().ToArray());
        combo.SelectedIndex = 0;
        AddRow(card, CreateFieldLabel(label), combo);
        return combo;
    }

    private TrackBar AddLabeledTrackBar(TableLayoutPanel card, string label, int min, int max, int value, int tickFrequency)
    {
        var track = new TrackBar
        {
            Dock = DockStyle.Fill,
            Minimum = min,
            Maximum = max,
            TickFrequency = tickFrequency,
            Value = value
        };

        // The slider sits above its tick marks, so move the label up to match.
        var fieldLabel = CreateFieldLabel(label);
        fieldLabel.Margin = Scaled(3, 0, 16, 20);
        AddRow(card, fieldLabel, track);
        return track;
    }

    private Label CreateFieldLabel(string text) => new()
    {
        Text = text,
        AutoSize = true,
        Anchor = AnchorStyles.Left,
        Margin = Scaled(3, 0, 16, 0)
    };

    private void UpdateStatus(string? message = null)
    {
        _statusLabel.Text = message ??
            $"Preview: {_previewIcon.Kind}, Size={_previewIcon.IconSize}, Stroke={_previewIcon.StrokeWidth}, Renderer={_previewIcon.RenderEngine}, Flip={_previewIcon.Flip}, Spin={_previewIcon.Spin}";
    }
}