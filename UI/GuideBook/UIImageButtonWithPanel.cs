using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.Audio;
using Terraria.GameContent.UI.Elements;
using Terraria.ID;
using Terraria.UI;
using Terraria;

namespace androLib.UI.GuideBook {
	internal class UIImageButtonWithPanel : AM_UIPanel {
		private Asset<Texture2D> _texture;
		private float _visibilityActive = 1f;
		private float _visibilitySelected = 0.75f;
		private float _visibilityInactive = 0.25f;
		private Asset<Texture2D> _borderTexture;
		private Func<bool> _isSelected;
		private Vector2 imageSize;

		public UIImageButtonWithPanel(Asset<Texture2D> texture, Func<bool> isSelected) {
			_texture = texture;
			_isSelected = isSelected;
			Width.Set(GuideBookUIState.ImageButtonsSize, 0f);
			Height.Set(GuideBookUIState.ImageButtonsSize, 0f);
			CalculateImageSize();
		}
		private void CalculateImageSize() {
			float scaleX = GuideBookUIState.ImageButtonsSize * 0.75f / _texture.Width();
			float scaleY = GuideBookUIState.ImageButtonsSize * 0.75f / _texture.Height();
			float scale = Math.Min(scaleX, scaleY);
			imageSize = new Vector2(_texture.Width() * scale, _texture.Height() * scale);
		}
		public void SetHoverImage(Asset<Texture2D> texture) {
			_borderTexture = texture;
		}

		public void SetImage(Asset<Texture2D> texture) {
			_texture = texture;
			CalculateImageSize();
		}

		protected override void DrawSelf(SpriteBatch spriteBatch) {
			base.DrawSelf(spriteBatch);
			Vector2 dimensions = GetDimensions().Position();
			Rectangle iconPosition = new((int)dimensions.X + (int)(Width.Pixels / 2f - imageSize.X / 2f), (int)dimensions.Y + (int)(Height.Pixels / 2f - imageSize.Y / 2f), (int)imageSize.X, (int)imageSize.Y);
			float brightness = base.IsMouseHovering ? _visibilityActive : _isSelected() ? _visibilitySelected : _visibilityInactive;
			spriteBatch.Draw(_texture.Value, iconPosition, Color.White * brightness);
			//spriteBatch.Draw(_texture.Value, position, Color.White * (base.IsMouseHovering ? _visibilityActive : _isSelected() ? _visibilitySelected : _visibilityInactive));
			//if (_borderTexture != null && base.IsMouseHovering) spriteBatch.Draw(_borderTexture.Value, position, Color.White);
		}

		public override void MouseOver(AM_UIMouseEvent evt) {
			base.MouseOver(evt);
			SoundEngine.PlaySound(SoundID.MenuTick);
		}

		public override void MouseOut(AM_UIMouseEvent evt) {
			base.MouseOut(evt);
		}

		public void SetVisibility(float whenActive, float whenInactive) {
			_visibilityActive = MathHelper.Clamp(whenActive, 0f, 1f);
			_visibilityInactive = MathHelper.Clamp(whenInactive, 0f, 1f);
		}
	}
}