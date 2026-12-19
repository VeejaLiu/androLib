using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.UI;

namespace androLib.UI.GuideBook {
    [DebuggerDisplay("AM Snap Point - {Name} {Id}")]
    public class AM_SnapPoint {
        public string Name;
        private Vector2 _anchor;
        private Vector2 _offset;

        public int Id { get; private set; }

        public Vector2 Position { get; private set; }

        public AM_SnapPoint(string name, int id, Vector2 anchor, Vector2 offset) {
            Name = name;
            Id = id;
            _anchor = anchor;
            _offset = offset;
        }

        public void Calculate(AM_UIElement element) {
            CalculatedStyle dimensions = element.GetDimensions();
            Position = dimensions.Position() + _offset + _anchor * new Vector2(dimensions.Width, dimensions.Height);
        }

        public void ThisIsAHackThatChangesTheAM_SnapPointsInfo(Vector2 anchor, Vector2 offset, int id) {
            _anchor = anchor;
            _offset = offset;
            Id = id;
        }
    }
}