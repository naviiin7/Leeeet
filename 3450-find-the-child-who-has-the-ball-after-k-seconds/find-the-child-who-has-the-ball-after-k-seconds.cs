public class Solution
{
    public int NumberOfChild(int n, int k)
    {
        int cycle = 2 * (n - 1);  
        int r = k % cycle;         

        if (r < n)
            return r;             
        return cycle - r;          
    }
}