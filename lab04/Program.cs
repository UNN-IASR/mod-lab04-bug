using System;

namespace BugPro
{
    class Program
    {
        static void Main(string[] args)
        {
            Bug bug = new Bug();

            Console.WriteLine(bug);

            bug.Triage();
            Console.WriteLine(bug);

            bug.StartFix();
            Console.WriteLine(bug);

            bug.Fix();
            Console.WriteLine(bug);

            bug.Close();
            Console.WriteLine(bug);

            bug.Reopen();
            Console.WriteLine(bug);
        }
    }
}
