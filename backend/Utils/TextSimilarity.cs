namespace Backend.Utils
{
    public static class TextSimilarity
    {
        public static int LevenshteinDistance(string s, string t)
        {
            if (string.IsNullOrEmpty(s)) return t.Length;
            if (string.IsNullOrEmpty(t)) return s.Length;

            int[,] dp = new int[s.Length + 1, t.Length + 1];

            for (int i = 0; i <= s.Length; i++)
                dp[i, 0] = i;
            for (int j = 0; j <= t.Length; j++)
                dp[0, j] = j;

            for (int i = 1; i <= s.Length; i++)
            {
                for (int j = 1; j <= t.Length; j++)
                {
                    int cost = s[i - 1] == t[j - 1] ? 0 : 1;
                    dp[i, j] = Math.Min(
                        Math.Min(dp[i - 1, j] + 1, dp[i, j - 1] + 1),
                        dp[i - 1, j - 1] + cost
                    );
                }
            }

            return dp[s.Length, t.Length];
        }
        public static double Similarity(string s, string t)
        {
            int maxLen = Math.Max(s.Length, t.Length);
            if (maxLen == 0) return 1.0;
            return 1.0 - (double)LevenshteinDistance(s, t) / maxLen;
        }
        public static double BleuScore(string candidate, string reference)
        {
            if (string.IsNullOrWhiteSpace(candidate) || string.IsNullOrWhiteSpace(reference))
                return 0.0;

            var candidateWords = candidate.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var referenceWords = reference.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            if (candidateWords.Length == 0)
                return 0.0;

            int overlap = candidateWords.Count(word => referenceWords.Contains(word));

            return (double)overlap / candidateWords.Length;
        }
        public static double LengthRatio(string candidate, string reference)
        {
            if (reference.Length == 0) return 0;
            return (double)candidate.Length / reference.Length;
        }
        public static double WordRatio(string candidate, string reference)
        {
            var cWords = candidate.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var rWords = reference.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (rWords.Length == 0) return 0;
            return (double)cWords.Length / rWords.Length;
        }
    }
}