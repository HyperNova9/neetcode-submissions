public class Solution {
    public int LongestCommonSubsequence(string text1, string text2) {
        int m = text1.Length;
        int n = text2.Length;

        var DP = new int[n + 1];
        var prev_DP = new int[n + 1];
        for (int i = 0; i <= m; i++) {
            var tmp = 0;
            for (int j = 0; j <= n; j++) {
                if (i == 0 || j == 0) {
                    DP[j] = 0;
                    prev_DP[j] = 0;
                    continue;
                }

                if (text1[i - 1] == text2[j - 1]) {
                    DP[j] = tmp + 1;
tmp = prev_DP[j];                  prev_DP[j] = DP[j];
                    continue;
                }

                tmp = prev_DP[j];
                DP[j] = Math.Max(prev_DP[j], DP[j - 1]);
                prev_DP[j] = DP[j];
            }
        }

        return prev_DP[n];
    }
}
