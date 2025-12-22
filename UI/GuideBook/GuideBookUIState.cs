using androLib.Common.Utility;
using androLib.Items;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.UI.Elements;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.UI;
using Terraria.UI;

namespace androLib.UI.GuideBook {
	public class GuideBookUIState : UIState {
		public DraggableUIPanel GuideBookPanel;
		Color DefaultColor = new(UICommon.MainPanelBackground.R, UICommon.MainPanelBackground.G, UICommon.MainPanelBackground.B, 245);
		public static IEnumerable<GuideBook> AllGuideBookEntries => GuideBookSystem.AllGuideBookEntries.Values;
		private static List<UIPanel> AllGuideBookPanels;
		private static int selectedGuideBookPanel = -1;
		private static UIPanel DisplayedPannel = null;
		private static bool canDragPanel = false;
		public const float MainPanelWidth = 980;
		public const float MainPanelHeight = 780;
		public const float Spacing = 5f;
		public const float ModIconHeight = 80f;
		public const float ImageButtonsSize = 40f;
		public static Action ReleaseSearchBar = null;
		public override void OnInitialize() {
			Elements.Clear();
            GuideBookPanel = new DraggableUIPanel();
			GuideBookPanel.SetPadding(0);
			SetPosition();
			GuideBookPanel.Width.Set(MainPanelWidth, 0f);
			GuideBookPanel.Height.Set(MainPanelHeight, 0f);
			CheckOffScreen();
			GuideBookPanel.BackgroundColor = DefaultColor;
			GuideBookPanel.OnLeftDoubleClick += (UIMouseEvent evt, UIElement listeningElement) => {
				GuideBookSystem.SetDefaultAlign();
				SetPosition();
				listeningElement.Recalculate();
			};

			Append(GuideBookPanel);

			//Close Button
			Asset<Texture2D> closeButtonTexture = ModContent.Request<Texture2D>($"{AndroMod.ModName}/UI/Sprites/CloseButton", AssetRequestMode.ImmediateLoad);
			Vector2 textureSize = closeButtonTexture.Size();
			CloseButton closeButton = new(closeButtonTexture, () => {
				GuideBookPlayer.DisplayingGuideBook = false;
			}, "Close");//TODO: localize
			CalculatedStyle parentDimentions = GuideBookPanel.GetInnerDimensions();
			closeButton.Left.Set(parentDimentions.Width - textureSize.X - Spacing, 0f);
			closeButton.Top.Set(Spacing, 0f);
			GuideBookPanel.Append(closeButton);

			AllGuideBookPanels = new();
			AddModButtons();

			selectedGuideBookPanel = 0;
			DisplayedPannel = AllGuideBookPanels[selectedGuideBookPanel];
			GuideBookPanel.Append(DisplayedPannel);
		}
		private void AddModButtons() {
			int buttonCount = 0;
			float nextLeft = Spacing;
			float panelYOffset = ModIconHeight + Spacing * 2f;
			float panelHeight = MainPanelHeight - panelYOffset;
			foreach (GuideBook guideBook in AllGuideBookEntries) {
				int index = AllGuideBookPanels.Count;
				ToggleUIImageButton modIconButton = new(guideBook.ModIcon, () => index == selectedGuideBookPanel);
				float height = guideBook.ModIcon.Height();
				modIconButton.Left.Pixels = nextLeft;
				modIconButton.Top.Pixels = Spacing;
				nextLeft += guideBook.ModIcon.Width() + Spacing;
				UIPanel panel = new();
				panel.Width.Set(MainPanelWidth, 0f);
				panel.Height.Set(panelHeight, 0f);
				panel.Top.Pixels = panelYOffset;
				panel.BackgroundColor = Color.Transparent;
				panel.SetPadding(0);
				guideBook.CreateGuideBook(panel);
                AllGuideBookPanels.Add(panel);

				modIconButton.OnLeftClick += (UIMouseEvent evt, UIElement listeningElement) => {
					if (selectedGuideBookPanel == index)
						return;

					GuideBookPanel.RemoveChild(DisplayedPannel);
					selectedGuideBookPanel = index;
					DisplayedPannel = AllGuideBookPanels[selectedGuideBookPanel];
					GuideBookPanel.Append(DisplayedPannel);
					SoundEngine.PlaySound(SoundID.MenuOpen);
				};
				modIconButton.OnDraw += (UIElement affectedElement) => {
                    if (affectedElement.IsMouseHovering) {
                        Main.hoverItemName = guideBook.ModName.AddSpaces();
                        Main.mouseText = true;
                    }
                };

                GuideBookPanel.Append(modIconButton);
				buttonCount++;
			}
		}
		public override void Update(GameTime gameTime) {
			base.Update(gameTime);
			canDragPanel = true;
		}
		private void SetPosition() {
			GuideBookPanel.Left.Set(GuideBookPlayer.GuideBookUI_Left, 0);
			GuideBookPanel.Top.Set(GuideBookPlayer.GuideBookUI_Top, 0);
			GuideBookPanel.Recalculate();
			//$"SetPosition; GuideBookPlayer.GuideBookUI_Left: {GuideBookPlayer.GuideBookUI_Left}, GuideBookPlayer.GuideBookUI_Top: {GuideBookPlayer.GuideBookUI_Top}, GuideBookPanel.Left: ({GuideBookPanel.Left.Pixels}, {GuideBookPanel.Left.Percent}), GuideBookPanel.Top: ({GuideBookPanel.Top.Pixels}, {GuideBookPanel.Top.Percent})".LogSimpleNT();
		}
		public void CheckOffScreen() {
			if (GuideBookPanel.Left.Pixels > Main.screenWidth - 5 || GuideBookPanel.Top.Pixels > Main.screenHeight - 5 || GuideBookPanel.Right.Pixels < 5 || GuideBookPanel.Bottom.Pixels < 5) {
				GuideBookSystem.SetDefaultAlign();
				SetPosition();
			}
		}
	}
}
