using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Suggestions.Interfaces;
using Suggestions.Models;

namespace Suggestions.Services
{
    public class SuggestionService : IAmTheTest
    {
        private readonly ICandidateComparer _comparer;
        public SuggestionService(ICandidateComparer comparer)
        {
            _comparer = comparer;
        }
        public IEnumerable<string> GetSuggestions(string term, IEnumerable<string> choices, int numberOfSuggestions)
        {
            var best = new List<CandidateModel>(numberOfSuggestions);

            foreach (var choice in choices)
            {
                if (!_comparer.IsComparable(term, choice))
                    continue;

                var candidate = _comparer.Create(term, choice);
                InsertCandidate(best, candidate, numberOfSuggestions);
            }

            return best.Select(x => x.Value);
        }
        private static void InsertCandidate(
        List<CandidateModel> list,
        CandidateModel candidate,
        int maxSize)
        {
            int index = list.FindIndex(x => candidate.IsBetterThan(x));

            if (index < 0)
            {
                if (list.Count < maxSize)
                    list.Add(candidate);
                return;
            }

            list.Insert(index, candidate);

            if (list.Count > maxSize)
                list.RemoveAt(list.Count - 1);
        }
    }
}
