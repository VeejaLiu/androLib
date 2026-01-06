using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;

namespace androLib.Common.Utility {
    public class HashSetGrid<T> : IEnumerable<(int x, int y)> {
        private readonly Dictionary<int, HashSet<int>> grid = [];
        public int Count { get; private set; } = 0;
        public HashSetGrid() {

        }
        public bool Add(int x, int y) {
            if (!grid.TryGetValue(x, out HashSet<int> ySet)) {
                ySet = [];
                grid.Add(x, ySet);
            }

            if (ySet.Add(y)) {
                Count++;
                return true;
            }

            return false;
        }
        public bool Contains(int x, int y) => grid.TryGetValue(x, out HashSet<int> ySet) && ySet.Contains(y);
        public bool Remove(int x, int y) {
            if (grid.TryGetValue(x, out HashSet<int> ySet)) {
                if (ySet.Remove(y)) {
                    if (ySet.Count == 0)
                        grid.Remove(x);

                    Count--;

                    return true;
                }
            }

            return false;
        }
        public void GetRandomAndRemove(out int x, out int y) {
            int i = Main.rand.Next(Count);
            foreach (KeyValuePair<int, HashSet<int>> p in grid) {
                foreach (int p2 in p.Value) {
                    if (i == 0) {
                        x = p.Key;
                        y = p2;
                        if (!Remove(x, y))
                            throw new Exception("Failed to remove item from HashSetGrid after selecting it randomly.");

                        return;
                    }

                    i--;
                }
            }

            throw new Exception("DictionaryGrid is empty");
        }
        public IEnumerator<(int x, int y)> GetEnumerator() {
            foreach (KeyValuePair<int, HashSet<int>> p in grid) {
                foreach (int p2 in p.Value) {
                    yield return (p.Key, p2);
                }
            }
        }
        IEnumerator IEnumerable.GetEnumerator() {
            return GetEnumerator();
        }

        public bool IsEmpty() => grid.Count == 0;

        public bool Any() => grid.Count > 0;
        public void Clear() {
            grid.Clear();
            Count = 0;
        }
    }
}