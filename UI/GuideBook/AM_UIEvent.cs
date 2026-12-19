using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.UI;

namespace androLib.UI.GuideBook {
    public class AM_UIEvent {
        /// <summary>
        /// The element targeted by the mouse event. This is usually the element lowest in the UI hierarchy overlapping with mouse position unless <see cref="UIElement.IgnoresMouseInteraction"/> is true.
        /// </summary>
        public readonly AM_UIElement Target;

        public AM_UIEvent(AM_UIElement target) {
            Target = target;
        }
    }
}
