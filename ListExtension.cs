// using System.Collections.Generic;
// using System;

// public static class ListExtension
// {
//     public static void Shuffle<T>(this IList<T> list, Random random )
//     {
//         for (int i = list.Count-1; i > 0; i--)
//         {
//             int j = random.Next(i+1);
//             (list[j], list[i]) = (list[j], list[i]);
//         }
//     }
// }