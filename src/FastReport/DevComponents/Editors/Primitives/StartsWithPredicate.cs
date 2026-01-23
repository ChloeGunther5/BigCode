namespace FastReport.DevComponents.Editors.Primitives
{
    using System;

    internal class StartsWithPredicate
    {
        private string _Prefix;
        private int _MaxMatches;
        private int _MatchCount;

        public StartsWithPredicate(string prefix);
        public StartsWithPredicate(string prefix, int maxMatches);
        private bool IsMatch(string s);
        private bool IsMatchTop(string s);
        public void ResetMatchCount();

        public string Prefix { get; set; }

        public int MaxMatches { get; set; }

        public Predicate<string> Match { get; }

        public Predicate<string> MatchTop { get; }
    }
}

