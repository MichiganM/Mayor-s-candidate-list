using System.Reflection;

namespace MayorElection.WinForms.Ui;

internal static class AppImages
{
    public static Image Voting { get; } = Load("voting.png");
    public static Image Person { get; } = PersonIcon();
    private static Bitmap Load(string name)
    {
        using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream($"MayorElection.WinForms.Assets.{name}")
            ?? throw new InvalidOperationException($"Missing application image: {name}");
        using var original = Image.FromStream(stream);
        return new Bitmap(original);
    }
    private static Image PersonIcon()
    {
        using var original = Load("person.png");
        var icon = new Bitmap(original.Width, original.Height);
        for (var y = 0; y < original.Height; y++)
            for (var x = 0; x < original.Width; x++)
            {
                var pixel = original.GetPixel(x, y);
                var alpha = (255 - (pixel.R + pixel.G + pixel.B) / 3) * pixel.A / 255;
                icon.SetPixel(x, y, Color.FromArgb(alpha, DarkTheme.Accent));
            }
        return icon;
    }
}

internal sealed class VotingIllustration : Control
{
    public VotingIllustration() { DoubleBuffered = true; BackColor = DarkTheme.Surface; }
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var image = AppImages.Voting;
        var scale = Math.Min(Width / (float)image.Width, Height / (float)image.Height);
        var size = new Size((int)(image.Width * scale), (int)(image.Height * scale));
        var bounds = new Rectangle((Width - size.Width) / 2, (Height - size.Height) / 2, size.Width, size.Height);
        if (bounds.Width < 2 || bounds.Height < 2) return;
        using var clip = DarkTheme.Outline(bounds, 12);
        var state = e.Graphics.Save();
        e.Graphics.SetClip(clip);
        e.Graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
        e.Graphics.DrawImage(image, bounds);
        e.Graphics.Restore(state);
    }
}
