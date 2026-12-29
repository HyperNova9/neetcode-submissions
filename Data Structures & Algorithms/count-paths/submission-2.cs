public class Solution {
    public int UniquePaths(int m, int n) {
        var DP = new int[n];
        Array.Fill(DP, 1);

        if (m == 1 || n == 1)
            return 1;

        for (int i = 1; i < m; i++) {
            for (int j = 1; j < n; j++) {
                DP[j] = DP[j - 1] + DP[j];
            }
        }

        return DP[n - 1];
    }
}
