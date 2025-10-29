using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearnDataStructures.DataStructures
{
    internal class LearningQueues
    {
        Queue<string> myQueue = new Queue<string>();

        public void addElementsToQueue()
        {
            myQueue.Enqueue("First");
            myQueue.Enqueue("Second");
            myQueue.Enqueue("Third");
            myQueue.Enqueue("Fourth");

            getQueueElements();
        }

        public void getQueueElements()
        {
            foreach(var element in myQueue)
            {
                Console.WriteLine(element);
            }
        }

        public void getQueueCount()
        {
            Console.WriteLine($"This queue has {myQueue.Count} elements");
        }

        public void dequeueQueue()
        {
            Console.WriteLine($"Before dequeuing, the final object is {myQueue.Peek()}");

            myQueue.Dequeue();

            Console.WriteLine($"After dequeuing, the final object is {myQueue.Peek()}");
        }

        public void turnQueueToArray()
        {
            // I can change a stack into an array
            // If your stack was non-generic, like you didn't specify the <T> when creating iT
            //string[] myArr = (string[])myQueue.ToArray();

            // Toarray returns an array of object[] and should be cast to the appropriate type
            // If now, then you don't to cast
            string[] myArr = myQueue.ToArray();

            Console.Write("The elements in the stack : ");
            foreach (var word in myQueue)
            {
                Console.Write($"{word} ");
            }

            Console.WriteLine();

            Console.Write("The elements in the array : ");
            foreach (var word in myArr)
            {
                Console.Write($"{word} ");
            }

            Console.WriteLine();
        }

        public void copyQueue()
        {
            Console.WriteLine("Cloned the stack");
            Stack<string> secondStack = new Stack<string>(myQueue.ToArray());
        }

        public void checkIfValuesExists()
        {
            bool firstExists = myQueue.Contains("First");
            bool thirdExists = myQueue.Contains("Third");
            Console.WriteLine($"Does First exist : {(firstExists ? "Yes" : "No")}");
            Console.WriteLine($"Does Third exist : {(thirdExists ? "Yes" : "No")}");
        }
    }
}
