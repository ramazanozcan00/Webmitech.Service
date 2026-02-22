using Webmitech.Domain.Primitives;

namespace Webmitech.Domain.Entities;

public class Ticket : BaseEntity
{
    public Guid CustomerId { get; set; }
    public Guid AssetId { get; set; } // Hangi cihaz için açıldı?

    public string Description { get; set; } = string.Empty; // Müşterinin şikayeti: "Ekran kırık, görüntü gelmiyor."

    // Arıza kaydının durumu (Yeni, Beklemede, Çözüldü vb.)
    public string Status { get; set; } = "New";

    // Öncelik durumu
    public string Priority { get; set; } = "Medium";

    public Customer? Customer { get; set; }
    public Asset? Asset { get; set; }
}