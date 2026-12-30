public class Solution {
    public int LongestCommonSubsequence(string text1, string text2) {
        int m = text1.Length;
        int n = text2.Length;
        
        var DP = new int[m+1][];
        for (int i = 0; i <= m; i++)
            DP[i] = new int[n + 1];
        
        for (int i = 0; i <= m; i++)
        {
            for (int j = 0; j <= n; j++)
            {
                if (i == 0 || j == 0)
                {
                    DP[i][j] = 0;
                    continue;
                }
                    
                if (text1[i - 1] == text2[j - 1])  
                {
                    DP[i][j] = DP[i - 1][j - 1] + 1;
                    continue;
                }
                
                DP[i][j] = Math.Max(DP[i - 1][j], DP[i][j - 1]);
            }
        }
        
        return DP[m][n];
    }
}
