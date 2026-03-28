//laba8
//21,BAZA
using System.Collections;
Queue queue = new Queue();
Random random = new Random();
int n = random.Next(10, 20);
for (int i = 0; i < n; i++)
{
    queue.Enqueue(random.Next(10, 100));
}
foreach (int i in queue)
    Console.Write(i + " ");
Console.WriteLine();
double sum = 0;
foreach (int i in queue)
    sum += i;
Console.WriteLine($"Avg={(sum / queue.Count):F2}");