using androLib.Common.Utility;
using androLib.Items;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.Audio;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.UI;

namespace androLib.UI.GuideBook {
	[Autoload(Side = ModSide.Client)]
	public class GuideBookSystem : ModSystem {
		private static UserInterface GuidebookUserInterface;
		internal static GuideBookUIState GuideBookUI;
		public static void ShowUI() {
			GuidebookUserInterface?.SetState(GuideBookUI);
			SoundEngine.PlaySound(SoundID.MenuOpen);
			if (Debugger.IsAttached) {
                GuideBookUI.OnInitialize();
            }
        }
		public static void HideUI() {
			GuidebookUserInterface?.SetState(null);
			SoundEngine.PlaySound(SoundID.MenuClose);
		}
		public static bool UIisOpen => GuidebookUserInterface?.CurrentState != null;
		public static void OnEnterWorld() {
			GuidebookUserInterface = new();
			GuideBookUI = new();
		}
		public static SortedDictionary<string, GuideBook> AllGuideBookEntries;
		public static bool GuideBookHasEntries = false;
		public override void PostSetupRecipes() {
			IEnumerable<GuideBook> guideBooks = ModContent.GetContent<GuideBook>();
			if (guideBooks.Count() > 1) {
				guideBooks = guideBooks.Where(g => g.ModName != AndroMod.ModName);
				GuideBookHasEntries = true;
			}

			AllGuideBookEntries = new(guideBooks.ToDictionary(g => g.ModName));
		}
		public static void TryUpdateGuideBookUIstatus() {
			if (GuideBookUI?.GuideBookPanel == null) {
				SetDefaultAlign();
			}
			else {
				GuideBookPlayer.GuideBookUI_Left = GuideBookUI.GuideBookPanel.Left.Pixels;
				GuideBookPlayer.GuideBookUI_Top = GuideBookUI.GuideBookPanel.Top.Pixels;
			}
		}
		public static void SetDefaultAlign() {
			GuideBookPlayer.GuideBookUI_Left = GuideBookPlayer.DefaultGuideBookUI_Left;
			GuideBookPlayer.GuideBookUI_Top = GuideBookPlayer.DefaultGuideBookUI_Top;
		}
		public override void UpdateUI(GameTime gameTime) {
			if (GuideBookPlayer.DisplayingGuideBook && Main.playerInventory) {
				if (!UIisOpen) {
					ShowUI();
				}

				GuidebookUserInterface?.Update(gameTime);
			}
			else {
				if (UIisOpen) {
					HideUI();
				}
			}
		}
		public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers) {
			int mouseTextIndex = layers.FindIndex(layer => layer.Name.Equals("Vanilla: Mouse Text"));
			if (mouseTextIndex != -1) {
				layers.Insert(mouseTextIndex, new LegacyGameInterfaceLayer(
					"AndroMod: AndroModGuideBook",
					delegate {
						if (GuidebookUserInterface?.CurrentState != null)
							GuidebookUserInterface.Draw(Main.spriteBatch, new GameTime());

						return true;
					},
					InterfaceScaleType.UI)
				);
			}
		}
		public override void PreUpdateEntities() {
			if (Main.mouseLeft && Main.mouseLeftRelease || Main.mouseRight && Main.mouseRightRelease)
				GuideBookUIState.ReleaseSearchBar?.Invoke();
		}
	}

	public static class GuideBookStaticMethods {
		public static Vector2 ToVector2(this CalculatedStyle style) => new(style.X, style.Y);
	}
}
