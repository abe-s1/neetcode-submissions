public class Solution
{
    public int Search(int[] nums, int target)
    {
        var start = 0;
        var end = nums.Length - 1;

        var mid = start + (end - start) / 2;
        while (start <= end)
        {          
            if (nums[mid] == target) return mid;

            if (nums[mid] < target)
                start = mid + 1;
            else
                end = mid - 1;

            mid = start + (end - start) / 2;
        }

        return -1;
    }
}