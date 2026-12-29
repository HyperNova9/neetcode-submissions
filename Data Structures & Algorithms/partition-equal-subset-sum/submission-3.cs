public class Solution {
    public bool CanPartition(int[] nums) {
        int n = nums.Length;
        int sum_nums = nums.Sum(x => x);

        if (sum_nums % 2 != 0)
            return false;

        int target = (int)sum_nums / 2;

        var DP = new bool[target + 1];

        for (int i = 1; i <= n; i++) {
            DP[0] = true;
            for (int j = target; j >= 0; j--) {
                if (nums[i - 1] <= j)
                    DP[j] = DP[j - nums[i - 1]] || DP[j];
            }
        }

        return DP[target];
    }
}
