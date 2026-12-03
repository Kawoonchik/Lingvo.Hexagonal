namespace Lingvo.Hexagonal.Core.Domain;
public class StudySession
{
    private readonly List<ReviewLog> _logs = new();

    public Guid Id { get; }
    public Guid UserId { get; }
    public Guid DeckId { get; }
    public DateTime StartedAt { get; }
    public DateTime? CompletedAt { get; private set; }
    public bool IsActive => CompletedAt == null;
    public IReadOnlyList<ReviewLog> Logs => _logs.AsReadOnly();

    public StudySession(Guid id, Guid userId, Guid deckId, DateTime startedAt, DateTime? completedAt = null, IEnumerable<ReviewLog>? logs = null)
    {
        Id = id;
        UserId = userId;
        DeckId = deckId;
        StartedAt = startedAt;
        CompletedAt = completedAt;

        if (logs != null)
            _logs.AddRange(logs);
    }

    public ReviewLog RecordReview(Flashcard card, ReviewGrade grade, DateTime now)
    {
        // BR-4: Оцінити картку можна лише у відкритій сесії, і картка має належати колоді цієї сесії
        if (!IsActive)
            throw new DomainException("Бізнес-правило BR-4 порушено: навчальна сесія вже завершена.");

        if (card.DeckId != DeckId)
            throw new DomainException("Бізнес-правило BR-4 порушено: картка не належить колоді поточної сесії.");

        card.ApplyReview(grade, now);

        var log = new ReviewLog(Guid.NewGuid(), Id, card.Id, grade, now);
        _logs.Add(log);
        return log;
    }

    public void Complete(DateTime now)
    {
        if (!IsActive)
            throw new DomainException("Навчальна сесія вже завершена.");

        CompletedAt = now;
    }
}