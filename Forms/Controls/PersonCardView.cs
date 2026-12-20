using DevExpress.Utils.Svg;
using PerFac.Models;
using PerFac.Services;

namespace PerFac.Forms.Controls;

/// <summary>
/// Kişi kartının tamamı: solda bilgiler, sağ üstte kalan yıllık izin, sağda izin geçmişi. Salt okunurdur.
/// "Profilim" ekranı da Admin'in açtığı kart penceresi de bunu kullanır.
/// </summary>
public class PersonCardView : Panel
{
    /// <summary>Kartın kesilmeden göründüğü en küçük yükseklik (%100 ekran ölçeğinde).</summary>
    public const int MinContentHeight = 540;

    private readonly PersonCard _person;

    public PersonCardView(EmployeeProfile profile, List<LeaveRequest> history)
    {
        Dock = DockStyle.Fill;
        _person = new PersonCard(profile) { Dock = DockStyle.Fill };
        var left = new Panel { Dock = DockStyle.Left, Width = 270, Padding = new Padding(0, 0, 12, 0) };
        left.Controls.Add(_person);

        // Dock sırası: son eklenen en üste yerleşir.
        var right = new Panel { Dock = DockStyle.Fill };
        right.Controls.Add(new LeaveHistoryCard(history) { Dock = DockStyle.Fill });
        right.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 12 });
        LeaveBalance nextYear = LeaveBalance.Calculate(profile.Employee, history, profile.Balance.Year + 1);
        right.Controls.Add(new LeaveUsageCard(profile.Balance, nextYear) { Dock = DockStyle.Top });

        Controls.Add(right);
        Controls.Add(left);
    }

    /// <summary>Adın altına küçük bir düğme ekler; Admin'in açtığı kartta düğme yoktur.</summary>
    public void AddAction(string toolTip, SvgImage icon, Action onClick) =>
        _person.AddAction(toolTip, icon, onClick);
}
