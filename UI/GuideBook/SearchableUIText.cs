using androLib.Common.Utility;
using Microsoft.Xna.Framework;
using ReLogic.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Terraria;
using Terraria.GameContent;
using Terraria.GameContent.UI.Elements;
using Terraria.UI;
using Terraria.UI.Chat;

namespace androLib.UI.GuideBook {
	public class SearchableUIText : AM_UIText, ISearchableUIElement {
		public SearchableUIText(string text, float maxWidth, float textScale = 1, bool large = false) : base(text, textScale, large) {
			DynamicSpriteFont dynamicSpriteFont = (large ? FontAssets.DeathText.Value : FontAssets.MouseText.Value);
			if (large) {
                Height.Pixels = 72 * textScale * 0.65f;
				MarginTop = textScale * 10f;
            }
			else {
                Vector2 vector = ChatManager.GetStringSize(dynamicSpriteFont, text, new Vector2(1));
                Height.Pixels = vector.Y;
                if (vector.X > maxWidth) {
                    Width.Pixels = maxWidth;
                    WrappedTextBottomPadding = 0f;
                    IsWrapped = true;
                }
            }
		}

        public override void Recalculate() {
			CalculatedStyle parentDimensions = ((Parent == null) ? UserInterface.ActiveInstance.GetDimensions() : Parent.GetInnerDimensions());
			if (Parent != null && Parent is UIList)
				parentDimensions.Height = float.MaxValue;

			CalculatedStyle _outerDimensions;
			CalculatedStyle calculatedStyle = (_outerDimensions = GetDimensionsBasedOnParentDimensions(parentDimensions));
			calculatedStyle.X += MarginLeft;
			calculatedStyle.Y += MarginTop;
			calculatedStyle.Width -= MarginLeft + MarginRight;
			calculatedStyle.Height -= MarginTop + MarginBottom;
			CalculatedStyle _dimensions = calculatedStyle;
			calculatedStyle.X += PaddingLeft;
			calculatedStyle.Y += PaddingTop;
			calculatedStyle.Width -= PaddingLeft + PaddingRight;
			calculatedStyle.Height -= PaddingTop + PaddingBottom;
			CalculatedStyle _innerDimensions = calculatedStyle;
			base.Recalculate();
			RecalculateChildren();
		}
		private CalculatedStyle GetDimensionsBasedOnParentDimensions(CalculatedStyle parentDimensions) {
			CalculatedStyle result = default(CalculatedStyle);
			result.X = Left.GetValue(parentDimensions.Width) + parentDimensions.X;
			result.Y = Top.GetValue(parentDimensions.Height) + parentDimensions.Y;
			float value = MinWidth.GetValue(parentDimensions.Width);
			float value2 = MaxWidth.GetValue(parentDimensions.Width);
			float value3 = MinHeight.GetValue(parentDimensions.Height);
			float value4 = MaxHeight.GetValue(parentDimensions.Height);
			result.Width = MathHelper.Clamp(Width.GetValue(parentDimensions.Width), value, value2);
			result.Height = MathHelper.Clamp(Height.GetValue(parentDimensions.Height), value3, value4);
			result.Width += MarginLeft + MarginRight;
			result.Height += MarginTop + MarginBottom;
			result.X += parentDimensions.Width * HAlign - result.Width * HAlign;
			result.Y += parentDimensions.Height * VAlign - result.Height * VAlign;
			return result;
		}

		public IEnumerable<string> SearchStrings => new List<string>() { Text };
	}
}