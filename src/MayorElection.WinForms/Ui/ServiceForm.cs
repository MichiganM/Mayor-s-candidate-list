using FluentValidation;
using Microsoft.Extensions.Logging;
using System.Runtime.InteropServices;

namespace MayorElection.WinForms.Ui;

public abstract class ServiceForm : Form
{
    private readonly ILogger logger;
    private readonly ErrorProvider errors;
    private readonly Dictionary<string, Control> fields = new();
    private bool busy;
    protected Panel Body { get; }

    protected ServiceForm(ILogger logger)
    {
        this.logger = logger;
        Font = new Font("Segoe UI", 10F);
        BackColor = DarkTheme.Background;
        ForeColor = DarkTheme.Text;
        StartPosition = FormStartPosition.CenterScreen;
        AutoScaleMode = AutoScaleMode.Dpi;
        FormBorderStyle = FormBorderStyle.None;
        Padding = new Padding(1);
        DoubleBuffered = true;
        Body = new Panel { Dock = DockStyle.Fill, Padding = new Padding(24), BackColor = DarkTheme.Background };
        var titlebar = new Panel { Dock = DockStyle.Top, Height = 44, BackColor = DarkTheme.Surface };
        var title = new Label { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(44, 0, 0, 0), ForeColor = DarkTheme.Muted };
        var avatar = new PictureBox { Image = AppImages.Person, SizeMode = PictureBoxSizeMode.Zoom, Size = new Size(18, 24), Location = new Point(16, 10) };
        TextChanged += (_, _) => title.Text = Text;
        MouseEventHandler drag = (_, e) => { if (e.Button == MouseButtons.Left) { ReleaseCapture(); SendMessage(Handle, 0xA1, (IntPtr)2, IntPtr.Zero); } };
        title.MouseDown += drag; titlebar.MouseDown += drag;
        title.DoubleClick += (_, _) => { if (MaximizeBox) WindowState = WindowState == FormWindowState.Maximized ? FormWindowState.Normal : FormWindowState.Maximized; };
        var close = new RoundedButton { Text = "×", Dock = DockStyle.Right, MinimumSize = new Size(44, 36), Width = 44, TabStop = false };
        var minimize = new RoundedButton { Text = "—", Dock = DockStyle.Right, MinimumSize = new Size(44, 36), Width = 44, TabStop = false };
        close.Click += (_, _) => Close(); minimize.Click += (_, _) => WindowState = FormWindowState.Minimized;
        titlebar.Controls.Add(title); titlebar.Controls.Add(avatar); avatar.BringToFront(); titlebar.Controls.Add(minimize); titlebar.Controls.Add(close);
        Controls.Add(Body); Controls.Add(titlebar);
        Resize += (_, _) => { DarkTheme.Clip(this, WindowState == FormWindowState.Maximized ? 0 : 14); Invalidate(); };
        Shown += (_, _) =>
        {
            var area = Screen.FromControl(this).WorkingArea;
            if (Width > area.Width - 24 || Height > area.Height - 24)
                Size = new Size(Math.Min(Width, area.Width - 24), Math.Min(Height, area.Height - 24));
        };
        errors = new ErrorProvider { ContainerControl = this, BlinkStyle = ErrorBlinkStyle.NeverBlink };
    }

    protected void ValidationField(string name, Control control) => fields[name] = control;

    [DllImport("user32.dll")] private static extern bool ReleaseCapture();
    [DllImport("user32.dll")] private static extern IntPtr SendMessage(IntPtr handle, int message, IntPtr wParam, IntPtr lParam);

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        using var path = DarkTheme.Outline(new Rectangle(0, 0, Width - 1, Height - 1), 14);
        using var pen = new Pen(DarkTheme.Border);
        e.Graphics.DrawPath(pen, path);
    }

    protected override void WndProc(ref Message message)
    {
        base.WndProc(ref message);
        if (message.Msg != 0x84 || WindowState != FormWindowState.Normal || !MaximizeBox) return;
        var point = PointToClient(new Point(unchecked((short)(long)message.LParam), unchecked((short)((long)message.LParam >> 16))));
        const int edge = 7;
        var left = point.X < edge; var right = point.X >= Width - edge;
        var top = point.Y < edge; var bottom = point.Y >= Height - edge;
        var hit = (top, bottom, left, right) switch
        {
            (true, _, true, _) => 13, (true, _, _, true) => 14,
            (_, true, true, _) => 16, (_, true, _, true) => 17,
            (_, _, true, _) => 10, (_, _, _, true) => 11,
            (true, _, _, _) => 12, (_, true, _, _) => 15, _ => 0
        };
        if (hit != 0) message.Result = (IntPtr)hit;
    }

    protected async Task RunAsync(Func<Task> action)
    {
        if (busy) return;
        busy = true;
        errors.Clear();
        Enabled = false;
        UseWaitCursor = true;
        try { await action(); }
        catch (ValidationException exception)
        {
            foreach (var group in exception.Errors.GroupBy(x => x.PropertyName))
                if (fields.TryGetValue(group.Key, out var control))
                    errors.SetError(control, string.Join(Environment.NewLine, group.Select(x => x.ErrorMessage)));
            DarkDialog.Show(this, string.Join(Environment.NewLine, exception.Errors.Select(x => x.ErrorMessage).Distinct()),
                "Проверьте введённые данные", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception exception) when (exception is UnauthorizedAccessException or InvalidOperationException
            or ArgumentException or KeyNotFoundException or InvalidDataException or IOException)
        {
            DarkDialog.Show(this, exception.Message, "Операция не выполнена", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Unexpected UI operation failure");
            DarkDialog.Show(this, "Не удалось выполнить операцию. Подробности записаны в журнал.",
                "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            busy = false;
            if (!IsDisposed) { Enabled = true; UseWaitCursor = false; }
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) errors.Dispose();
        base.Dispose(disposing);
    }
}
