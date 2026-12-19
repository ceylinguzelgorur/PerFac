using DevExpress.XtraEditors;
using PerFac.Models;
using PerFac.Services;

namespace PerFac.Forms.Controls;

/// <summary>"Profilim" ekranı: personelin kendi kişi kartı. Salt okunurdur.</summary>
public class ProfileControl : XtraUserControl
{
    private readonly IProfileService _profileService;
    private readonly ILeaveService _leaveService;
    private readonly User _caller;
    private readonly Action<AppScreen> _openScreen;

    /// <param name="openScreen">Karttaki düğmelere basılınca ilgili ekranı açar.</param>
    public ProfileControl(IProfileService profileService, ILeaveService leaveService, User caller,
        Action<AppScreen> openScreen)
    {
        _profileService = profileService;
        _leaveService = leaveService;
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
        var card = new PersonCardView(profile, _leaveService.GetOwnRequests(_caller));
        card.AddAction("İzinlerim", AppIcons.Calendar, () => _openScreen(AppScreen.MyLeaves));
        card.AddAction("Evraklarım", AppIcons.Documents, () => _openScreen(AppScreen.MyDocuments));
        Controls.Add(card);

        // Küçük pencerede kart kesilmek yerine ekran kaydırılır.
        AutoScrollMinSize = new Size(0, LogicalToDeviceUnits(PersonCardView.MinContentHeight + Padding.Vertical));
    }
}
