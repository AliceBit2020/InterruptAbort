namespace Sinhronization
{
    internal class Program
    {
         static void Main()
            {
                Thread t = new Thread(delegate ()
                {
                   
                        // Thread.Sleep(Timeout.Infinite);///unhandled axcaption
                        try
                        {
                            Thread.Sleep(Timeout.Infinite);
                            Console.WriteLine("After sleep");
                        }
                        catch (ThreadInterruptedException)
                        {
                            Console.WriteLine("Forcibly ");
                        }

                        Console.WriteLine("Thread Woken!");
                    
                });
                t.Start();
            Console.WriteLine("Press any key to interrupt");
            Console.ReadLine();
                t.Interrupt();
            }
    }
}
