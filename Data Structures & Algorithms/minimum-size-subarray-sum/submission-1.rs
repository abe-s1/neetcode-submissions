impl Solution {
    pub fn min_sub_array_len(target: i32, nums: Vec<i32>) -> i32 {
        let mut window_sum = 0;
        let mut min_window = nums.len() + 1;
        let mut left = 0;

        for right in 0..nums.len() {
            window_sum += nums[right];

            while window_sum >= target {
                min_window = min_window.min(right - left + 1);
                window_sum -= nums[left];
                left += 1;
            }
        }

        if min_window == nums.len() + 1 {
            0
        } else {
            min_window.try_into().unwrap()
        }
    }
}
