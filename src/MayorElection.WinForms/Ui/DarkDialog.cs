using Microsoft.Extensions.Logging.Abstractions;

namespace MayorElection.WinForms.Ui;

internal static class DarkDialog
{
    public static DialogResult Show(IWin32Window? owner, string message, string title = "Выборы мэра",
        MessageBoxButtons buttons = MessageBoxButtons.OK, MessageBoxIcon icon = MessageBoxIcon.Information)
    {
        using var form = new MessageWindow(message, title, buttons);
        return owner is null ? form.ShowDialog() : form.ShowDialog(owner);
    }
    public static DialogResult Show(string message, string title, MessageBoxButtons buttons, MessageBoxIcon icon) =>
        Show(null, message, title, buttons, icon);

    private sealed class MessageWindow : ServiceForm
    {
        public MessageWindow(string message, string title, MessageBoxButtons buttons) : base(NullLogger.Instance)
        {
            Text = title; MaximizeBox = false; ShowInTaskbar = false;
            var measured = TextRenderer.MeasureText(message, Font, new Size(520, 800), TextFormatFlags.WordBreak);
            ClientSize = new Size(600, Math.Clamp(measured.Height + 180, 240, 650));
            var content = new Panel { Dock = DockStyle.Fill, AutoScroll = true };
            content.Controls.Add(new Label { Text = message, AutoSize = true, MaximumSize = new Size(520, 0), ForeColor = DarkTheme.Text });
            var positive = Ui.Button(buttons == MessageBoxButtons.YesNo ? "Да" : "ОК");
            positive.DialogResult = buttons == MessageBoxButtons.YesNo ? DialogResult.Yes : DialogResult.OK;
            positive.BackColor = DarkTheme.Accent; positive.ForeColor = DarkTheme.Background;
            var cancel = Ui.Button(buttons == MessageBoxButtons.YesNo ? "Нет" : "Отмена");
            cancel.DialogResult = buttons == MessageBoxButtons.YesNo ? DialogResult.No : DialogResult.Cancel;
            Body.Controls.Add(content);
            Body.Controls.Add(buttons == MessageBoxButtons.OK ? Ui.Actions(positive) : Ui.Actions(positive, cancel));
            AcceptButton = positive;
            if (buttons != MessageBoxButtons.OK) CancelButton = cancel;
        }
    }
}
