using Imsat.Game.Model.Entities;
using Imsat.Game.Model.Entities.Operations;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace Imsat.Game.Model.Comparers
{

    internal class MemberComparer : IComparer<string>
    {
        private readonly Regex _regex;

        public MemberComparer()
        {
            _regex = new Regex(@"\d+");
        }
        public int Compare(string x, string y)
        {
            var result1 = TryGetValue(x, out int val1);
            var result2 = TryGetValue(y, out int val2);
            if (result1 && result2)
            {
                if (val1 > val2) return 1;
                else if (val1 < val2) return -1;
                else return 0;
            }
            else if (result1)
            {
                return -1;
            }
            else if (result2)
            {
                return 1;
            }
            else
            {
                return x.CompareTo(y);
            }

        }

        private bool TryGetValue(string name, out int val)
        {
            var match = _regex.Match(name);
            if (match.Success)
            {
                return int.TryParse(match.Value, out val);
            }
            val = 0;
            return false;
        }
    }
}
