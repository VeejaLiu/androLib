using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.UI;

namespace androLib.UI.GuideBook {
    public class AM_UIMouseEvent : AM_UIEvent {
        public readonly Vector2 MousePosition;

        public AM_UIMouseEvent(AM_UIElement target, Vector2 mousePosition)
            : base(target) {
            MousePosition = mousePosition;
        }
    }
}
