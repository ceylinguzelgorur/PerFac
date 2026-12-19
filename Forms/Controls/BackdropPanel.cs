namespace PerFac.Forms.Controls;

/// <summary>
/// Pencerenin ışık lekeli arka planını gösteren düz taşıyıcı. İçindeki etiket ve kutular saydam durabilir.
/// </summary>
public class BackdropPanel : Panel
{
    public BackdropPanel()
    {
        SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint
                 | ControlStyles.UserPaint | ControlStyles.ResizeRedraw
                 | ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent; // İçine konan panel ve etiketler de saydam başlasın.
        ForeColor = AppTheme.Text;
    }

    protected override void OnPaintBackground(PaintEventArgs e) => Backdrop.Paint(this, e.Graphics, e.ClipRectangle);
}
