using System.Drawing.Text;

namespace Bookmark.WinForms.Util
{
    static class IconHelper
    {
        public static Bitmap FromGlyph(string glyph, Color color, int size = 16)
        {
            string fontName = FontFamily.Families.Any(f => f.Name == "Segoe Fluent Icons")
                ? "Segoe Fluent Icons"
                : "Segoe MDL2 Assets";

            var bmp = new Bitmap(size, size);
            using var g = Graphics.FromImage(bmp);
            using var font = new Font(fontName, size * 0.75f, GraphicsUnit.Pixel);
            using var brush = new SolidBrush(color);

            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
            var fmt = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            g.DrawString(glyph, font, brush, new RectangleF(0, 0, size, size), fmt);

            return bmp;
        }

        public static Image? GetOperaGxIcon(int size)
        {
            var candidatos = new[]
            {
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "Programs", "Opera GX", "opera.exe"),
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
                    "Opera GX", "opera.exe")
                };

            var exe = candidatos.FirstOrDefault(File.Exists);
            if (exe is null)
                return null;

            try
            {
                // .NET 8+: extrai o ícone já no tamanho pedido (nítido em 48px)
                using var icon = Icon.ExtractIcon(exe, 0, size);
                return icon?.ToBitmap();
            }
            catch
            {
                return null;
            }
        }
    }
}
