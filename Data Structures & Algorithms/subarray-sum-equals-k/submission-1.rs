impl Solution {
    pub fn subarray_sum(nums: Vec<i32>, k: i32) -> i32 {
        let mut subarrays = 0;
        let mut sum = 0;
        let mut prefix_sum_counts = HashMap::from([(0, 1)]);

        for num in nums {
            sum += num;

            if let Some(count) = prefix_sum_counts.get(&(sum - k)) {
                subarrays += count;
            }

            *prefix_sum_counts.entry(sum).or_insert(0) += 1;
        }

        subarrays
    }
}
