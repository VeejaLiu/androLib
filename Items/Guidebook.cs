using androLib.Common.Utility;
using androLib.Localization;
using androLib.UI.GuideBook;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace androLib.Items {
	public class Guidebook : AndroModItem {
        public override bool IsLoadingEnabled(Mod mod) {
			return Debugger.IsAttached;//TODO: remove this when publishing.
        }
        public override List<WikiTypeID> WikiItemTypes => [];
        public override string Artist => "";
        public override string Designer => "andro951";

        protected override Action<ModItem, string, string> AddLocalizationTooltipFunc => LocalizationDataStaticMethods.AddLocalizationTooltip;
        public override string LocalizationTooltip =>
			"Right click while in your inventory to open.";
        public override void ModifyTooltips(List<TooltipLine> tooltips) {
            base.ModifyTooltips(tooltips);
			string text = "\nHas guides for:\n";
			foreach (GuideBookEntry entry in GuideBookUIState.AllGuideBookEntries) {
				text += $" -{entry.ModName.AddSpaces()}\n";
			}

			tooltips.Add(new(AndroMod.Instance, "ModsWithGuidbookEntries", text));
        }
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
		private bool receivedGuideBook = false;
		public static bool DisplayingGuideBook = false;
		private const string receivedGuideBookTag = "receivedGuideBook";
		private const string displayingGuideBookTag = "displayingGuideBook";
		private const string guideBookLeftTag = "guideBookLeft";
		private const string guideBookRightTag = "guideBookRight";
		public const float DefaultGuideBookUI_Left = 570f;
		public const float DefaultGuideBookUI_Top = 70f;
		public static float GuideBookUI_Left = DefaultGuideBookUI_Left;
		public static float GuideBookUI_Top = DefaultGuideBookUI_Top;
		public override void SaveData(TagCompound tag) {
			GuideBookSystem.TryUpdateGuideBookUIstatus();
			tag[receivedGuideBookTag] = receivedGuideBook;
			tag[guideBookLeftTag] = GuideBookUI_Left;
			tag[guideBookRightTag] = GuideBookUI_Top;
		}
		public override void LoadData(TagCompound tag) {
			receivedGuideBook = tag.GetBool(receivedGuideBookTag);
			if (tag.TryGet(guideBookLeftTag, out float left))
				GuideBookUI_Left = left;

			if (tag.TryGet(guideBookRightTag, out float top))
				GuideBookUI_Top = top;
		}
		public override void OnEnterWorld() {
			if (!receivedGuideBook) {
                Item guideBook = new(ModContent.ItemType<Guidebook>()) {
                    newAndShiny = true
                };

                guideBook = Player.GetItem(Player.whoAmI, guideBook, new());
				if (guideBook.IsAir || guideBook.stack <= 0)
					receivedGuideBook = true;
			}

			GuideBookSystem.OnEnterWorld();
		}
        public override void PostUpdate() {
            base.PostUpdate();
			if (!Main.playerInventory)
				DisplayingGuideBook = false;
        }
    }
	public class GuideBookShopNPC : GlobalNPC {
		public override void ModifyShop(NPCShop shop) {
			if (shop.NpcType == NPCID.Merchant) {
				shop.Add<Guidebook>();
			}
		}
	}
}
