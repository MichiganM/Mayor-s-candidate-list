using Microsoft.Extensions.Logging.Abstractions;

namespace MayorElection.WinForms.Ui;

internal sealed class JsonFileDialog : ServiceForm
{
    private readonly RoundedInput folder = Ui.Input();
    private readonly RoundedInput fileName = Ui.Input();
    private readonly ListBox entries = new() { Dock = DockStyle.Fill, BorderStyle = BorderStyle.None, BackColor = DarkTheme.Surface,
        ForeColor = DarkTheme.Text, DrawMode = DrawMode.OwnerDrawFixed, ItemHeight = 38 };
    private readonly bool save;
    private string currentDirectory;
    public string FileName { get; private set; } = "";

    public JsonFileDialog(bool save) : base(NullLogger.Instance)
    {
        this.save = save;
        Text = save ? "Сохранить список кандидатов" : "Загрузить список кандидатов";
        ClientSize = new Size(820, 650); MinimumSize = new Size(700, 560);
        currentDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        if (!Directory.Exists(currentDirectory)) currentDirectory = Environment.CurrentDirectory;
        folder.MaxLength = 32767; fileName.MaxLength = 255; fileName.Text = save ? "Кандидаты.json" : "";
        var navigate = Ui.Button("Открыть папку"); var up = Ui.Button("↑ Выше");
        var location = new TableLayoutPanel { Dock = DockStyle.Top, Height = 62, ColumnCount = 3 };
        location.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100)); location.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize)); location.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        location.Controls.Add(folder, 0, 0); location.Controls.Add(navigate, 1, 0); location.Controls.Add(up, 2, 0);
        var list = new RoundedPanel { Dock = DockStyle.Fill, Padding = new Padding(12) }; list.Controls.Add(entries);
        var fields = Ui.Fields(); fields.Dock = DockStyle.Bottom; fields.Height = 64;
        Ui.Field(fields, "Имя файла (.json)", fileName);
        var accept = Ui.Button(save ? "Сохранить" : "Загрузить"); var cancel = Ui.Button("Отмена"); cancel.DialogResult = DialogResult.Cancel;
        entries.DrawItem += (_, e) =>
        {
            if (e.Index < 0) return;
            using var brush = new SolidBrush((e.State & DrawItemState.Selected) != 0 ? DarkTheme.Elevated : DarkTheme.Surface);
            e.Graphics.FillRectangle(brush, e.Bounds);
            TextRenderer.DrawText(e.Graphics, entries.Items[e.Index].ToString(), Font, Rectangle.Inflate(e.Bounds, -10, 0), DarkTheme.Text,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        };
        entries.SelectedIndexChanged += (_, _) => { if (entries.SelectedItem is FileEntry { Directory: false } entry) fileName.Text = Path.GetFileName(entry.Path); };
        entries.DoubleClick += async (_, _) => await RunAsync(() =>
        {
            if (entries.SelectedItem is FileEntry entry)
            {
                if (entry.Directory) Navigate(entry.Path); else Choose();
            }
            return Task.CompletedTask;
        });
        navigate.Click += async (_, _) => await RunAsync(() => { Navigate(folder.Text); return Task.CompletedTask; });
        up.Click += async (_, _) => await RunAsync(() => { Navigate(Directory.GetParent(currentDirectory)?.FullName ?? currentDirectory); return Task.CompletedTask; });
        accept.Click += async (_, _) => await RunAsync(() => { Choose(); return Task.CompletedTask; });
        Body.Controls.Add(list); Body.Controls.Add(fields); Body.Controls.Add(Ui.Actions(accept, cancel)); Body.Controls.Add(location);
        CancelButton = cancel; AcceptButton = accept;
        Navigate(currentDirectory);
    }
    private void Navigate(string directory)
    {
        var resolved = Path.GetFullPath(directory);
        var directories = Directory.GetDirectories(resolved).OrderBy(x => x).Select(x => new FileEntry(x, true));
        var files = Directory.GetFiles(resolved, "*.json").OrderBy(x => x).Select(x => new FileEntry(x, false));
        var items = directories.Concat(files).ToArray();
        currentDirectory = resolved; folder.Text = resolved;
        entries.Items.Clear(); entries.Items.AddRange(items);
    }
    private void Choose()
    {
        var name = fileName.Text.Trim();
        if (string.IsNullOrEmpty(name) || Path.GetFileName(name) != name || name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
            throw new ArgumentException("Укажите имя JSON-файла без пути. Папку выбирайте в верхнем поле.");
        if (string.IsNullOrEmpty(Path.GetExtension(name))) name += ".json";
        if (!Path.GetExtension(name).Equals(".json", StringComparison.OrdinalIgnoreCase)) throw new ArgumentException("Выберите файл с расширением .json.");
        var path = Path.Combine(currentDirectory, name);
        if (!save && !File.Exists(path)) throw new FileNotFoundException("Файл не найден.");
        if (save && File.Exists(path) && DarkDialog.Show(this, "Заменить существующий файл?", "Сохранение", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
        FileName = path; DialogResult = DialogResult.OK;
    }
    private sealed record FileEntry(string Path, bool Directory)
    {
        public override string ToString() => (Directory ? "▸  " : "    ") + System.IO.Path.GetFileName(Path);
    }
}
