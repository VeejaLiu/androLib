using Humanizer;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.GameContent.UI.Elements;
using Terraria.UI;
using Terraria;
using androLib.Common.Utility;
using Terraria.GameInput;

namespace androLib.UI.GuideBook {
	public class DraggableUIPanel : AM_UIPanel {
		private Vector2 offset;
		public bool dragging { get; set; }
		public StyleDimension Right => new(Left.Pixels + Width.Pixels, Left.Percent + Width.Percent);
		public StyleDimension Bottom => new(Top.Pixels + Height.Pixels, Top.Percent + Height.Percent);
		public override void LeftMouseDown(AM_UIMouseEvent evt) {
			base.LeftMouseDown(evt);

			if (HoveringNonUIPanelChild(this))
				return;

			foreach (AM_UIElement child in Children) {
				if (child.IsMouseHovering) {
					if (child is AM_UIPanel uiPanel) {
						if (child.HasAnyLeftEvents())
							return;
					}
					else {
						return;
					}
				}
			}

			DragStart(evt);
		}
        private static bool HoveringNonUIPanelChild(AM_UIPanel p) {
            foreach (AM_UIElement child in p.Children) {
                if (child.IsMouseHovering) {
                    if (child is AM_UIPanel uiPanel) {
                        if (child.HasAnyLeftEvents())
                            return true;

                        if (HoveringNonUIPanelChild(uiPanel))
                            return true;
                    }
                    else {
                        return true;
                    }
                }
            }

            return false;
        }
        public override void LeftMouseUp(AM_UIMouseEvent evt) {
			if (!dragging)
				return;

			base.LeftMouseUp(evt);
			DragEnd(evt);
		}

		private void DragStart(AM_UIMouseEvent evt) {
			offset = new Vector2(evt.MousePosition.X - Left.Pixels, evt.MousePosition.Y - Top.Pixels);
			dragging = true;
		}

		private void DragEnd(AM_UIMouseEvent evt) {
			Vector2 endMousePosition = evt.MousePosition;
			dragging = false;

			Left.Set(endMousePosition.X - offset.X, 0f);
			Top.Set(endMousePosition.Y - offset.Y, 0f);

			Recalculate();
		}
		public override void LeftDoubleClick(AM_UIMouseEvent evt) {
			if (dragging)
				DragEnd(evt);

			base.LeftDoubleClick(evt);
		}

		public override void Update(GameTime gameTime) {
			base.Update(gameTime);

			if (IsMouseHovering)
				PlayerInput.LockVanillaMouseScroll("AndroLib/DraggableUIPanel");

			if (ContainsPoint(Main.MouseScreen)) {
				Main.LocalPlayer.mouseInterface = true;
			}

			if (!Main.mouseLeft) {
				dragging = false;
			}

			if (dragging) {
				Left.Set(Main.mouseX - offset.X, 0f);
				Top.Set(Main.mouseY - offset.Y, 0f);

				Recalculate();
			}

			//var parentSpace = Parent.GetDimensions().ToRectangle();
			//if (!GetDimensions().ToRectangle().Intersects(parentSpace)) {
			//	Left.Pixels = Terraria.Utils.Clamp(Left.Pixels, 0, parentSpace.Right - Width.Pixels);
			//	Top.Pixels = Terraria.Utils.Clamp(Top.Pixels, 0, parentSpace.Bottom - Height.Pixels);

			//	Recalculate();
			//}
		}
	}
}
