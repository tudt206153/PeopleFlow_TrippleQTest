using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Bonbongame.Ultils
{
    /// <summary>
    /// Provides utility methods for shuffling collections using Fisher-Yates algorithm.
    /// </summary>
    public class ShufferList
    {
        /// <summary>
        /// Randomly shuffles all elements in a list.
        /// </summary>
        /// <typeparam name="T">The type of elements in the list</typeparam>
        /// <param name="list">The list to be shuffled</param>
        public static void ShuffleList<T>(List<T> list)
        {
            for (int i = 0; i < list.Count; i++)
            {
                int randomIndex = Random.Range(i, list.Count);
                T temp = list[i];
                list[i] = list[randomIndex];
                list[randomIndex] = temp;
            }
        }

        /// <summary>
        /// Randomly shuffles all elements in an array.
        /// </summary>
        /// <typeparam name="T">The type of elements in the array</typeparam>
        /// <param name="list">The array to be shuffled</param>
        public static void ShuffleList<T>(T[] list)
        {
            for (int i = 0; i < list.Length; i++)
            {
                int randomIndex = Random.Range(i, list.Length);
                T temp = list[i];
                list[i] = list[randomIndex];
                list[randomIndex] = temp;
            }
        }

        /// <summary>
        /// Randomly shuffles elements in a list starting from the specified index to the end.
        /// </summary>
        /// <typeparam name="T">The type of elements in the list</typeparam>
        /// <param name="list">The list to be partially shuffled</param>
        /// <param name="index">The starting index for shuffling</param>
        public static void ShuffleList<T>(List<T> list, int index)
        {
            for (int i = index; i < list.Count; i++)
            {
                int randomIndex = Random.Range(i, list.Count);
                T temp = list[i];
                list[i] = list[randomIndex];
                list[randomIndex] = temp;
            }
        }

        /// <summary>
        /// Randomly shuffles elements in an array starting from the specified index to the end.
        /// </summary>
        /// <typeparam name="T">The type of elements in the array</typeparam>
        /// <param name="list">The array to be partially shuffled</param>
        /// <param name="index">The starting index for shuffling</param>
        public static void ShuffleList<T>(T[] list, int index)
        {
            for (int i = index; i < list.Length; i++)
            {
                int randomIndex = Random.Range(i, list.Length);
                T temp = list[i];
                list[i] = list[randomIndex];
                list[randomIndex] = temp;
            }
        }

        /// <summary>
        /// Randomly shuffles elements in a list within the specified range.
        /// </summary>
        /// <typeparam name="T">The type of elements in the list</typeparam>
        /// <param name="list">The list to be partially shuffled</param>
        /// <param name="indexStart">The starting index (inclusive) for shuffling</param>
        /// <param name="indexEnd">The ending index (exclusive) for shuffling</param>
        public static void ShuffleList<T>(List<T> list, int indexStart, int indexEnd)
        {
            for (int i = indexStart; i < indexEnd; i++)
            {
                int randomIndex = Random.Range(i, indexEnd);
                T temp = list[i];
                list[i] = list[randomIndex];
                list[randomIndex] = temp;
            }
        }

        /// <summary>
        /// Randomly shuffles elements in an array within the specified range.
        /// </summary>
        /// <typeparam name="T">The type of elements in the array</typeparam>
        /// <param name="list">The array to be partially shuffled</param>
        /// <param name="indexStart">The starting index (inclusive) for shuffling</param>
        /// <param name="indexEnd">The ending index (exclusive) for shuffling</param>
        public static void ShuffleList<T>(T[] list, int indexStart, int indexEnd)
        {
            for (int i = indexStart; i < indexEnd; i++)
            {
                int randomIndex = Random.Range(i, indexEnd);
                T temp = list[i];
                list[i] = list[randomIndex];
                list[randomIndex] = temp;
            }
        }

        /// <summary>
        /// Randomly shuffles a list of lists.
        /// </summary>
        /// <typeparam name="T">The type of elements in the inner lists</typeparam>
        /// <param name="list">The list of lists to be shuffled</param>
        public static void ShuffleListOfList<T>(List<List<T>> list)
        {
            for (int i = 0; i < list.Count; i++)
            {
                int randomIndex = Random.Range(i, list.Count);
                List<T> temp = list[i];
                list[i] = list[randomIndex];
                list[randomIndex] = temp;
            }
        }
        /// <summary>
        /// Randomly shuffles a list of lists starting from the specified index to the end.
        /// </summary>
        /// <typeparam name="T">The type of elements in the inner lists</typeparam>
        /// <param name="list">The list of lists to be partially shuffled</param>
        /// <param name="index">The starting index for shuffling</param>
        public static void ShuffleListOfList<T>(List<List<T>> list, int index)
        {
            for (int i = index; i < list.Count; i++)
            {
                int randomIndex = Random.Range(i, list.Count);
                List<T> temp = list[i];
                list[i] = list[randomIndex];
                list[randomIndex] = temp;
            }
        }
        /// <summary>
        /// Randomly shuffles a list of lists starting from the specified index to the end.
        /// </summary>
        /// <typeparam name="T">The type of elements in the inner lists</typeparam>
        /// <param name="list">The list of lists to be partially shuffled</param>
        /// <param name="indexStart">The starting index (inclusive) for shuffling</param>
        /// <param name="indexEnd">The ending index (exclusive) for shuffling</param>
        public static void ShuffleListOfList<T>(List<List<T>> list, int indexStart, int indexEnd)
        {
            for (int i = indexStart; i < indexEnd; i++)
            {
                int randomIndex = Random.Range(i, indexEnd);
                List<T> temp = list[i];
                list[i] = list[randomIndex];
                list[randomIndex] = temp;
            }
        }
    }
}
