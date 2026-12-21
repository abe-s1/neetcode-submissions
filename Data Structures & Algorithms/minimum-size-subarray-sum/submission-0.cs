public class Solution
{
    public int MinSubArrayLen(int target, int[] nums)
    {
        var left = 0;
        var right = 0;
        var windowSum = 0;
        var minLen = nums.Length + 1;

        while (right < nums.Length) 
        {
            windowSum += nums[right];

            while (windowSum >= target)  // this will exit when left surpasses right, since windowSum will hit 0 and target is always >= 1
            {
                minLen = Math.Min(minLen, right - left + 1);
                windowSum -= nums[left];
                left++;
            }

            right++;
        }

        return minLen > nums.Length ? 0 : minLen;
    }
}