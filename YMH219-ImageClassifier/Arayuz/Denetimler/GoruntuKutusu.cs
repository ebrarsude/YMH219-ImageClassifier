using System.Drawing.Drawing2D;

namespace YMH219_ImageClassifier.Arayuz.Denetimler;

/// <summary>
/// Görüntüyü oranını koruyarak ve yumuşak büyütmeyle gösteren PictureBox. Görüntü yokken kutunun ortasına
/// ne yapılacağını anlatan bir yazı çizer.
/// </summary>
public class GoruntuKutusu : PictureBox
{
    private const string BosMetin = "Görüntü yok\n\nDosya > Görüntü Aç (Ctrl+O) ile bir görüntü seçin\nya da görüntüyü pencereye sürükleyip bırakın.";

    public GoruntuKutusu()
    {
        SizeMode = PictureBoxSizeMode.Zoom;
        BackColor = SystemColors.Window;
        BorderStyle = BorderStyle.Fixed3D;
        SetStyle(ControlStyles.ResizeRedraw, true);
    }

    protected override void OnPaint(PaintEventArgs pe)
    {
        if (Image == null)
        {
            base.OnPaint(pe);
            TextRenderer.DrawText(pe.Graphics, BosMetin, Font, ClientRectangle, SystemColors.GrayText,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak);
            return;
        }

        // Küçük görüntüler (ör. 100×100 piksel) büyütülürken kenarları kırık görünmesin.
        pe.Graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
        pe.Graphics.PixelOffsetMode = PixelOffsetMode.Half;
        base.OnPaint(pe);
    }
}
