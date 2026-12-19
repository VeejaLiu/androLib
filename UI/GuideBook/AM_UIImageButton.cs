using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.Audio;
using Terraria.UI;
using Terraria;
using Terraria.ID;

namespace androLib.UI.GuideBook {
    public class AM_UIImageButton : AM_UIElement {
        private Asset<Texture2D> _texture;
        private float _visibilityActive = 1f;
        private float _visibilityInactive = 0.4f;
        private Asset<Texture2D> _borderTexture;

        public AM_UIImageButton(Asset<Texture2D> texture) {
            _texture = texture;
            Width.Set(_texture.Width(), 0f);
            Height.Set(_texture.Height(), 0f);
        }

        public void SetHoverImage(Asset<Texture2D> texture) {
            _borderTexture = texture;
        }

        public void SetImage(Asset<Texture2D> texture) {
            _texture = texture;
            Width.Set(_texture.Width(), 0f);
            Height.Set(_texture.Height(), 0f);
        }

        protected override void DrawSelf(SpriteBatch spriteBatch) {
            CalculatedStyle dimensions = GetDimensions();
            spriteBatch.Draw(_texture.Value, dimensions.Position(), Color.White * (base.IsMouseHovering ? _visibilityActive : _visibilityInactive));
            if (_borderTexture != null && base.IsMouseHovering)
                spriteBatch.Draw(_borderTexture.Value, dimensions.Position(), Color.White);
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
