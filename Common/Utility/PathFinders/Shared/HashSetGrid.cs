using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.DataStructures;

namespace androLib.Common.Utility {
    public class HashSetGrid : IEnumerable<Point16> {
        private readonly HashSet<Point16> grid = [];
        public int Count => grid.Count;
        public HashSetGrid() {

        }
        public bool Add(Point16 point) => grid.Add(point);
        public bool Add(int x, int y) => Add(new(x, y));
        public bool Contains(Point16 point) => grid.Contains(point);
        public bool Contains(int x, int y) => Contains(new(x, y));
        public bool Remove(Point16 point) => grid.Remove(point);
        public bool Remove(int x, int y) => Remove(new(x, y));
        public void GetRandomAndRemove(out Point16 point) {
            int i = Main.rand.Next(Count);
            foreach (Point16 p in grid) {
                if (i == 0) {
                    point = p;
                    if (!Remove(point))
                        throw new Exception("Failed to remove item from HashSetGrid after selecting it randomly.");

                    return;
                }

                i--;
            }

            throw new Exception("HashSetGrid is empty");
        }
        public void GetRandomAndRemove(out short x, out short y) {
            GetRandomAndRemove(out Point16 point);
            x = point.X; y = point.Y;
        }
        public IEnumerator<Point16> GetEnumerator() => grid.GetEnumerator();
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
        public bool IsEmpty() => grid.Count == 0;
        public bool Any() => grid.Count > 0;
        public void Clear() => grid.Clear();
    }
}