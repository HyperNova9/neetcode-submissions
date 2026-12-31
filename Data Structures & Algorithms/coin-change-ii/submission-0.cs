public class Solution {
    public int Change(int amount, int[] coins) {
        int n = coins.Length;
        var DP = new int[n + 1, amount + 1];
        for (int i = 0; i <= n; i++) {
            for (int j = 0; j <= amount; j++) {
                DP[i, 0] = 1;
                if (i == 0 || j == 0) {
                    DP[0, j] = 0;
                    continue;
                }
                if (j - coins[i - 1] >= 0) {
                    DP[i, j] = DP[i - 1, j] + DP[i, j - coins[i - 1]];
                } else
                    DP[i, j] = DP[i - 1, j];
            }
        }
        return DP[n, amount];
    }
}
