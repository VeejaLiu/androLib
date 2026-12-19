using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.UI;

namespace androLib.UI.GuideBook {
    public class AM_UIState : AM_UIElement {
        public AM_UIState() {
            Width.Precent = 1f;
            Height.Precent = 1f;
            Recalculate();
        }
    }
}
