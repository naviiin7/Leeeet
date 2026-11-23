
public class Solution
{
    public int SumOfEncryptedInt(int[] nums)
    {
        int sum = 0;

        for (int i = 0; i < nums.Length; i++)
        {
            int num = nums[i];
            int max = 0;
            int digits = 0;

            int temp = num;

            while (temp > 0)
            {
                int digit = temp % 10;

                if (digit > max)
                    max = digit;

                digits++;
                temp /= 10;
            }

            int cryp = 0;

            for (int j = 0; j < digits; j++)
            {
                cryp = cryp * 10 + max;
            }

            sum += cryp;
        }

        return sum;
    }
}
