using Suggestions.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Suggestions.Interfaces
{
    public interface ICandidateComparer
    {
        public CandidateModel Create(string term, string choice);
        public bool IsComparable(string term, string choice);
    }
}
