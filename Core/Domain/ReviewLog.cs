namespace Lingvo.Hexagonal.Core.Domain;

public class ReviewLog
{
    public Guid Id { get; }
    public Guid SessionId { get; }
    public Guid FlashcardId { get; }
    public ReviewGrade Grade { get; }
    public DateTime ReviewedAt { get; }

    public ReviewLog(Guid id, Guid sessionId, Guid flashcardId, ReviewGrade grade, DateTime reviewedAt)
    {
        Id = id;
        SessionId = sessionId;
        FlashcardId = flashcardId;
        Grade = grade;
        ReviewedAt = reviewedAt;
    }
}