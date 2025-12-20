using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.UI;

namespace androLib.UI.GuideBook {
	public class AutoSizingUIElement : UIElement, ISearchableUIElement {
		public IEnumerable<string> SearchStrings => Children.OfType<ISearchableUIElement>().Select(e => e.SearchStrings).SelectMany(s => s);
		public override void Recalculate() {
			base.Recalculate();
			Height.Pixels = Children.Max(e => e.Top.Pixels + e.Height.Pixels) + PaddingTop + PaddingBottom;
		}
		public float ElementPadding = 5f;
		public void Add(UIElement element, bool placeBelowOtherElements = true) {
			float y = Height.Pixels - PaddingBottom + ElementPadding;
			Height.Pixels = float.MaxValue;
			Append(element);
			if (placeBelowOtherElements)
				element.Top.Pixels = y;

			Height.Pixels = Children.Max(e => e.Top.Pixels + e.Height.Pixels) + PaddingTop + PaddingBottom;
		}
		public void Remove(UIElement element) {
			RemoveChild(element);
			Recalculate();
		}
		public void Clear() {
			RemoveAllChildren();
			Recalculate();
		}
		public AutoSizingUIElement() {
			Width.Percent = 1f;
		}
	}
}
