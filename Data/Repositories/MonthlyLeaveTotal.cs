using PerFac.Models;

namespace PerFac.Data.Repositories;

/// <summary>Bir ayda başlayan, aynı türdeki izinlerin toplam günü. GROUP BY sorgusunun bir satırıdır.</summary>
public record MonthlyLeaveTotal(int Month, LeaveKind Kind, int Days);
