using System.Runtime.InteropServices;

namespace YMH219_ImageClassifier.Ortak;

/// <summary>Eğitimin yapıldığı ortamın kısa açıklaması (README'de istenen CPU/GPU bilgisi).</summary>
public static class CalismaOrtami
{
    /// <summary>Ör. "Microsoft Windows 10.0.26100 · X64 · 8 çekirdekli CPU (GPU kullanılmadı) · .NET 10.0.0".</summary>
    public static string Aciklama()
    {
        return RuntimeInformation.OSDescription.Trim() + " · " + RuntimeInformation.ProcessArchitecture + " · " +
               Environment.ProcessorCount + " çekirdekli CPU (GPU kullanılmadı) · " + RuntimeInformation.FrameworkDescription;
    }
}
