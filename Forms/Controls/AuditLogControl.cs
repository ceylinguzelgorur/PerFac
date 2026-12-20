using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid.Columns;
using PerFac.Models;
using PerFac.Services;

namespace PerFac.Forms.Controls;

/// <summary>Admin'in denetim kaydı ekranı. Yalnızca okur; kayıt ekleyen, değiştiren ya da silen düğme yoktur.</summary>
public class AuditLogControl : RecordListControl<AuditLog>
{
    private const int DefaultDayCount = 30;

    private readonly IAuditService _auditService;
    private readonly IUserService _userService;
    private readonly User _caller;
    private readonly Badge _summary;
    private readonly DateEdit _from = CreateDateFilter(DateTime.Today.AddDays(-DefaultDayCount));
    private readonly DateEdit _to = CreateDateFilter(DateTime.Today);
    private readonly LookUpEdit _userFilter = new() { Width = 170 };
    private readonly LookUpEdit _actionFilter = new() { Width = 160 };

    public AuditLogControl(IAuditService auditService, IUserService userService, User caller)
    {
        _auditService = auditService;
        _userService = userService;
        _caller = caller;

        AddColumn(nameof(AuditLog.OccurredAt), "Zaman", 126).OptionsColumn.FixedWidth = true; // Saat kesilmesin.
        AddWrappingColumn($"{nameof(AuditLog.User)}.{nameof(User.FullName)}", "Yapan", 120);
        GridColumn action = AddColumn(nameof(AuditLog.Action), "İşlem", 140);
        action.ColumnEdit = new RepositoryItemTextEdit();
        AddBadge(action,
            value => value is AuditAction type ? AppTheme.GetAuditColor(type) : null);
        AddWrappingColumn(nameof(AuditLog.Target), "Kime", 180);
        AddWrappingColumn(nameof(AuditLog.Description), "Açıklama", 240);

        AddToToolbar(_from);
        AddToToolbar(_to);
        AddToToolbar(_userFilter);
        AddToToolbar(_actionFilter);
        AddPdfButton("Denetim kaydı", "denetim-kaydi",
            () => $"{_from.DateTime:dd.MM.yyyy} - {_to.DateTime:dd.MM.yyyy} • {_summary!.Text}", landscape: true);
        _summary = AddTitle("Denetim kaydı");
    }

    protected override List<AuditLog> LoadRecords()
    {
        // Tür filtresinin numaraları FillFilters'ta bir kaydırıldığı için burada geri alınır.
        List<AuditLog> logs = _auditService.Search(_caller, _from.DateTime, _to.DateTime,
            GetSelectedId(_userFilter), (AuditAction?)(GetSelectedId(_actionFilter) - 1));
        _summary.Text = $"{logs.Count} kayıt";
        return logs;
    }

    protected override int GetId(AuditLog record) => record.Id;

    protected override string? GetDisplayText(object? value) => value switch
    {
        AuditAction action => Ui.GetAuditActionName(action),
        DateTime date => date.ToString("dd.MM.yyyy HH:mm"),
        _ => null
    };

    /// <summary>Satır, işlemin renginden hafif bir iz taşır; asıl anlamı rozetteki yazı verir.</summary>
    protected override Color? GetRowColor(AuditLog record) =>
        AppTheme.BlendWithCard(AppTheme.GetAuditColor(record.Action), 0.09);

    protected override void FillFilters()
    {
        var users = new List<FilterOption> { new(FilterOption.All, "Tüm kullanıcılar") };
        users.AddRange(_userService.GetAll(_caller).Select(u => new FilterOption(u.Id, u.FullName)));
        SetUpFilter(_userFilter, users);

        // 0 "Tümü" demektir; enum da 0'dan başladığı için türlerin numarası bir kaydırılır.
        var actions = new List<FilterOption> { new(FilterOption.All, "Tüm işlemler") };
        actions.AddRange(Enum.GetValues<AuditAction>()
            .Select(a => new FilterOption((int)a + 1, Ui.GetAuditActionName(a))));
        SetUpFilter(_actionFilter, actions);

        _from.EditValueChanged += (_, _) => ReloadRecords();
        _to.EditValueChanged += (_, _) => ReloadRecords();
    }

    private void SetUpFilter(LookUpEdit filter, List<FilterOption> options)
    {
        Ui.SetUpLookUp(filter, string.Empty, options, nameof(FilterOption.Id), nameof(FilterOption.Name));
        filter.EditValue = FilterOption.All;
        filter.EditValueChanged += (_, _) => ReloadRecords();
    }

    private static int? GetSelectedId(LookUpEdit filter) =>
        filter.EditValue is int id && id != FilterOption.All ? id : null;

    /// <summary>Tarih yalnızca takvimden seçilir; böylece yarım yazılmış tarihle sorgu çalışmaz.</summary>
    private static DateEdit CreateDateFilter(DateTime date)
    {
        var editor = new DateEdit { Width = 115, DateTime = date };
        editor.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
        editor.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.False;
        editor.Properties.AllowMouseWheel = false;
        editor.Properties.MaxValue = new DateTime(2100, 12, 31);
        return editor;
    }
}
