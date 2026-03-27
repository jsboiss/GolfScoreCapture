using System.Drawing.Imaging;

namespace GolfTracker;

public static class ScreenCapture
{
    public static string CaptureToBase64()
    {
        var bounds = Screen.PrimaryScreen!.Bounds;
        using var bitmap = new Bitmap(bounds.Width, bounds.Height, PixelFormat.Format32bppArgb);
        using var graphics = Graphics.FromImage(bitmap);
        graphics.CopyFromScreen(bounds.Location, Point.Empty, bounds.Size);

        using var ms = new MemoryStream();
        bitmap.Save(ms, ImageFormat.Png);

        return Convert.ToBase64String(ms.ToArray());
    }
}
