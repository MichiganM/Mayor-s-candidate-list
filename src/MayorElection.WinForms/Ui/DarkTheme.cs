using System.Drawing.Drawing2D;

namespace MayorElection.WinForms.Ui;

internal static class DarkTheme
{
    public static readonly Color Background = Color.FromArgb(16, 21, 31);
    public static readonly Color Surface = Color.FromArgb(27, 35, 49);
    public static readonly Color Elevated = Color.FromArgb(36, 47, 65);
    public static readonly Color Border = Color.FromArgb(53, 67, 88);
    public static readonly Color Text = Color.FromArgb(237, 242, 250);
    public static readonly Color Muted = Color.FromArgb(152, 167, 190);
    public static readonly Color Accent = Color.FromArgb(133, 171, 255);
    public static GraphicsPath Outline(Rectangle bounds, int radius = 10)
    {
        var path = new GraphicsPath();
        var diameter = Math.Min(radius * 2, Math.Min(bounds.Width, bounds.Height));
        if (diameter < 2) { path.AddRectangle(bounds); return path; }
        path.AddArc(bounds.Left, bounds.Top, diameter, diameter, 180, 90);
        path.AddArc(bounds.Right - diameter, bounds.Top, diameter, diameter, 270, 90);
        path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
        path.AddArc(bounds.Left, bounds.Bottom - diameter, diameter, diameter, 90, 90);
        path.CloseFigure();
        return path;
    }
    public static void Clip(Control control, int radius = 10)
    {
        if (control.Width < 2 || control.Height < 2) return;
        using var path = Outline(new Rectangle(0, 0, control.Width, control.Height), radius);
        var old = control.Region;
        control.Region = new Region(path);
        old?.Dispose();
    }
}

public sealed class RoundedButton : Button
{
    private bool hovered;
    public RoundedButton()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
        FlatStyle = FlatStyle.Flat; FlatAppearance.BorderSize = 0;
        BackColor = DarkTheme.Elevated; ForeColor = DarkTheme.Text;
        Cursor = Cursors.Hand; MinimumSize = new Size(110, 40);
    }
    protected override void OnResize(EventArgs e) { base.OnResize(e); DarkTheme.Clip(this); }
    protected override void OnMouseEnter(EventArgs e) { hovered = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { hovered = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using var path = DarkTheme.Outline(new Rectangle(0, 0, Width - 1, Height - 1));
        using var brush = new SolidBrush(hovered && Enabled ? DarkTheme.Border : BackColor);
        e.Graphics.FillPath(brush, path);
        using var pen = new Pen(Focused ? DarkTheme.Accent : DarkTheme.Border);
        e.Graphics.DrawPath(pen, path);
        TextRenderer.DrawText(e.Graphics, Text, Font, ClientRectangle,
            Enabled ? ForeColor : DarkTheme.Muted, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
    }
}

public sealed class RoundedInput : UserControl
{
    private readonly TextBox input = new() { BorderStyle = BorderStyle.None, BackColor = DarkTheme.Surface, ForeColor = DarkTheme.Text };
    public RoundedInput()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent; Height = 42; MinimumSize = new Size(80, 42);
        MaximumSize = new Size(0, 42); Dock = DockStyle.Top; TabStop = false;
        input.TextChanged += (_, _) => OnTextChanged(EventArgs.Empty);
        input.GotFocus += (_, _) => Invalidate(); input.LostFocus += (_, _) => Invalidate();
        Controls.Add(input); Resize += (_, _) => LayoutInput();
        FontChanged += (_, _) => { input.Font = Font; LayoutInput(); };
        LayoutInput();
    }
    [System.Diagnostics.CodeAnalysis.AllowNull]
    public override string Text { get => input.Text; set => input.Text = value ?? ""; }
    public int MaxLength { get => input.MaxLength; set => input.MaxLength = value; }
    public bool UseSystemPasswordChar { get => input.UseSystemPasswordChar; set => input.UseSystemPasswordChar = value; }
    public bool ReadOnly { get => input.ReadOnly; set => input.ReadOnly = value; }
    public void Clear() => input.Clear();
    public new bool Focus() => input.Focus();
    private void LayoutInput() => input.SetBounds(14, Math.Max(5, (Height - input.PreferredHeight) / 2), Math.Max(10, Width - 28), input.PreferredHeight);
    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using var path = DarkTheme.Outline(new Rectangle(0, 0, Width - 1, Height - 1));
        using var fill = new SolidBrush(DarkTheme.Surface); e.Graphics.FillPath(fill, path);
        using var pen = new Pen(ContainsFocus ? DarkTheme.Accent : DarkTheme.Border);
        e.Graphics.DrawPath(pen, path);
    }
}

public sealed class RoundedComboBox : UserControl
{
    private int selectedIndex = -1;
    public List<object> Items { get; } = new();
    public event EventHandler? SelectedIndexChanged;
    public int SelectedIndex
    {
        get => selectedIndex;
        set
        {
            if (value < -1 || value >= Items.Count) throw new ArgumentOutOfRangeException(nameof(value));
            if (selectedIndex == value) return;
            selectedIndex = value; Invalidate(); OnTextChanged(EventArgs.Empty);
            SelectedIndexChanged?.Invoke(this, EventArgs.Empty);
        }
    }
    public object? SelectedItem { get => selectedIndex >= 0 ? Items[selectedIndex] : null; set => SelectedIndex = value is null ? -1 : Items.IndexOf(value); }
    public RoundedComboBox()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor | ControlStyles.Selectable, true);
        BackColor = Color.Transparent; ForeColor = DarkTheme.Text;
        Height = 42; MaximumSize = new Size(0, 42); Dock = DockStyle.Top; Cursor = Cursors.Hand;
        TabStop = true; AccessibleRole = AccessibleRole.ComboBox;
    }
    protected override void OnClick(EventArgs e) { base.OnClick(e); Focus(); ShowOptions(); }
    protected override void OnEnter(EventArgs e) { base.OnEnter(e); Invalidate(); }
    protected override void OnLeave(EventArgs e) { base.OnLeave(e); Invalidate(); }
    protected override bool IsInputKey(Keys keyData) => keyData is Keys.Up or Keys.Down or Keys.Home or Keys.End || base.IsInputKey(keyData);
    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (Items.Count == 0) return;
        if (e.Alt && e.KeyCode == Keys.Down || e.KeyCode is Keys.Space or Keys.F4) ShowOptions();
        else if (e.KeyCode == Keys.Down) SelectedIndex = Math.Min(Items.Count - 1, selectedIndex + 1);
        else if (e.KeyCode == Keys.Up) SelectedIndex = Math.Max(0, selectedIndex - 1);
        else if (e.KeyCode == Keys.Home) SelectedIndex = 0;
        else if (e.KeyCode == Keys.End) SelectedIndex = Items.Count - 1;
        else return;
        e.Handled = true;
    }
    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using var outline = DarkTheme.Outline(new Rectangle(0, 0, Width - 1, Height - 1));
        using var fill = new SolidBrush(DarkTheme.Surface);
        e.Graphics.FillPath(fill, outline);
        using var border = new Pen(Focused ? DarkTheme.Accent : DarkTheme.Border);
        e.Graphics.DrawPath(border, outline);
        TextRenderer.DrawText(e.Graphics, SelectedItem?.ToString() ?? "", Font, new Rectangle(12, 0, Math.Max(1, Width - 40), Height),
            Enabled ? DarkTheme.Text : DarkTheme.Muted, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        using var pen = new Pen(DarkTheme.Muted, 1.6f);
        var x = Width - 18; var y = Height / 2;
        e.Graphics.DrawLines(pen, new Point[] { new(x - 4, y - 2), new(x, y + 2), new(x + 4, y - 2) });
    }
    private void ShowOptions()
    {
        if (Items.Count == 0 || !Enabled) return;
        using var popup = new Form { Text = "Выбор значения", FormBorderStyle = FormBorderStyle.None, ShowInTaskbar = false, BackColor = DarkTheme.Border,
            StartPosition = FormStartPosition.Manual, Padding = new Padding(1), Size = new Size(Width, Math.Min(330, Items.Count * 38 + 2)) };
        var list = new ListBox { Dock = DockStyle.Fill, BackColor = DarkTheme.Surface, ForeColor = DarkTheme.Text,
            BorderStyle = BorderStyle.None, Font = Font, ItemHeight = 38, DrawMode = DrawMode.OwnerDrawFixed, IntegralHeight = false };
        list.Items.AddRange(Items.ToArray()); list.SelectedIndex = Math.Max(0, SelectedIndex);
        list.DrawItem += (_, e) =>
        {
            if (e.Index < 0) return;
            using var brush = new SolidBrush((e.State & DrawItemState.Selected) != 0 ? DarkTheme.Elevated : DarkTheme.Surface);
            e.Graphics.FillRectangle(brush, e.Bounds);
            TextRenderer.DrawText(e.Graphics, list.Items[e.Index].ToString(), Font, Rectangle.Inflate(e.Bounds, -12, 0), DarkTheme.Text,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        };
        list.MouseClick += (_, e) => { if (list.IndexFromPoint(e.Location) >= 0) popup.DialogResult = DialogResult.OK; };
        list.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) popup.DialogResult = DialogResult.OK; else if (e.KeyCode == Keys.Escape) popup.Close(); };
        popup.Deactivate += (_, _) => popup.Close(); popup.Controls.Add(list);
        var location = PointToScreen(new Point(0, Height + 4)); var area = Screen.FromControl(this).WorkingArea;
        popup.Location = new Point(Math.Clamp(location.X, area.Left, Math.Max(area.Left, area.Right - Width)),
            location.Y + popup.Height <= area.Bottom ? location.Y : Math.Max(area.Top, location.Y - Height - popup.Height - 8));
        DarkTheme.Clip(popup, 10);
        if (popup.ShowDialog(FindForm()) == DialogResult.OK) SelectedIndex = list.SelectedIndex;
        Focus();
    }
}

public sealed class RoundedPanel : Panel
{
    public RoundedPanel()
    {
        BackColor = DarkTheme.Surface; DoubleBuffered = true; Padding = new Padding(1);
    }
    protected override void OnResize(EventArgs e) { base.OnResize(e); DarkTheme.Clip(this, 12); }
}

public sealed class RoundedDatePicker : UserControl
{
    private readonly RoundedInput input = new();
    public RoundedDatePicker()
    {
        Height = 42; MaximumSize = new Size(0, 42); Dock = DockStyle.Top; BackColor = DarkTheme.Background;
        var open = new RoundedButton { Text = "▾", Dock = DockStyle.Right, MinimumSize = new Size(38, 42), Width = 38, TabStop = false };
        input.Dock = DockStyle.Fill; input.MaxLength = 10;
        Controls.Add(input); Controls.Add(open); Value = DateTime.Today;
        open.Click += (_, _) =>
        {
            using var calendar = new CalendarWindow(Value);
            calendar.StartPosition = FormStartPosition.Manual;
            var screen = Screen.FromControl(this).WorkingArea;
            var location = PointToScreen(new Point(0, Height + 4));
            calendar.Location = new Point(Math.Clamp(location.X, screen.Left, Math.Max(screen.Left, screen.Right - calendar.Width)),
                location.Y + calendar.Height <= screen.Bottom ? location.Y : Math.Max(screen.Top, location.Y - Height - calendar.Height - 8));
            if (calendar.ShowDialog(FindForm()) == DialogResult.OK) Value = calendar.SelectedDate;
        };
    }
    public DateTime Value
    {
        get => DateTime.TryParseExact(input.Text, "dd.MM.yyyy", System.Globalization.CultureInfo.InvariantCulture,
            System.Globalization.DateTimeStyles.None, out var value) ? value : throw new ArgumentException("Введите дату в формате ДД.ММ.ГГГГ.");
        set => input.Text = value.ToString("dd.MM.yyyy");
    }
    private sealed class CalendarWindow : Form
    {
        private DateTime month;
        private readonly TableLayoutPanel days = new() { Dock = DockStyle.Fill, ColumnCount = 7, RowCount = 7, Padding = new Padding(8) };
        private readonly Label caption = new() { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, ForeColor = DarkTheme.Text };
        public DateTime SelectedDate { get; private set; }
        public CalendarWindow(DateTime selected)
        {
            Text = "Выбор даты";
            SelectedDate = selected; month = new DateTime(selected.Year, selected.Month, 1);
            BackColor = DarkTheme.Surface; Font = new Font("Segoe UI", 10); FormBorderStyle = FormBorderStyle.None;
            ClientSize = new Size(322, 310); ShowInTaskbar = false;
            for (var index = 0; index < 7; index++) { days.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100 / 7f)); days.RowStyles.Add(new RowStyle(SizeType.Percent, 100 / 7f)); }
            var header = new Panel { Dock = DockStyle.Top, Height = 42 };
            var previous = new RoundedButton { Text = "‹", Dock = DockStyle.Left, Width = 42, MinimumSize = new Size(42, 38) };
            var next = new RoundedButton { Text = "›", Dock = DockStyle.Right, Width = 42, MinimumSize = new Size(42, 38) };
            header.Controls.Add(caption); header.Controls.Add(previous); header.Controls.Add(next);
            previous.Click += (_, _) => { if (month.Year > 1 || month.Month > 1) { month = month.AddMonths(-1); Render(); } };
            next.Click += (_, _) => { if (month.Year < 9999 || month.Month < 12) { month = month.AddMonths(1); Render(); } };
            Controls.Add(days); Controls.Add(header);
            Deactivate += (_, _) => Close(); Resize += (_, _) => DarkTheme.Clip(this, 12);
            Render();
        }
        private void Render()
        {
            foreach (Control control in days.Controls.Cast<Control>().ToArray()) control.Dispose();
            days.Controls.Clear(); caption.Text = month.ToString("MMMM yyyy", System.Globalization.CultureInfo.GetCultureInfo("ru-RU"));
            var labels = new[] { "Пн", "Вт", "Ср", "Чт", "Пт", "Сб", "Вс" };
            for (var index = 0; index < 7; index++) days.Controls.Add(new Label { Text = labels[index], Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, ForeColor = DarkTheme.Muted }, index, 0);
            var offset = ((int)month.DayOfWeek + 6) % 7;
            for (var day = 1; day <= DateTime.DaysInMonth(month.Year, month.Month); day++)
            {
                var date = new DateTime(month.Year, month.Month, day);
                var button = new RoundedButton { Text = day.ToString(), Dock = DockStyle.Fill, Margin = new Padding(2), MinimumSize = Size.Empty,
                    BackColor = date == SelectedDate ? DarkTheme.Accent : DarkTheme.Elevated, ForeColor = date == SelectedDate ? DarkTheme.Background : DarkTheme.Text };
                button.Click += (_, _) => { SelectedDate = date; DialogResult = DialogResult.OK; };
                var slot = offset + day - 1; days.Controls.Add(button, slot % 7, slot / 7 + 1);
            }
        }
    }
}
