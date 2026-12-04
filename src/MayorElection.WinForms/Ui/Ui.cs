using System.ComponentModel.DataAnnotations;
using System.Reflection;
using MayorElection.Domain.Enums;

namespace MayorElection.WinForms.Ui;

internal static class Ui
{
    public static readonly Color Accent = DarkTheme.Accent;
    public static Button Button(string text) => new RoundedButton
    {
        Text = text, AutoSize = true, MinimumSize = new Size(110, 36),
        BackColor = DarkTheme.Elevated, ForeColor = DarkTheme.Text,
        Margin = new Padding(4), Padding = new Padding(12, 6, 12, 6)
    };
    public static RoundedInput Input(bool password = false) => new()
    {
        UseSystemPasswordChar = password, MaxLength = password ? 128 : 100
    };
    public static RoundedComboBox Combo() => new();
    public static TableLayoutPanel Fields() => new()
    {
        Dock = DockStyle.Fill, AutoSize = true, ColumnCount = 2, Padding = new Padding(8), BackColor = Color.Transparent,
        ColumnStyles = { new ColumnStyle(SizeType.Absolute, 165), new ColumnStyle(SizeType.Percent, 100) }
    };
    public static void Field(TableLayoutPanel table, string caption, Control control)
    {
        var row = table.RowCount++;
        table.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        table.Controls.Add(new Label { Text = caption, AutoSize = true, Anchor = AnchorStyles.Top | AnchorStyles.Left,
            Margin = new Padding(4, 10, 4, 10) }, 0, row);
        control.Margin = new Padding(4, 7, 20, 7);
        table.Controls.Add(control, 1, row);
    }
    public static FlowLayoutPanel Actions(params Control[] controls)
    {
        var panel = new FlowLayoutPanel { Dock = DockStyle.Bottom, AutoSize = true, Padding = new Padding(8), WrapContents = true };
        panel.Controls.AddRange(controls);
        return panel;
    }
    public static Control AuthLayout(Control content, string heading, string description)
    {
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 43));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 57));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        var artwork = new RoundedPanel { Dock = DockStyle.Fill, Margin = new Padding(0, 0, 20, 0), Padding = new Padding(24) };
        artwork.Controls.Add(new VotingIllustration { Dock = DockStyle.Fill });
        artwork.Controls.Add(new Label { Text = "ВЫБОРЫ МЭРА", Dock = DockStyle.Top, Height = 60, Font = new Font("Segoe UI", 17, FontStyle.Bold), ForeColor = DarkTheme.Text });
        artwork.Controls.Add(new Label { Text = "Кандидаты. Порядок. Прозрачность.", Dock = DockStyle.Bottom, Height = 56, ForeColor = DarkTheme.Muted, TextAlign = ContentAlignment.BottomLeft });
        var card = new RoundedPanel { Dock = DockStyle.Fill, Margin = Padding.Empty, Padding = new Padding(22) };
        card.Controls.Add(content);
        card.Controls.Add(new Label { Text = description, Dock = DockStyle.Top, Height = 52, ForeColor = DarkTheme.Muted });
        card.Controls.Add(new Label { Text = heading, Dock = DockStyle.Top, Height = 56, Font = new Font("Segoe UI", 23, FontStyle.Bold), ForeColor = DarkTheme.Text });
        layout.Controls.Add(artwork, 0, 0); layout.Controls.Add(card, 1, 0);
        return layout;
    }
    public static string Status(CandidateStatus status) => typeof(CandidateStatus).GetMember(status.ToString())
        .FirstOrDefault()?.GetCustomAttribute<DisplayAttribute>()?.Name ?? status.ToString();
    public static string Template(CandidateTemplate template) => template == CandidateTemplate.SelfNominee
        ? "Самовыдвиженец" : "Партийный кандидат";
    public static void Statuses(RoundedComboBox combo, bool all = false)
    {
        if (all) combo.Items.Add(new Choice<CandidateStatus>(null, "Все статусы"));
        foreach (var value in Enum.GetValues<CandidateStatus>()) combo.Items.Add(new Choice<CandidateStatus>(value, Status(value)));
        combo.SelectedIndex = 0;
    }
    public static void Templates(RoundedComboBox combo, bool all = false)
    {
        if (all) combo.Items.Add(new Choice<CandidateTemplate>(null, "Все шаблоны"));
        foreach (var value in Enum.GetValues<CandidateTemplate>()) combo.Items.Add(new Choice<CandidateTemplate>(value, Template(value)));
        combo.SelectedIndex = 0;
    }
    public static T? Selected<T>(RoundedComboBox combo) where T : struct => (combo.SelectedItem as Choice<T>)?.Value;
    public static void Select<T>(RoundedComboBox combo, T value) where T : struct
    {
        foreach (var item in combo.Items.OfType<Choice<T>>())
            if (EqualityComparer<T?>.Default.Equals(item.Value, value)) { combo.SelectedItem = item; return; }
    }
    private sealed record Choice<T>(T? Value, string Label) where T : struct
    {
        public override string ToString() => Label;
    }
}
