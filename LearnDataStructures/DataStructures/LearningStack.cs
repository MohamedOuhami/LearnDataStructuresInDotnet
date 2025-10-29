using System;
using System.Collections;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearnDataStructures.DataStructures
{
    internal class LearningStack
    {
        // To create a new stack, we simply declare, and then start pushing values to IT
        Stack<string> myStack = new Stack<string>();

        public void pushNewItems()
        {
            myStack.Push("Hello");
            myStack.Push("Raja");
        }

        public void getLengthOfStack()
        {
            Console.WriteLine($"The length of the stack is {myStack.Count}");
        }

        public void getValuesInStack()
        {
            foreach (var obj in myStack)
            {
                Console.WriteLine(obj);
            }
        }

        public void popElements()
        {
            // We can pop elements from the stack
            myStack.Pop();

            Console.WriteLine($"We can then peek on what is the next element to pop : {myStack.Peek()}");
        }

        public void turnStackToArray()
        {
            // I can change a stack into an array
            // If your stack was non-generic, like you didn't specify the <T> when creating iT
            //string[] myArr = (string[])myStack.ToArray();

            // Toarray returns an array of object[] and should be cast to the appropriate type
            // If now, then you don't to cast
            string[] myArr = myStack.ToArray();

            Console.Write("The elements in the stack : ");
            foreach(var word in myStack)
            {
                Console.Write($"{word} ");
            }

            Console.WriteLine();

            Console.Write("The elements in the array : ");
            foreach(var word in myArr)
            {
                Console.Write($"{word} ");
            }

            Console.WriteLine();
        }

        public void copyStack()
        {
            Console.WriteLine("Cloned the stack");
            Stack<string> secondStack = new Stack<string>(myStack.ToArray());
        }

        public void checkIfValuesExists()
        {
            bool rajaExists = myStack.Contains("Raja");
            bool helloExists = myStack.Contains("Hello");
            Console.WriteLine($"Does Raja exist : {(rajaExists ? "Yes" : "No")}");
            Console.WriteLine($"Does Raja exist : {(helloExists ? "Yes" : "No")}");
        }
    }
}
