public class Solution
{
    public int FindMaxLength(int[] nums)
    {
        var balance = 0;
        var maxLength = 0;
        var balancesFirstIndex = new Dictionary<int, int> { [0] = -1 };  // balance -> earliest index encountered

        for (var i = 0; i < nums.Length; i++)
        {
            balance += nums[i] == 1 ? 1 : -1;

            if (balancesFirstIndex.TryGetValue(balance, out var index))
                maxLength = Math.Max(maxLength, i - index);
            else
                balancesFirstIndex[balance] = i;
        }

        return maxLength;
    }
}