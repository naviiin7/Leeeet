public class Solution 
{
    public int DayOfYear(string date) 
    {
        int year = int.Parse(date.Substring(0, 4));
        int month = int.Parse(date.Substring(5, 2));
        int day = int.Parse(date.Substring(8, 2));

        int[] daysInMonth = { 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };

        if ((year % 400 == 0) || (year % 4 == 0 && year % 100 != 0)) 
        {
            daysInMonth[1] = 29;
        }

        int totalDays = day;
        for (int i = 0; i < month - 1; i++) 
        {
            totalDays += daysInMonth[i];
        }

        return totalDays;
    }
}
