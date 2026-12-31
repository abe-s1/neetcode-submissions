impl Solution {
    pub fn find_max_length(nums: Vec<i32>) -> i32 {
        let mut max_length = 0;
        let mut balance = 0;
        let mut balances_first_index = HashMap::from([(0, -1)]);

        for (i, num) in nums.iter().enumerate() {
            balance += if nums[i] == 1 { 1 } else { -1 };

            let i = i as i32;
            if let Some(index) = balances_first_index.get(&balance) {
                max_length = max_length.max(i - index);
            } else {
                balances_first_index.insert(balance, i);
            }
        }

        max_length
    }
}