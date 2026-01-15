using Suggestions.Interfaces;
using Suggestions.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Suggestions.Services
{
    public sealed class CandidateComparer : ICandidateComparer
    {
        public CandidateModel Create(string term, string choice) 
        {
            var normalizedChoice = choice.ToLowerInvariant();
            var normalizedTerm = term.ToLowerInvariant();

            return new CandidateModel(
                normalizedChoice,
                GetDifferenceScore(normalizedTerm, normalizedChoice),
                Math.Abs(choice.Length - normalizedTerm.Length)
            );
        }
        public bool IsComparable(string term, string choice)
        {
            return choice.Length >= term.Length;
        }
        private static int GetDifferenceScore(string term, string choice)
        {
            int diff = 0;

            for (int i = 0; i < term.Length; i++)
            {
                if (term[i] != choice[i])
                    diff++;
            }

            return diff;
        }
    }
}
