using androLib.Common.Utility;
using androLib.Localization;
using androLib.UI.GuideBook;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace androLib.Items {
	public class AndroLibGuideBook : AndroModItem {
		public override List<WikiTypeID> WikiItemTypes => [];
        public override string Artist => "";
        public override string Designer => "andro951";

        protected override Action<ModItem, string, string> AddLocalizationTooltipFunc => LocalizationDataStaticMethods.AddLocalizationTooltip;
		public override string LocalizationTooltip =>
			"Right click while in your inventory to open.";
        public override void SetDefaults() {
			Item.consumable = false;
			Item.maxStack = 1;
			Item.value = 0;
		}
		public override bool ConsumeItem(Player player) => false;
		public override bool CanRightClick() => true;
		public override void RightClick(Player player) {
			GuideBookPlayer.DisplayingGuideBook = !GuideBookPlayer.DisplayingGuideBook;
		}
    }
	public class GuideBookPlayer : ModPlayer {
		private bool recievedGuideBook = false;
		public static bool DisplayingGuideBook = false;
		private const string recievedGuideBookTag = "recievedGuideBook";
		private const string displayingGuideBookTag = "displayingGuideBook";
		private const string guideBookLeftTag = "guideBookLeft";
		private const string guideBookRightTag = "guideBookRight";
		public const float DefaultGuideBookUI_Left = 570f;
		public const float DefaultGuideBookUI_Top = 70f;
		public static float GuideBookUI_Left = DefaultGuideBookUI_Left;
		public static float GuideBookUI_Top = DefaultGuideBookUI_Top;
		public override void SaveData(TagCompound tag) {
			GuideBookSystem.TryUpdateGuideBookUIstatus();
			tag[recievedGuideBookTag] = recievedGuideBook;
			tag[displayingGuideBookTag] = DisplayingGuideBook;
			tag[guideBookLeftTag] = GuideBookUI_Left;
			tag[guideBookRightTag] = GuideBookUI_Top;
		}
		public override void LoadData(TagCompound tag) {
			recievedGuideBook = tag.GetBool(recievedGuideBookTag);
			DisplayingGuideBook = tag.GetBool(displayingGuideBookTag);
			if (tag.TryGet(guideBookLeftTag, out float left))
				GuideBookUI_Left = left;

			if (tag.TryGet(guideBookRightTag, out float top))
				GuideBookUI_Top = top;
		}
		public override void OnEnterWorld() {
			if (GuideBookSystem.GuideBookHasEntries && !recievedGuideBook) {
				Item guideBook = new(ModContent.ItemType<AndroLibGuideBook>());
				guideBook.newAndShiny = true;
				guideBook = Player.GetItem(Player.whoAmI, guideBook, new());
				if (guideBook.IsAir || guideBook.stack <= 0)
					recievedGuideBook = true;
			}

			GuideBookSystem.OnEnterWorld();
		}
	}
	public class GuideBookShopNPC : GlobalNPC {
		public override void ModifyShop(NPCShop shop) {
			if (shop.NpcType == NPCID.Merchant) {
				shop.Add<AndroLibGuideBook>();
			}
		}
	}
}
