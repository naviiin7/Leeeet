
public class Solution
{
    public int SumOfEncryptedInt(int[] nums)
    {
        int sum = 0;

        foreach (int num in nums)
        {
            int temp = num;
            int max = 0;
            int multiplier = 0;

            while (temp > 0)
            {
                int digit = temp % 10;

                max = Math.Max(max, digit);
                multiplier = multiplier * 10 + 1;

                temp /= 10;
            }

            sum += max * multiplier;
        }

        return sum;
    }
}
