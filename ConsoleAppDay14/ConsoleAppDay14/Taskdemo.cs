using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Diagnostics;


namespace ConsoleAppDay14
{
    public class Taskdemo
    {
        public  async void TaskAwaitdemo()
        {
            //----------------------practice------------------------
            //job-1

            //var t1 = Task.Run(() =>
            //{
            //    for (int i = 0; i < 5; i++)
            //    {
            //        Console.WriteLine("Method 1 called");
            //        Thread.Sleep(1000);
            //    }
            //});

            // job2

            //var t2 = Task.Run(() =>
            //{
            //    for (int i = 0; i < 5; i++)
            //    {
            //        Console.WriteLine("Method 2 called");
            //        Thread.Sleep(1000);
            //    }
            //});
            //Task.WaitAll(t1, t2);
            //Console.WriteLine("Both task Completed Successfully!");


            //----------------------practice------------------------
            await Task.Run(() =>
            {
                for (int i = 0; i < 5; i++)
                {
                    Console.WriteLine("Method 1 called");
                    Thread.Sleep(1000);
                }
            });

            
            // await : is a simplified way to wait for task to be completed
            await Task.Run(() =>
            {
                for (int i = 0; i < 5; i++)
                {
                    Console.WriteLine("Method 2 called");
                    Thread.Sleep(1000);
                }
            });
            
            Console.WriteLine("Both task Completed Successfully!");
        }

        //----------------------practice------------------------
        public void NonParellel()
        {
            //runs slower and keeping track how much time it took to run the loop
            // by default it uses single processsor and single thread to do job
            // output :
//Non Parellel Method Running1
//Non Parellel Method Running1
//Non Parellel Method Running1
//Non Parellel Method Running1
//Non Parellel Method Running1
//Total Milliseconds took is 5058

            Stopwatch sw = Stopwatch.StartNew();
            sw.Start();
            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine("Non Parellel Method Running "+Thread.CurrentThread.ManagedThreadId);
                Thread.Sleep(1000);
            }
            sw.Stop();
            Console.WriteLine("Total Milliseconds took is "+sw.ElapsedMilliseconds);
        }
        public void Parellel()
        {
            //runs faster
            Stopwatch sw = Stopwatch.StartNew();
            sw.Start();
            Parallel.For(0, 10, i =>
            { 
            Console.WriteLine("Parellel Method Running " + Thread.CurrentThread.ManagedThreadId);
            Thread.Sleep(1000);
        });
        sw.Stop();
            Console.WriteLine("Total Milliseconds took is " + sw.ElapsedMilliseconds);
        }
       

    }

}
