namespace Lingvo.Hexagonal.Core.Domain;

public class Flashcard
{
    public Guid Id { get; }
    public Guid DeckId { get; }
    public string Term { get; }
    public string Translation { get; }
    public string Example { get; }
    public CardStatus Status { get; private set; }
    public int ConsecutiveFailures { get; private set; }
    public ReviewSchedule Schedule { get; }

    public Flashcard(Guid id, Guid deckId, string term, string translation, string example, DateTime now)
    {
        if (string.IsNullOrWhiteSpace(term) || string.IsNullOrWhiteSpace(translation))
            throw new DomainException("Слово та переклад обов'язкові.");

        Id = id;
        DeckId = deckId;
        Term = term.Trim();
        Translation = translation.Trim();
        Example = example?.Trim() ?? string.Empty;
        Status = CardStatus.New;
        ConsecutiveFailures = 0;
        Schedule = new ReviewSchedule(id, now);
    }


    public Flashcard(
        Guid id, Guid deckId, string term, string translation, string example,
        CardStatus status, int consecutiveFailures, ReviewSchedule schedule)
    {
        Id = id;
        DeckId = deckId;
        Term = term;
        Translation = translation;
        Example = example;
        Status = status;
        ConsecutiveFailures = consecutiveFailures;
        Schedule = schedule;
    }

    public void ApplyReview(ReviewGrade grade, DateTime now)
    {
        Schedule.Recalculate(grade, now);

        if (grade == ReviewGrade.Forgot)
        {
            ConsecutiveFailures++;
            Status = CardStatus.Learning;
        }
        else
        {
            ConsecutiveFailures = 0;
            Status = Schedule.IntervalDays >= 7 ? CardStatus.Mastered : CardStatus.Learning;
        }
    }

    public void ResetProgress(DateTime now)
    {

        if (Status == CardStatus.New || ConsecutiveFailures < 2)
        {
            throw new DomainException(
                "Бізнес-правило BR-6 порушено: скинути прогрес можна лише для вивчуваної картки з щонайменше 2 невдалими спробами поспіль.");
        }

        Status = CardStatus.New;
        ConsecutiveFailures = 0;
        Schedule.Reset(now);
    }
}