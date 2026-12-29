public class Solution {
    public bool CanPartition(int[] nums) {
        int n = nums.Length;
        int sum_nums = nums.Sum(x => x);

        if (sum_nums % 2 != 0)
            return false;

        int target = (int)sum_nums / 2;

        var DP = new bool [n + 1][];

        Array.Fill(DP, new bool[target + 1]);
        Array.Fill(DP[0], false);
        for (int i = 1; i <= n; i++) {
            DP[i][0] = true;
            Console.WriteLine();
            for (int j = target; j >= 0; j--) {
                if (nums[i - 1] <= j)
                    DP[i][j] = DP[i][j - nums[i - 1]] || DP[i - 1][j];
                else
                    DP[i][j] = DP[i - 1][j];
                // Console.Write($"{DP[i][j]} ");
            }
        }

        return DP[n][target];
    }
}
