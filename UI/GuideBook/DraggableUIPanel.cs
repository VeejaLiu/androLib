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
	public class DraggableUIPanel : UIPanel {
		private Vector2 offset;
		public bool dragging { get; set; }
		public StyleDimension Right => new(Left.Pixels + Width.Pixels, Left.Percent + Width.Percent);
		public StyleDimension Bottom => new(Top.Pixels + Height.Pixels, Top.Percent + Height.Percent);
		public override void LeftMouseDown(UIMouseEvent evt) {
			base.LeftMouseDown(evt);

			foreach (UIElement child in Children.Where(c => c is not UIPanel)) {
				if (child.IsMouseHovering)
					return;
			}

			DragStart(evt);
		}

		public override void LeftMouseUp(UIMouseEvent evt) {
			if (!dragging)
				return;

			base.LeftMouseUp(evt);
			DragEnd(evt);
		}

		private void DragStart(UIMouseEvent evt) {
			offset = new Vector2(evt.MousePosition.X - Left.Pixels, evt.MousePosition.Y - Top.Pixels);
			dragging = true;
		}

		private void DragEnd(UIMouseEvent evt) {
			Vector2 endMousePosition = evt.MousePosition;
			dragging = false;

			Left.Set(endMousePosition.X - offset.X, 0f);
			Top.Set(endMousePosition.Y - offset.Y, 0f);

			Recalculate();
		}
		public override void LeftDoubleClick(UIMouseEvent evt) {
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
