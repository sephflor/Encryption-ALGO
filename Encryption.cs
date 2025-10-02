using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

class Result
{
    public static string encryption(string s)
    {
        
        string cleanString = string.Concat(s.Where(c => !char.IsWhiteSpace(c)));
        int L = cleanString.Length;
        
    
        double root = Math.Sqrt(L);
        int rows = (int)Math.Floor(root);
        int cols = (int)Math.Ceiling(root);
        
       
        if (rows * cols < L)
            rows = cols;
        
        
        StringBuilder encrypted = new StringBuilder();
        
        for (int col = 0; col < cols; col++)
        {
            for (int row = 0; row < rows; row++)
            {
                int index = row * cols + col;
                if (index < L)
                {
                    encrypted.Append(cleanString[index]);
                }
            }
            if (col < cols - 1)
                encrypted.Append(' ');
        }
        
        return encrypted.ToString();
    }
}

class Solution
{
    public static void Main(string[] args)
    {
        string s = Console.ReadLine();
        string result = Result.encryption(s);
        Console.WriteLine(result);
    }
}
