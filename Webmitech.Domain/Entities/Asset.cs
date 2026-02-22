using Webmitech.Domain.Primitives;

namespace Webmitech.Domain.Entities;

public class Asset : BaseEntity
{
    public Guid CustomerId { get; set; } // Bu cihaz hangi müşteriye ait?

    public string Name { get; set; } = string.Empty; // Örn: iPhone 13, Beko Çamaşır Makinesi
    public string Brand { get; set; } = string.Empty; // Marka
    public string Model { get; set; } = string.Empty; // Model

    // Barkod okuyucu veya mobil kamera ile aratılacak kritik alan
    public string SerialOrBarcodeNumber { get; set; } = string.Empty;

    // Navigasyon (Bağlantı) özelliği
    public Customer? Customer { get; set; }
}