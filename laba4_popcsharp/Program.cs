using System;
using System.Threading;

class Table
{
    private readonly Semaphore[] forks = new Semaphore[5];
    public Table()
    {
        for (int i = 0; i < forks.Length; i++)
        {
            forks[i] = new Semaphore(1, 1); 
        }
    }

    public void GetFork(int id)
    {
        forks[id].WaitOne(); 
    }

    public void PutFork(int id)
    {
        forks[id].Release(); 
    }
}

class Philosopher
{
    private readonly Table table;
    private readonly int leftFork, rightFork;
    private readonly int id;

    public Philosopher(int id, Table table)
    {
        this.id = id;
        this.table = table;

        rightFork = id;
        leftFork = (id + 1) % 5;

        Thread thread = new Thread(Run);
        thread.Start();
    }

    private void Run()
    {
        for (int i = 0; i < 10; i++)
        {
            Console.WriteLine($"Philosopher {id} is thinking {i + 1} times");
           
            if (id != 4)
            {
                table.GetFork(rightFork); 
                table.GetFork(leftFork);
            }
            else
            {
                table.GetFork(leftFork);  
                table.GetFork(rightFork);
            }

            Console.WriteLine($"Philosopher {id} is eating {i + 1} times");
          
            table.PutFork(leftFork);
            table.PutFork(rightFork);

        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        Table table = new Table();
        for (int i = 0; i < 5; i++)
        {
            new Philosopher(i, table);
        }
        Console.ReadKey();
    }
}