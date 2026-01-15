using Suggestions;
using Suggestions.Interfaces;
using Suggestions.Services;

namespace TestUnit
{
    public class SuggestionServiceTests
    {
        private readonly IAmTheTest _service;
        public SuggestionServiceTests()
        {
            _service = new SuggestionService(new CandidateComparer());
        }
        [Fact]
        public void Exact_match_should_have_score_zero_and_come_first()
        {
            var result = _service.GetSuggestions(
                "gros",
                new[] { "gras", "gros", "graisse" },
                1
            );

            Assert.Single(result);
            Assert.Equal("gros", result.First());
        }

        [Fact]
        public void Should_return_best_candidates_by_score_then_length()
        {
            var result = _service.GetSuggestions(
                "gros",
                new[] { "gros", "gras", "graisse", "agressif" },
                2
            );

            Assert.Equal(new[] { "gros", "gras" }, result);
        }
        [Fact]
        public void Words_shorter_than_term_should_be_ignored()
        {
            var result = _service.GetSuggestions(
                "gros",
                new[] { "go", "ros", "gro", "gros" },
                10
            );

            Assert.Equal(new[] { "gros" }, result);
        }

        [Fact]
        public void Should_be_case_insensitive()
        {
            var result = _service.GetSuggestions(
                "GrOs",
                new[] { "GROS", "GrAs" },
                2
            );

            Assert.Equal(new[] { "gros", "gras" }, result);
        }
    }
}
