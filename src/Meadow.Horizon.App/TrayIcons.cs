using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;

namespace Meadow.Horizon.App;

internal enum TrayState
{
    Starting,
    Ok,
    Error,
}

/// <summary>Das Programmsymbol mit farbigem Punkt. Je Zustand einmal gezeichnet und dann behalten.</summary>
internal static partial class TrayIcons
{
    public static Icon App { get; } = Load(SystemInformation.IconSize);

    private static readonly Dictionary<TrayState, Icon> Cache = [];

    public static Icon For(TrayState state)
    {
        if (!Cache.TryGetValue(state, out var icon))
        {
            Cache[state] = icon = Draw(ColorFor(state));
        }

        return icon;
    }

    public static Color ColorFor(TrayState state) => state switch
    {
        TrayState.Ok => Color.FromArgb(34, 150, 70),
        TrayState.Error => Color.FromArgb(200, 40, 40),
        _ => Color.FromArgb(130, 130, 130),
    };

    private static Icon Draw(Color color)
    {
        var size = SystemInformation.SmallIconSize;
        using var source = Load(size);
        using var bitmap = new Bitmap(size.Width, size.Height);
        using (var graphics = Graphics.FromImage(bitmap))
        {
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.DrawIcon(source, new Rectangle(Point.Empty, size));
            var dot = size.Width * 0.5f;
            var area = new RectangleF(size.Width - dot - 0.5f, size.Height - dot - 0.5f, dot, dot);
            using var fill = new SolidBrush(color);
            using var border = new Pen(Color.White, Math.Max(1f, size.Width / 16f));
            graphics.FillEllipse(fill, area);
            graphics.DrawEllipse(border, area);
        }

        var handle = bitmap.GetHicon();
        try
        {
            // Clone gehoert sein Handle selbst, das von GetHicon muss man freigeben.
            using var borrowed = Icon.FromHandle(handle);
            return (Icon)borrowed.Clone();
        }
        finally
        {
            DestroyIcon(handle);
        }
    }

    private static Icon Load(Size size)
    {
        using var stream = typeof(TrayIcons).Assembly.GetManifestResourceStream("app.ico")!;
        return new Icon(stream, size);
    }

    [LibraryImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool DestroyIcon(nint handle);
}
