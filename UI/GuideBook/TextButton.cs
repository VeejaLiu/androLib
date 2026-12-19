using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.Audio;
using Terraria.ID;

namespace androLib.UI.GuideBook {
    public class TextButton : SearchableUIText {
        public Color BaseTextColor {
            get => baseTextColor;
            set {
                baseTextColor = value;
                if (!IsMouseHovering)
                    TextColor = baseTextColor;
            }
        }
        private Color baseTextColor = new(255, 92, 58);
        public Color HoverTextColor {
            get => hoverTextColor;
            set {
                hoverTextColor = value;
                if (IsMouseHovering)
                    TextColor = hoverTextColor;
            }
        }
        private Color hoverTextColor = new(255, 138, 87);
        public TextButton(string text, float maxWidth, MouseEvent onClick, float textScale = 1, bool large = false) : base(text, maxWidth, textScale, large) {
            TextColor = BaseTextColor;
            OnLeftClick += onClick;
        }
        public override void MouseOver(AM_UIMouseEvent evt) {
            base.MouseOver(evt);
            SoundEngine.PlaySound(SoundID.MenuTick);
            TextColor = HoverTextColor;
        }
        public override void MouseOut(AM_UIMouseEvent evt) {
            base.MouseOut(evt);
            TextColor = BaseTextColor;
        }
        public override void LeftClick(AM_UIMouseEvent evt) {
            base.LeftClick(evt);
            SoundEngine.PlaySound(SoundID.MenuTick);
        }
    }
}