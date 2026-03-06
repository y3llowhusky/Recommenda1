using Recommenda.Domain.Commons;

namespace Recommenda.Domain.Entities;

public class Rating : BaseEntity
{
    public Guid ContentId { get; private set; }
    
    public Guid UserId { get; set; }

    public int Score { get; private set; }

    public Rating(Guid contentId, Guid userId, string title)
    {
        ContentId = contentId;
        UserId = userId;

        UpdateScore(score);
    }
}