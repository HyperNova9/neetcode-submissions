public class Solution {
    public int MaxProfit(int[] prices) {
        int n = prices.Length;
        var DP = new int[n + 2, 2]; 
        
        for (int i = n - 1; i >= 0; i--)
        {
            DP[i, 1] = Math.Max(DP[i + 1, 0] - prices[i], DP[i + 1, 1]);
            DP[i, 0] = Math.Max(DP[i + 2, 1] + prices[i], DP[i + 1, 0]);
        }
        
        return DP[0, 1];
    }
}
