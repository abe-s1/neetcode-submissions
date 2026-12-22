impl Solution {
    pub fn length_of_longest_substring(s: String) -> i32 {
        let mut left = 0;
        let mut longest = 0;
        let mut encountered = HashSet::new();
        let chars: Vec<char> = s.chars().collect();

        for right in 0..chars.len() {
            while !encountered.insert(chars[right]) {
                encountered.remove(&chars[left]);
                left += 1;
            }

            longest = longest.max(right - left + 1);
        }

        longest.try_into().unwrap()
    }
}
