using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.UI;

namespace androLib.UI.GuideBook {
    public class AM_UIScrollWheelEvent : AM_UIMouseEvent {
        public readonly int ScrollWheelValue;

        public AM_UIScrollWheelEvent(AM_UIElement target, Vector2 mousePosition, int scrollWheelValue)
            : base(target, mousePosition) {
            ScrollWheelValue = scrollWheelValue;
        }
    }
}