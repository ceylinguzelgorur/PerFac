using System.Drawing.Drawing2D;
using System.Drawing.Text;
using PerFac.Models;

namespace PerFac.Forms;

/// <summary>Fotoğraf yerine kullanılan, kişinin baş harflerini taşıyan renkli yuvarlak resimler.</summary>
public static class Avatars
{
    /// <summary>Aynı kişi her ekranda aynı renkte görünür; renk Id'den gelir.</summary>
    /// <param name="size">Resmin kenarı (piksel); ekran ölçeğine göre büyütülmüş değer verilir.</param>
    public static Bitmap Create(User user, int size) =>
        Create(GetInitials(user), AppTheme.GetCategoryColor(user.Id), size);

    private static string GetInitials(User user) =>
        $"{char.ToUpper(user.FirstName[0])}{char.ToUpper(user.LastName[0])}";

    private static Bitmap Create(string initials, Color color, int size)
    {
        var bitmap = new Bitmap(size, size);
        using Graphics graphics = Graphics.FromImage(bitmap);
        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

        using var fill = new SolidBrush(color);
        graphics.FillEllipse(fill, 0, 0, size - 1, size - 1);

        using var font = new Font("Segoe UI Semibold", size * 0.36F, GraphicsUnit.Pixel);
        using var text = new SolidBrush(AppTheme.GetTextColorOn(color));
        using var format = new StringFormat
        {
            Alignment = StringAlignment.Center,
            LineAlignment = StringAlignment.Center,
            FormatFlags = StringFormatFlags.NoWrap
        };
        graphics.DrawString(initials, font, text, new RectangleF(0, size * 0.02F, size, size), format);
        return bitmap;
    }
}
