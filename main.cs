using System;
using System.Collections.Generic;
using System.Linq;

namespace Course2lab8
{
    internal class main
    {
        public static void Main()
        {
            int[,] G;
            int numG, current;
            int[] visited;
            Random rand = new Random();

            Console.WriteLine("Введите количество вершин в графе: ");
            numG = Convert.ToInt32(Console.ReadLine());

            visited = new int[numG];
            G = new int[numG, numG];

            for (int i = 0; i < numG; i++)
            {
                visited[i] = 0;
                for (int j = i; j < numG; j++)
                {
                    G[i, j] = G[j, i] = (i == j ? 0 : rand.Next(0, 2));
                }
            }

            Console.WriteLine("\nСгенерированная матрица:");
            for (int i = 0; i < numG; i++)
            {
                for (int j = 0; j < numG; j++)
                {
                    Console.Write(G[i, j] + " ");
                }
                Console.WriteLine();
            }

            Dictionary<int, List<int>> adjacencyList = MatrixToList(G, numG);

            Console.WriteLine("\nСписок смежности:");
            PrintAdjacencyList(adjacencyList);

            Console.WriteLine("Выберите, с какой вершины начать обход: ");
            current = Convert.ToInt32(Console.ReadLine());

            
            Console.WriteLine("\nОбход графа в ширину (матрица, CustomQueue): ");
            int[] visited1 = new int[numG];
            DateTime startTime = DateTime.Now;
            BFSWithCustomQueue(G, numG, visited1, current);
            DateTime endTime = DateTime.Now;
            TimeSpan executionTime1 = endTime - startTime;
            Console.WriteLine($"Этот обход выполнился за: {executionTime1.TotalMilliseconds} мс");

           
            Console.WriteLine("\nОбход графа в ширину (матрица, стандартная очередь): ");
            int[] visited2 = new int[numG];
            startTime = DateTime.Now;
            BFSWithStandardQueue(G, numG, visited2, current);
            endTime = DateTime.Now;
            TimeSpan executionTime2 = endTime - startTime;
            Console.WriteLine($"Этот обход выполнился за: {executionTime2.TotalMilliseconds} мс");


            Console.WriteLine("\nОбход графа в ширину (список смежности): ");
            int[] visited3 = new int[numG];
            startTime = DateTime.Now;
            BFSWithAdjacencyList(adjacencyList, numG, visited3, current);
            endTime = DateTime.Now;
            TimeSpan executionTime3 = endTime - startTime;
            Console.WriteLine($"Этот обход выполнился за: {executionTime3.TotalMilliseconds} мс");
        }

       
        public static void BFSWithStandardQueue(int[,] G, int numG, int[] visited, int s)
        {
            Queue<int> q = new Queue<int>();
            visited[s] = 1;
            q.Enqueue(s);

            while (q.Count != 0)
            {
                int v = q.Dequeue(); 
                Console.Write(v + " ");

                for (int i = 0; i < numG; i++)
                {
                    if (G[v, i] == 1 && visited[i] == 0)
                    {
                        q.Enqueue(i);
                        visited[i] = 1;
                    }
                }
            }
            Console.WriteLine();
        }

        

        public static void BFSWithCustomQueue(int[,] G, int numG, int[] visited, int s)
        {
            CustomQueue<int> q = new CustomQueue<int>();
            visited[s] = 1;
            q.Enqueue(s);

            while (q.Count != 0)
            {
                int v = q.Dequeue(); 

                Console.Write(v + " ");

                for (int i = 0; i < numG; i++)
                {
                    if (G[v, i] == 1 && visited[i] == 0)
                    {
                        q.Enqueue(i);
                        visited[i] = 1;
                    }
                }
            }
            Console.WriteLine();
        }

        

        public static void BFSWithAdjacencyList(Dictionary<int, List<int>> adjacencyList, int numG, int[] visited, int s)
        {
            Queue<int> q = new Queue<int>();
            visited[s] = 1;
            q.Enqueue(s);

            while (q.Count != 0)
            {
                int v = q.Dequeue();
                Console.Write(v + " ");

               

                if (adjacencyList.ContainsKey(v))
                {
                    foreach (int neighbor in adjacencyList[v])
                    {
                        if (visited[neighbor] == 0)
                        {
                            q.Enqueue(neighbor);
                            visited[neighbor] = 1;
                        }
                    }
                }
            }
            Console.WriteLine();
        }

       

        public static Dictionary<int, List<int>> MatrixToList(int[,] matrix, int numG)
        {
            Dictionary<int, List<int>> adjacencyList = new Dictionary<int, List<int>>();

            for (int i = 0; i < numG; i++)
            {
                List<int> neighbors = new List<int>();
                for (int j = 0; j < numG; j++)
                {
                    if (matrix[i, j] == 1)
                    {
                        neighbors.Add(j);
                    }
                }
                adjacencyList[i] = neighbors;
            }

            return adjacencyList;
        }

        

        public static void PrintAdjacencyList(Dictionary<int, List<int>> adjacencyList)
        {
            foreach (var vertex in adjacencyList.Keys.OrderBy(k => k))
            {
                Console.Write($"{vertex}: ");
                foreach (int neighbor in adjacencyList[vertex].OrderBy(n => n))
                {
                    Console.Write($"{neighbor} ");
                }
                Console.WriteLine();
            }
        }
    }

   

    public class CustomQueue<T>
    {
        private LinkedList<T> elements = new LinkedList<T>();

        public int Count => elements.Count;

        public void Enqueue(T item)
        {
            elements.AddLast(item);
        }

        public T Dequeue()
        {
            if (elements.Count == 0)
                throw new InvalidOperationException("Очередь пуста");

            T item = elements.First.Value;
            elements.RemoveFirst();
            return item;
        }

        public T Peek()
        {
            if (elements.Count == 0)
                throw new InvalidOperationException("Очередь пуста");

            return elements.First.Value;
        }

        public bool Contains(T item)
        {
            return elements.Contains(item);
        }

        public bool Remove(T item)
        {
            return elements.Remove(item);
        }

        public void Display()
        {
            if (elements.Count == 0)
            {
                Console.WriteLine("Очередь пуста");
                return;
            }

            Console.WriteLine("Элементы очереди: " + string.Join(" -> ", elements));
        }
    }
}