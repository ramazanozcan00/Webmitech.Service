namespace Webmitech.Domain.Primitives;

public abstract class BaseEntity
{
    // Id tipimiz Guid (Bunu baştan güvenceye almıştık)
    public Guid Id { get; protected set; } = Guid.NewGuid();

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // EKSİK OLAN ALAN BURASIYDI:
    // Soru işareti (?) koyuyoruz çünkü bir kayıt ilk oluşturulduğunda henüz güncellenmemiştir (null olabilir).
    public DateTime? UpdatedAt { get; set; }

    public bool IsDeleted { get; set; }
}