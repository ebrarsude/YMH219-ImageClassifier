using YMH219_ImageClassifier.Modeller;
using YMH219_ImageClassifier.Ortak;

namespace YMH219_ImageClassifier.Arayuz.Denetimler;

/// <summary>
/// Bütün sınıfların olasılıklarını, Windows liste görünümüne benzeyen bir tabloda yatay çubuklarla gösterir.
/// Renkler sistem renklerinden alınır; en olası sınıfın çubuğu seçim rengiyle çizilir.
/// </summary>
public class OlasilikListesi : Control
{
    private IReadOnlyList<SinifOlasiligi> _olasiliklar = Array.Empty<SinifOlasiligi>();

    public OlasilikListesi()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        BackColor = SystemColors.Window;
    }

    /// <summary>Gösterilen sınıf sayısı.</summary>
    public int SatirSayisi => _olasiliklar.Count;

    /// <param name="olasiliklar">Büyükten küçüğe sıralı olasılıklar.</param>
    public void Goster(IReadOnlyList<SinifOlasiligi> olasiliklar)
    {
        _olasiliklar = olasiliklar.ToList();
        Invalidate();
    }

    public void Temizle()
    {
        _olasiliklar = Array.Empty<SinifOlasiligi>();
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        Graphics g = e.Graphics;
        int baslikYuksekligi = Font.Height + 8;
        int satirYuksekligi = Font.Height + 10;
        int adGenisligi = Math.Max(120, ClientSize.Width * 2 / 5);
        int yuzdeGenisligi = TextRenderer.MeasureText("%100,0", Font).Width + 8;

        // Başlık satırı
        Rectangle baslik = new(0, 0, ClientSize.Width, baslikYuksekligi);
        using (SolidBrush zemin = new(SystemColors.Control))
            g.FillRectangle(zemin, baslik);
        TextRenderer.DrawText(g, "Sınıf", Font, new Rectangle(6, 0, adGenisligi - 6, baslikYuksekligi), SystemColors.ControlText,
            TextFormatFlags.VerticalCenter | TextFormatFlags.Left);
        TextRenderer.DrawText(g, "Olasılık", Font, new Rectangle(adGenisligi + 6, 0, ClientSize.Width - adGenisligi - 6, baslikYuksekligi),
            SystemColors.ControlText, TextFormatFlags.VerticalCenter | TextFormatFlags.Left);
        using (Pen cizgi = new(SystemColors.ControlDark))
        {
            g.DrawLine(cizgi, 0, baslikYuksekligi - 1, ClientSize.Width, baslikYuksekligi - 1);
            g.DrawLine(cizgi, adGenisligi, 0, adGenisligi, baslikYuksekligi - 1);
        }

        if (_olasiliklar.Count == 0)
        {
            Rectangle bos = new(0, baslikYuksekligi, ClientSize.Width, ClientSize.Height - baslikYuksekligi);
            TextRenderer.DrawText(g, "Tahmin yapılmadı.", Font, bos, SystemColors.GrayText,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        for (int i = 0; i < _olasiliklar.Count; i++)
        {
            SinifOlasiligi o = _olasiliklar[i];
            int y = baslikYuksekligi + i * satirYuksekligi;
            using Font yazi = new(Font, i == 0 ? FontStyle.Bold : FontStyle.Regular);

            TextRenderer.DrawText(g, o.Sinif, yazi, new Rectangle(6, y, adGenisligi - 12, satirYuksekligi), SystemColors.WindowText,
                TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);

            int cubukX = adGenisligi + 6;
            int cubukGenisligi = Math.Max(10, ClientSize.Width - cubukX - yuzdeGenisligi);
            Rectangle cubuk = new(cubukX, y + 4, cubukGenisligi, satirYuksekligi - 8);
            using (SolidBrush zemin = new(SystemColors.Control))
                g.FillRectangle(zemin, cubuk);
            int dolu = (int)Math.Round(cubukGenisligi * Math.Max(0f, Math.Min(1f, o.Olasilik)));
            if (dolu > 0)
            {
                using SolidBrush dolgu = new(i == 0 ? SystemColors.Highlight : SystemColors.ControlDark);
                g.FillRectangle(dolgu, cubuk.X, cubuk.Y, dolu, cubuk.Height);
            }
            ControlPaint.DrawBorder(g, cubuk, SystemColors.ControlDark, ButtonBorderStyle.Solid);

            TextRenderer.DrawText(g, TurkceBicim.Yuzde(o.Olasilik), yazi, new Rectangle(ClientSize.Width - yuzdeGenisligi, y, yuzdeGenisligi - 4, satirYuksekligi),
                SystemColors.WindowText, TextFormatFlags.VerticalCenter | TextFormatFlags.Right);
        }

        ControlPaint.DrawBorder(g, ClientRectangle, SystemColors.ControlDark, ButtonBorderStyle.Solid);
    }
}
