namespace Suggestions.Models
{
    public record struct CandidateModel(
        string Value,
        int Score,
        int LengthDiff)
    {
        public bool IsBetterThan(CandidateModel other)
        {
            if (Score != other.Score)
                return Score < other.Score;

            if (LengthDiff != other.LengthDiff)
                return LengthDiff < other.LengthDiff;

            return string.CompareOrdinal(Value, other.Value) < 0;
        }
    }
}
