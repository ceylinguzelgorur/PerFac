using DevExpress.XtraEditors;

namespace PerFac.Forms;

/// <summary>Bütün pencerelerin ortak üst sınıfı.</summary>
public abstract class AppForm : XtraForm
{
    /// <summary>
    /// Boyutları Windows ekran ölçeğine (%125, %150) göre büyütür.
    /// Kontroller eklendikten sonra, yapıcı metodun sonunda çağrılır.
    /// </summary>
    protected void ScaleToScreen()
    {
        AutoScaleDimensions = new SizeF(96F, 96F); // Koddaki boyutlar %100 ölçeğe göre yazıldı.
        AutoScaleMode = AutoScaleMode.Dpi;
    }
}
