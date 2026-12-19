using PerFac.Models;

namespace PerFac.Services;

/// <summary>Evrak türlerinin Türkçe adları (E1); hem ekranlar hem denetim kaydı kullanır.</summary>
public static class DocumentTypes
{
    public static string GetName(DocumentType type) => type switch
    {
        DocumentType.Identity => "Kimlik",
        DocumentType.Residence => "İkametgah",
        DocumentType.Diploma => "Diploma",
        DocumentType.MedicalReport => "Rapor",
        _ => throw new ArgumentOutOfRangeException(nameof(type))
    };
}
