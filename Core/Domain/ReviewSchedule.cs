namespace Lingvo.Hexagonal.Core.Domain;

public class ReviewSchedule
{
    public Guid FlashcardId { get; }
    public int IntervalDays { get; private set; }
    public double EaseFactor { get; private set; }
    public DateTime NextReviewAt { get; private set; }

    public ReviewSchedule(Guid flashcardId, DateTime now)
    {
        FlashcardId = flashcardId;
        IntervalDays = 0;
        EaseFactor = 2.5;
        NextReviewAt = now;
    }

    public ReviewSchedule(Guid flashcardId, int intervalDays, double easeFactor, DateTime nextReviewAt)
    {
        FlashcardId = flashcardId;
        IntervalDays = intervalDays;
        EaseFactor = easeFactor;
        NextReviewAt = nextReviewAt;
    }

    public void Recalculate(ReviewGrade grade, DateTime now)
    {
        if (grade == ReviewGrade.Forgot)
        {
            IntervalDays = 0;
            EaseFactor = Math.Max(1.3, EaseFactor - 0.2);
            NextReviewAt = now;
            return;
        }

        IntervalDays = IntervalDays switch
        {
            0 => 1,
            1 => 3,
            _ => (int)Math.Round(IntervalDays * EaseFactor)
        };

        EaseFactor = grade switch
        {
            ReviewGrade.Hard => Math.Max(1.3, EaseFactor - 0.15),
            ReviewGrade.Good => EaseFactor,
            ReviewGrade.Easy => EaseFactor + 0.15,
            _ => EaseFactor
        };

        NextReviewAt = now.AddDays(IntervalDays);
    }

    public void Reset(DateTime now)
    {
        IntervalDays = 0;
        EaseFactor = 2.5;
        NextReviewAt = now;
    }
}