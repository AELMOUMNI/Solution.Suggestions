using Suggestions.Services;

namespace TestUnit
{
    public class CandidateComparerTests
    {
        private readonly CandidateComparer _comparer = new();

        [Fact]
        public void Should_reject_choice_shorter_than_term()
        {
            Assert.False(_comparer.IsComparable("gros", "go"));
        }

        [Fact]
        public void Should_accept_choice_with_same_or_longer_length()
        {
            Assert.True(_comparer.IsComparable("gros", "gras"));
        }

        [Fact]
        public void Difference_score_should_be_zero_for_exact_match()
        {
            var candidate = _comparer.Create("gros", "gros");

            Assert.Equal(0, candidate.Score);
        }

        [Fact]
        public void Difference_score_should_count_character_differences()
        {
            var candidate = _comparer.Create("gros", "gras");

            Assert.Equal(1, candidate.Score);
        }

        [Fact]
        public void Length_difference_should_be_absolute_difference()
        {
            var candidate = _comparer.Create("gros", "graisse");

            Assert.Equal(3, candidate.LengthDiff);
        }

    }
}
