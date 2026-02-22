using Webmitech.Domain.Primitives;

namespace Webmitech.Domain.Entities;

public class Customer : BaseEntity
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    // Bir müşterinin birden fazla cihazı olabilir.
    public ICollection<Asset> Assets { get; set; } = new List<Asset>();
}