using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.DataStructures;

namespace androLib.Common.Utility {
    public class DictionaryGrid<T> : IEnumerable<(Point16 point, T value)> {
        private readonly Dictionary<Point16, T> grid = [];
        public int Count => grid.Count;
        public DictionaryGrid() {

        }
        public void Add(Point16 point, T value) => grid.Add(point, value);
        public void Add(int x, int y, T value) => Add(new(x, y), value);
        public bool TryAdd(Point16 point, T value) => grid.TryAdd(point, value);
        public bool TryAdd(int x, int y, T value) => TryAdd(new(x, y), value);
        public void Set(Point16 point, T value) => grid[point] = value;
        public void Set(int x, int y, T value) => Set(new(x, y), value);
        public bool TryGetValue(Point16 point, out T value) => grid.TryGetValue(point, out value);
        public bool TryGetValue(int x, int y, out T value) => TryGetValue(new(x, y), out value);
        public bool Contains(Point16 point) => grid.ContainsKey(point);
        public bool Contains(int x, int y) => Contains(new(x, y));
        public bool TryRemove(Point16 point) => grid.Remove(point);
        public bool TryRemove(int x, int y) => TryRemove(new(x, y));
        public void GetRandomAndRemove(out Point16 point, out T value) {
            int i = Main.rand.Next(Count);
            foreach (KeyValuePair<Point16, T> p in grid) {
                if (i == 0) {
                    point = p.Key;
                    value = p.Value;
                    grid.Remove(point);
                    return;
                }

                i--;
            }

            throw new Exception("DictionaryGrid is empty");
        }
        public void GetRandomAndRemove(out short x, out short y, out T value) {
            GetRandomAndRemove(out Point16 point, out value);
            x = point.X;
            y = point.Y;
        }
        public IEnumerable<Point16> Keys => grid.Keys;
        public IEnumerable<T> Values => grid.Values;
        public IEnumerator<(Point16 point, T value)> GetEnumerator() {
            foreach (KeyValuePair<Point16, T> p in grid) {
                yield return (p.Key, p.Value);
            }
        }
        IEnumerator IEnumerable.GetEnumerator() {
            return GetEnumerator();
        }

        public bool IsEmpty() => grid.Count == 0;
        public bool Any() => grid.Count > 0;
        public void Clear() {
            grid.Clear();
        }
    }
}