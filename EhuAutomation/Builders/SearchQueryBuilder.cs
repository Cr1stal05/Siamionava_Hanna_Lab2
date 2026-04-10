using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Patterns.Builders
{
    public class SearchQueryBuilder
    {
        private string _primaryTerm;
        private string _modifier;

        public SearchQueryBuilder WithPrimaryTerm(string term)
        {
            _primaryTerm = term;
            return this;
        }

        public SearchQueryBuilder WithModifier(string modifier)
        {
            _modifier = modifier;
            return this;
        }

        public string Build() => string.IsNullOrEmpty(_modifier) ? _primaryTerm : $"{_primaryTerm} {_modifier}";
    }
}
