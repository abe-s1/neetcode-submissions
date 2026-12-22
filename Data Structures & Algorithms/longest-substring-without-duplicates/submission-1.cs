public class Solution 
{
    public int LengthOfLongestSubstring(string s)
    {
        var left = 0;
        var longest = 0;
        var encountered = new HashSet<char>(26);

        for (var right = 0; right < s.Length; right++) 
        {
            while (encountered.Contains(s[right]))
            {
                encountered.Remove(s[left]);
                left++;
            }

            encountered.Add(s[right]);

            longest = Math.Max(longest, right - left + 1);
        }

        return longest;
    }
}
