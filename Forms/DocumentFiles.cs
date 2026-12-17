using System.ComponentModel;
using System.Diagnostics;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using PerFac.Exceptions;
using PerFac.Models;
using PerFac.Services;

namespace PerFac.Forms;

/// <summary>Evrak dosyasını seçme, açma ve indirme; birden çok ekran kullandığı için tek yerdedir.</summary>
public static class DocumentFiles
{
    private static readonly string TemporaryFolder = Path.Combine(Path.GetTempPath(), "PerFac");

    /// <summary>Elle yol yazılamayan, "..." düğmesiyle dosya seçilen kutu. Seçilen yol Text'te durur.</summary>
    public static ButtonEdit CreatePicker()
    {
        var picker = new ButtonEdit();
        picker.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
        picker.Properties.NullValuePrompt = $"PDF, JPG veya PNG; en fazla {DocumentFile.MaxSizeInMegabytes} MB";
        picker.ButtonClick += (_, _) => Browse(picker);
        return picker;
    }

    /// <summary>
    /// Evrakı Windows'taki varsayılan programla açar. Asıl dosya değil geçici bir kopyası açılır;
    /// böylece saklanan evrak yanlışlıkla değiştirilemez.
    /// </summary>
    public static void Open(IWin32Window owner, IDocumentService documentService, User caller, int documentId) =>
        Ui.TryRun(owner, () =>
        {
            DocumentFile file = documentService.Read(caller, documentId);
            string path = Path.Combine(TemporaryFolder, $"{Guid.NewGuid():N}{file.Extension}");
            FileErrors.Run(() =>
            {
                Directory.CreateDirectory(TemporaryFolder);
                File.WriteAllBytes(path, file.Content);
            }, "Evrak açılamadı. Geçici klasöre yazılamıyor.");

            try
            {
                using Process? process = Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
            }
            catch (Win32Exception)
            {
                throw new BusinessRuleException(
                    "Bu dosyayı açacak bir program bulunamadı. \"İndir\" düğmesiyle kaydedebilirsiniz.");
            }
        });

    /// <summary>Evrakı kullanıcının seçtiği yere, özgün adıyla kaydeder.</summary>
    public static void Download(IWin32Window owner, IDocumentService documentService, User caller, int documentId) =>
        Ui.TryRun(owner, () =>
        {
            DocumentFile file = documentService.Read(caller, documentId);
            using var dialog = new SaveFileDialog
            {
                Title = "Evrakı kaydet",
                FileName = file.FileName,
                Filter = $"Evrak (*{file.Extension})|*{file.Extension}"
            };
            if (dialog.ShowDialog(owner) == DialogResult.OK)
                FileErrors.Run(() => File.WriteAllBytes(dialog.FileName, file.Content),
                    "Dosya bu konuma kaydedilemedi. Başka bir klasör seçin.");
        });

    /// <summary>Açılan evrakların geçici kopyalarını siler; hâlâ açık olan dosya bir sonraki seferde silinir.</summary>
    public static void DeleteTemporaryCopies()
    {
        if (!Directory.Exists(TemporaryFolder))
            return;

        foreach (string path in Directory.GetFiles(TemporaryFolder))
        {
            try
            {
                File.Delete(path);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                // Dosya başka bir programda açık.
            }
        }
    }

    private static void Browse(ButtonEdit picker)
    {
        using var dialog = new OpenFileDialog
        {
            Title = "Evrak dosyası seçin",
            Filter = "Evrak dosyaları (*.pdf;*.jpg;*.jpeg;*.png)|*.pdf;*.jpg;*.jpeg;*.png"
        };
        if (dialog.ShowDialog(picker.FindForm()) == DialogResult.OK)
            picker.Text = dialog.FileName;
    }
}
