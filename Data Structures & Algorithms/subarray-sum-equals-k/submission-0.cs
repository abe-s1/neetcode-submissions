public class Solution
{
    public int SubarraySum(int[] nums, int k)
    {
        var count = 0;
        var sum = 0;
        var prefixSumCounts = new Dictionary<int, int>(nums.Length);  // prefixSum -> count
        prefixSumCounts[0] = 1;

        for (var i = 0; i < nums.Length; i++)
        {
            sum += nums[i];

            if (prefixSumCounts.TryGetValue(sum - k, out var value))
                count += value;
            
            prefixSumCounts[sum] = prefixSumCounts.GetValueOrDefault(sum) + 1;
        }

        return count;
    }
}