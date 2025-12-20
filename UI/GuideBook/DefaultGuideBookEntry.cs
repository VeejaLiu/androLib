using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.GameContent.UI.Elements;
using Terraria.ModLoader;

namespace androLib.UI.GuideBook {
	public class DefaultGuideBookEntry : GuideBook {
		public override string ModName => AndroMod.ModName;

		protected override List<(Asset<Texture2D> asset, List<(Asset<Texture2D> asset, Action<UIPanel> func)> topics)> sections => null;

		public override void CreateGuideBook(UIPanel panel) {
			UIText uIText = new UIText("This is a guide book for mods created using AndroLib.\nIf you are seeing this page, it means you have no mods that use this guide book.");
			uIText.Left.Pixels = 5;
			uIText.Top.Pixels = 5;
			panel.Append(uIText);
		}
	}
}
