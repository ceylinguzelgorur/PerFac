using DevExpress.Images;
using DevExpress.Utils.Svg;

namespace PerFac.Forms;

/// <summary>Programda kullanılan DevExpress simgeleri. Hepsi DevExpress.Images paketinden gelir.</summary>
public static class AppIcons
{
    public static SvgImage Add => Get("icon builder/actions_addcircled");
    public static SvgImage Edit => Get("icon builder/actions_edit");
    public static SvgImage Deactivate => Get("icon builder/actions_removecircled");
    public static SvgImage Activate => Get("icon builder/actions_checkcircled");
    public static SvgImage Save => Get("save/save");
    public static SvgImage Cancel => Get("icon builder/actions_deletecircled");
    public static SvgImage Send => Get("icon builder/actions_send");
    public static SvgImage Key => Get("icon builder/security_key");
    public static SvgImage Login => Get("icon builder/security_unlock");
    public static SvgImage Logout => Get("xaf/action_exit");

    public static SvgImage Open => Get("icon builder/actions_folderopen");
    public static SvgImage Upload => Get("icon builder/actions_attach");
    public static SvgImage Download => Get("export/exportfile");
    public static SvgImage Ai => Get("xaf/action_ai");
    public static SvgImage Delete => Get("icon builder/actions_trash");

    public static SvgImage Home => Get("icon builder/actions_home");
    public static SvgImage Employees => Get("outlook inspired/employees");
    public static SvgImage Departments => Get("business objects/bo_department");
    public static SvgImage Approvals => Get("business objects/bo_validation");
    public static SvgImage Documents => Get("business objects/bo_folder");
    public static SvgImage Reports => Get("chart/chart");
    public static SvgImage AuditLog => Get("business objects/bo_audit_changehistory");
    public static SvgImage Excel => Get("export/exporttoxlsx");
    public static SvgImage Profile => Get("business objects/bo_mydetails");
    public static SvgImage Calendar => Get("scheduling/calendar");
    public static SvgImage Pending => Get("business objects/bo_scheduler");

    // Paketteki adlarda boşluk yerine %20 yazılıdır.
    private static SvgImage Get(string name) =>
        ImageResourceCache.Default.GetSvgImage($"svgimages/{name.Replace(" ", "%20")}.svg");
}
