using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.Audio;
using Terraria.GameContent.UI.Elements;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.UI;
using Terraria;
using Microsoft.Xna.Framework;

namespace androLib.UI.GuideBook {
	public class CloseButton : AM_UIImageButton {
		private string _hoverText;
		private Vector2 _offset;
		private Asset<Texture2D> _icon;
		private Action _closeUI;

		public CloseButton(Asset<Texture2D> texture, Action closeUI, string hoverText = "") : base(texture) {
			_icon = texture;
			_hoverText = hoverText;
			_closeUI = closeUI;
		}
		//public override void Recalculate() {
		//	CalculatedStyle parentDimentions = Parent.GetInnerDimensions();
		//	Vector2 textureSize = _icon.Size();
		//	Left.Set(parentDimentions.Width - textureSize.X - _offset.X, 0f);
		//	Top.Set(_offset.Y, 0f);

		//	base.Recalculate();
		//}
		public override void MouseOver(AM_UIMouseEvent evt) {
			if (_hoverText != null) {
				Main.hoverItemName = _hoverText;
			}

			base.MouseOver(evt);
		}

		public override void Draw(SpriteBatch spriteBatch) => spriteBatch.Draw(_icon.Value, GetDimensions().ToVector2(), IsMouseHovering ? Color.White : Color.Gray);

		public override void LeftClick(AM_UIMouseEvent evt) {
			base.LeftClick(evt);
			_closeUI();
		}
	}
}
