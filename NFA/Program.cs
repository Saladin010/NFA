using System;
using System.Collections.Generic;

class Program
{
    static bool NFA_recognizer(string s)
    {
        HashSet<int> currentStates = new HashSet<int> { 0 };

        for (int i = 0; i < s.Length; i++)
        {
            char ch = s[i];
            HashSet<int> nextStates = new HashSet<int>();

            foreach (int state in currentStates)
            {
                switch (state)
                {
                    case 0:
                        if (ch == 'a')
                        {
                            nextStates.Add(0); 
                            nextStates.Add(1); 
                        }
                        else if (ch == 'b')
                        {
                            nextStates.Add(0); 
                        }
                        else return false;
                        break;

                    case 1:
                        if (ch == 'b')
                        {
                            nextStates.Add(1); 
                            nextStates.Add(2); 
                        }
                        else if (ch != 'a') return false;
                        break;

                    case 2:
                        break;
                }
            }

            currentStates = nextStates;

            if (currentStates.Count == 0)
                return false;
        }

        if (currentStates.Contains(2))
            return true;
        else
            return false;
    }

    static void Main()
    {
        string token;
        Console.Write("Enter String: ");
        token = Console.ReadLine();

        if (NFA_recognizer(token))
            Console.WriteLine("accepted");
        else
            Console.WriteLine("rejected");
    }
}