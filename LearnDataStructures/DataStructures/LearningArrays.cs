using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearnDataStructures.DataStructures
{
    internal class LearningArrays
    {

        // The way in which we declare arrays
        // type[] name_of_array;
        string[] players;

        // To insert values in it, we can use array-literal with values separated by comma
        string[] playerNames = { "Bougrine", "Ould-chikh" };

        // Or just specify the length of the array
        string[] cars = new string[4];

        // Or specify the length and the element
        int[] arr2 = new int[4] { 1, 6, 2,5 };

        // Or we can specify the element and it will deduct the length of the array
        string[] arr3 = new string[] { "Bamba", "Kiki", "Sterling" };

        public void accessArrayElement()
        {
            Console.WriteLine(playerNames[0]);
        }

        public void changeArrayElement()
        {
            playerNames[0] = "Bougrine new";
            accessArrayElement();
        }

        public void getArrayLength()
        {
            Console.WriteLine($"This array has {playerNames.Length} members");
        }

        public void loopThroughArray()
        {

            // We can either loop using the for loop with an index
            for (int i = 0; i < playerNames.Length; i++)
            {
                Console.WriteLine(playerNames[i]);
            }

            // Or we can use a foreach loop
            foreach(var playerName in playerNames)
            {
                Console.WriteLine(playerName);
            }
        }

        public void showElementsOfElementsFormated()
        {
            foreach(var player in playerNames)
            {
                Console.WriteLine(string.Join(",", playerNames));
            }
        }

        public void sortArray()
        {
            // Sort the player names array
            Array.Sort(playerNames);
        }

        public void getMinMaxSum()
        {
            // Get the min of an array either int or string or float
            Console.WriteLine($"The min in the players names : {playerNames.Min()}");

            // Get the max of an array
            Console.WriteLine($"The max in the players names : {playerNames.Max()}");

            // Get the sum of the numbers in the int array
            Console.WriteLine($"The sum of the values in the int array : {arr2.Sum()}");
        }

        public void getIndexOfElement()
        {
            int index = Array.IndexOf(playerNames,"Ould-chikh");
            if(index == -1)
            {
                Console.WriteLine("Could not find the index of Bougrine");
                return;
            }

            Console.WriteLine($"The index of the player Ould-chikh is {index} ");

        }
    }
}
