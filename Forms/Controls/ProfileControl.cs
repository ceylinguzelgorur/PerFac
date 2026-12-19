using DevExpress.XtraEditors;
using PerFac.Models;
using PerFac.Services;

namespace PerFac.Forms.Controls;

/// <summary>"Profilim" ekranı: personelin kendi kişi kartı, izin kullanımı ve son talepleri. Salt okunurdur.</summary>
public class ProfileControl : XtraUserControl
{
    private readonly IProfileService _profileService;
    private readonly User _caller;
    private readonly Action<AppScreen> _openScreen;

    /// <param name="openScreen">Karttaki düğmelere basılınca ilgili ekranı açar.</param>
    public ProfileControl(IProfileService profileService, User caller, Action<AppScreen> openScreen)
    {
        _profileService = profileService;
        _caller = caller;
        _openScreen = openScreen;
        AutoScroll = true;
        Padding = new Padding(16);
    }

    protected override void OnLoad(EventArgs e)
    {
        Ui.TryRun(this, () => ShowProfile(_profileService.GetOwn(_caller)));

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        base.OnLoad(e);
    }

    private void ShowProfile(EmployeeProfile profile)
    {
        var personCard = new PersonCard(profile) { Dock = DockStyle.Fill };
        personCard.AddAction("İzinlerim", AppIcons.Calendar, () => _openScreen(AppScreen.MyLeaves));
        personCard.AddAction("Evraklarım", AppIcons.Documents, () => _openScreen(AppScreen.MyDocuments));
        var left = new Panel { Dock = DockStyle.Left, Width = 270, Padding = new Padding(0, 0, 12, 0) };
        left.Controls.Add(personCard);

        // Dock sırası: son eklenen en üste yerleşir.
        var recentLeaves = new RecentLeavesCard(profile.RecentRequests) { Dock = DockStyle.Top };
        var usage = new LeaveUsageCard(profile.Balance) { Dock = DockStyle.Top };
        var gap = new Panel { Dock = DockStyle.Top, Height = 12 };
        var right = new Panel { Dock = DockStyle.Fill };
        right.Controls.Add(recentLeaves);
        right.Controls.Add(gap);
        right.Controls.Add(usage);

        Controls.Add(right);
        Controls.Add(left);

        // Küçük pencerede kartlar kesilmek yerine ekran kaydırılır.
        int contentHeight = Math.Max(500, recentLeaves.Height + gap.Height + usage.Height);
        AutoScrollMinSize = new Size(0, LogicalToDeviceUnits(contentHeight + Padding.Vertical));
    }
}
