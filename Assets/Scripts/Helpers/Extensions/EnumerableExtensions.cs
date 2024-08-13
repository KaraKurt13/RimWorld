using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using UnityEngine;

namespace Assets.Scripts.Helpers
{
    public static class EnumerableExtensions
    {
        public static T Random<T>(this IList<T> @this)
        {
            var count = @this.Count;
            if (count == 0) return default;
            var index = UnityEngine.Random.Range(0, count);
            return @this[index];
        }

        public static IEnumerable<T> GetRandomElements<T>(this IList<T> @this, int count)
        {
            var copyList = new List<T>(@this);
            for (int i = 0; i < count; i++)
            {
                if (copyList.Count == 0) yield break;
                var element = copyList.Random();
                yield return element;
                copyList.Remove(element);
            }
        }

        public static KeyValuePair<TKey, TValue> Random<TKey, TValue>(this IDictionary<TKey, TValue> @this)
        {
            var count = @this.Count;
            if (count == 0) return default;
            var index = UnityEngine.Random.Range(0, count);
            using (var enumerator = @this.GetEnumerator())
            {
                for (int i = 0; i <= index; i++)
                {
                    enumerator.MoveNext();
                }
                return enumerator.Current;
            }
        }

        public static IList<T> Shuffle<T>(this IList<T> @this)
        {
            var count = @this.Count;
            var c = count;
            var arr = new int[count];
            var taken = new bool[count];
            for (int i = 0; i < count; i++)
            {
                var rand = UnityEngine.Random.Range(0, c--) + 1;
                var index = -1;
                while (rand > 0)
                {
                    if (!taken[++index])
                        rand--;
                }
                arr[i] = index;
                taken[index] = true;
            }
            var r = new T[count];
            for (int i = 0; i < count; i++)
                r[i] = @this[arr[i]];
            return r.ToList();
        }
    }
}