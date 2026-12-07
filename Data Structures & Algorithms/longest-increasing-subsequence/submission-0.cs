public class Solution {
    public int LengthOfLIS(int[] nums) {
        int n = nums.Length;
        var DP = new int[n];
        Array.Fill(DP, 1);
        int global_max = 1;
        DP[0] = 1;
        for (int i = 1; i < n; i++) {
            int max = -1;
            for (int j = i - 1; j >= 0; j--) {
                if (nums[i] > nums[j] && DP[j] > max) {
                    max = DP[j];
                }
            }
            DP[i] = max != -1 ? max + 1 : 1;
            global_max = global_max < max + 1 ? max + 1 : global_max;
        }
        // Console.WriteLine(global_max);
        return global_max;
    }
}
