using DevExpress.XtraEditors;

namespace PerFac.Forms;

/// <summary>Bütün pencerelerin ortak üst sınıfı.</summary>
public abstract class AppForm : XtraForm
{
    /// <param name="backgroundImage">Işık lekeleri yerine gösterilecek resim; gömülü kaynağın adı.</param>
    protected AppForm(string? backgroundImage = null)
    {
        Backdrop = new Backdrop(backgroundImage);
    }

    /// <summary>Pencerenin arka planı; cam paneller kendi arkalarını buradan çizer.</summary>
    internal Backdrop Backdrop { get; }

    /// <summary>
    /// Boyutları Windows ekran ölçeğine (%125, %150) göre büyütür.
    /// Kontroller eklendikten sonra, yapıcı metodun sonunda çağrılır.
    /// </summary>
    protected void ScaleToScreen()
    {
        AutoScaleDimensions = new SizeF(96F, 96F); // Koddaki boyutlar %100 ölçeğe göre yazıldı.
        AutoScaleMode = AutoScaleMode.Dpi;
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing)
            Backdrop.Dispose();
    }
}
