namespace Lingvo.Hexagonal.Core.Domain;

public class Deck
{
    private readonly List<Flashcard> _cards = new();

    public Guid Id { get; }
    public Guid OwnerId { get; }
    public string Title { get; }
    public string TargetLanguage { get; }
    public bool IsArchived { get; private set; }
    public IReadOnlyList<Flashcard> Cards => _cards.AsReadOnly();

    public Deck(Guid id, Guid ownerId, string title, string targetLanguage, bool isArchived = false, IEnumerable<Flashcard>? cards = null)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException("Назва колоди не може бути порожньою.");

        Id = id;
        OwnerId = ownerId;
        Title = title.Trim();
        TargetLanguage = targetLanguage.Trim();
        IsArchived = isArchived;

        if (cards != null)
            _cards.AddRange(cards);
    }

    public Flashcard AddCard(string term, string translation, string example, DateTime now)
    {

        if (IsArchived)
            throw new DomainException("Бізнес-правило BR-5 порушено: неможливо додати картку до архівної колоди.");


        if (_cards.Any(c => string.Equals(c.Term, term.Trim(), StringComparison.OrdinalIgnoreCase)))
            throw new DomainException($"Бізнес-правило BR-3 порушено: слово '{term.Trim()}' вже існує в цій колоді.");

        var card = new Flashcard(Guid.NewGuid(), Id, term, translation, example, now);
        _cards.Add(card);
        return card;
    }

    public void Archive()
    {

        if (IsArchived)
            throw new DomainException("Бізнес-правило BR-5 порушено: колода вже перебуває в архіві.");

        IsArchived = true;
    }

    public IReadOnlyList<Flashcard> GetDueCards(DateTime now) =>
        _cards.Where(c => c.Schedule.NextReviewAt <= now).ToList();
}