using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace _2.Abort_Framework
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Thread t = new Thread(delegate ()
            {
                try
                {
                    Thread.Sleep(Timeout.Infinite);
                    Console.WriteLine("After sleep");
                }
                catch (ThreadAbortException)
                { Console.WriteLine("Aborted "); 
                   Thread.ResetAbort();
                }
                Console.WriteLine("Thread Woken!");/// коли  є Thread.ResetAbort();

            });
            t.Start();
            Console.WriteLine("Press any key to abort");
            Console.ReadLine();
            t.Abort();
        }
    }
}
