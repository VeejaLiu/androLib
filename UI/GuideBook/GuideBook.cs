using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent.Creative;
using Terraria.GameContent.UI.Elements;
using Terraria.GameContent.UI.States;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.UI;
using Terraria.UI;

namespace androLib.UI.GuideBook {
	public abstract class GuideBook : ILoadable {
		public abstract string ModName { get; }
		public Asset<Texture2D> ModIcon => ModContent.Request<Texture2D>($"{ModName}/icon", AssetRequestMode.ImmediateLoad);
		protected static UIPanel sectionsPanel;
		protected static UIPanel topicsPanel;
		protected static UIPanel displayedTopicPanel;
		public virtual void CreateGuideBook(UIPanel panel) => DefaultGuideBookSetuip(panel);
		public void DefaultGuideBookSetuip(UIPanel panel) {
			sectionsPanel = panel;

			AddSearchBar();

			AddSectionButtons();

			DisplaySection(0);


		}

		#region Search Bar

		protected UIPanel _searchBoxPanel;
		protected UISearchBar _searchBar;
		public bool _didClickSearchBar;
		protected string _searchString;
		protected void AddSearchBar() {
			_didClickSearchBar = false;

			GuideBookUIState.ReleaseSearchBar += () => {
				if (_searchBar.IsWritingText && !_searchBoxPanel.IsMouseHovering)
					_searchBar.ToggleTakingText();
			};

			UIElement searchArea = new UIElement();
			searchArea.Height.Set(24f, 0f);
			searchArea.Width.Set(180f, 0f);
			searchArea.Left.Set(sectionsPanel.Width.Pixels - searchArea.Width.Pixels - GuideBookUIState.Spacing, 0f);
			searchArea.Top.Set(2f, 0f);

			searchArea.SetPadding(0f);
			sectionsPanel.Append(searchArea);

			UIImageButton uIImageButton = new UIImageButton(Main.Assets.Request<Texture2D>("Images/UI/Bestiary/Button_Search")) {
				VAlign = 0.5f,
				HAlign = 0f
			};

			uIImageButton.OnLeftClick += Click_SearchArea;
			uIImageButton.SetHoverImage(Main.Assets.Request<Texture2D>("Images/UI/Bestiary/Button_Search_Border"));
			uIImageButton.SetVisibility(1f, 1f);
			uIImageButton.SetSnapPoint("CreativeInfinitesSearch", 0);
			searchArea.Append(uIImageButton);
			UIPanel uIPanel = (_searchBoxPanel = new UIPanel {
				Width = new StyleDimension(0f - uIImageButton.Width.Pixels - 3f, 1f),
				Height = new StyleDimension(0f, 1f),
				VAlign = 0.5f,
				HAlign = 1f
			});

			uIPanel.BackgroundColor = new Color(35, 40, 83);
			uIPanel.BorderColor = new Color(35, 40, 83);
			uIPanel.SetPadding(0f);
			searchArea.Append(uIPanel);
			UISearchBar uISearchBar = (_searchBar = new UISearchBar(LocalizedText.Empty, 0.8f) {
				Width = new StyleDimension(0f, 1f),
				Height = new StyleDimension(0f, 1f),
				HAlign = 0f,
				VAlign = 0.5f,
				Left = new StyleDimension(0f, 0f),
				IgnoresMouseInteraction = true
			});

			uIPanel.OnLeftClick += Click_SearchArea;
			uISearchBar.OnContentsChanged += OnSearchContentsChanged;
			uIPanel.Append(uISearchBar);
			uISearchBar.OnStartTakingInput += OnStartTakingInput;
			uISearchBar.OnEndTakingInput += OnEndTakingInput;
			uISearchBar.OnNeedingVirtualKeyboard += OpenVirtualKeyboardWhenNeeded;
			uISearchBar.OnCanceledTakingInput += OnCanceledInput;
			UIImageButton uIImageButton2 = new UIImageButton(Main.Assets.Request<Texture2D>("Images/UI/SearchCancel")) {
				HAlign = 1f,
				VAlign = 0.5f,
				Left = new StyleDimension(-2f, 0f)
			};

			uIImageButton2.OnMouseOver += searchCancelButton_OnMouseOver;
			uIImageButton2.OnLeftClick += searchCancelButton_OnClick;
			uIPanel.Append(uIImageButton2);

			_searchBar.SetContents(null, forced: true);
		}

		protected void Click_SearchArea(UIMouseEvent evt, UIElement listeningElement) {
			if (evt.Target.Parent != _searchBoxPanel) {
				_searchBar.ToggleTakingText();
				_didClickSearchBar = true;
			}
		}
		protected void OnSearchContentsChanged(string contents) {
			_searchString = contents;
			UpdateContents();
		}
		protected void UpdateContents() {
			//TODO: 
		}
		protected void OnStartTakingInput() {
			_searchBoxPanel.BorderColor = Main.OurFavoriteColor;
		}
		protected void OnEndTakingInput() {
			_searchBoxPanel.BorderColor = new Color(35, 40, 83);
		}
		protected void OpenVirtualKeyboardWhenNeeded() {
			int maxInputLength = 40;
			UIVirtualKeyboard uIVirtualKeyboard = new UIVirtualKeyboard(Language.GetText("UI.PlayerNameSlot").Value, _searchString, OnFinishedSettingName, GoBackHere, 3, allowEmpty: true);
			uIVirtualKeyboard.SetMaxInputLength(maxInputLength);
			uIVirtualKeyboard.CustomEscapeAttempt = EscapeVirtualKeyboard;
			IngameFancyUI.OpenUIState(uIVirtualKeyboard);
		}
		protected void OnCanceledInput() {
			Main.LocalPlayer.ToggleInv();//TODO: change this
		}
		protected void searchCancelButton_OnMouseOver(UIMouseEvent evt, UIElement listeningElement) {
			SoundEngine.PlaySound(SoundID.MenuTick);
		}
		protected void searchCancelButton_OnClick(UIMouseEvent evt, UIElement listeningElement) {
			if (_searchBar.HasContents) {
				_searchBar.SetContents(null, forced: true);
				SoundEngine.PlaySound(SoundID.MenuTick);
			}
			else {
				SoundEngine.PlaySound(SoundID.MenuTick);
			}
		}
		protected bool EscapeVirtualKeyboard() {
			IngameFancyUI.Close();
			Main.playerInventory = true;
			if (_searchBar.IsWritingText)
				_searchBar.ToggleTakingText();

			Main.CreativeMenu.ToggleMenu();
			return true;
		}
		protected void OnFinishedSettingName(string name) {
			string contents = name.Trim();
			_searchBar.SetContents(contents);
			GoBackHere();
		}
		protected void GoBackHere() {
			IngameFancyUI.Close();
			Main.CreativeMenu.ToggleMenu();
			_searchBar.ToggleTakingText();
			Main.CreativeMenu.GamepadMoveToSearchButtonHack = true;
		}

		#endregion

		#region Section Buttons

		protected static int selectedSection = -1;
		protected static int selectedTopic = -1;
		protected abstract List<(Asset<Texture2D> asset, List<(Asset<Texture2D> asset, Action<UIPanel> func)> topics)> sections { get; }
		protected void AddSectionButtons() {
			float nextLeft = GuideBookUIState.Spacing;
			for (int i = 0; i < sections.Count; i++) {
				(Asset<Texture2D> asset, List<(Asset<Texture2D> asset, Action<UIPanel> func)> topics) section = sections[i];
				int index = i;
				UIImageButtonWithPanel uIImageButtonWithPanel = new(section.asset, () => index == selectedSection);
				uIImageButtonWithPanel.Left.Set(nextLeft, 0f);
				uIImageButtonWithPanel.Top.Set(GuideBookUIState.Spacing, 0f);
				nextLeft += GuideBookUIState.ImageButtonsSize + GuideBookUIState.Spacing;
				uIImageButtonWithPanel.OnLeftClick += (evt, uiElement) => {
					if (selectedSection == index)
						return;

					DisplaySection(index);
					SoundEngine.PlaySound(SoundID.MenuTick);
				};

				sectionsPanel.Append(uIImageButtonWithPanel);
			}
		}
		protected void DisplaySection(int i) {
			topicsPanel?.RemoveAllChildren();
			topicsPanel = new();
			topicsPanel.Width.Set(GuideBookUIState.MainPanelWidth, 0f);
			float imageButtonsSpace = GuideBookUIState.ImageButtonsSize + GuideBookUIState.Spacing * 2f;
			topicsPanel.Height.Set(sectionsPanel.Height.Pixels - imageButtonsSpace, 0f);
			topicsPanel.Top.Set(imageButtonsSpace, 0f);
			topicsPanel.BackgroundColor = Color.Transparent;
			topicsPanel.Left.Set(0f, 0f);
			topicsPanel.SetPadding(0);
			sectionsPanel.Append(topicsPanel);

			selectedSection = i;
			AddTopicButtons();

			DisplayTopic(0);
		}
		protected void AddTopicButtons() {
			float nextTop = GuideBookUIState.Spacing;
			for (int i = 0; i < sections[selectedSection].topics.Count; i++) {
				(Asset<Texture2D> asset, Action<UIPanel> func) topic = sections[selectedSection].topics[i];
				int index = i;
				UIImageButtonWithPanel uIImageButtonWithPanel = new(topic.asset, () => index == selectedTopic);
				uIImageButtonWithPanel.Left.Set(GuideBookUIState.Spacing, 0f);
				uIImageButtonWithPanel.Top.Set(nextTop, 0f);
				nextTop += GuideBookUIState.ImageButtonsSize + GuideBookUIState.Spacing;
				uIImageButtonWithPanel.OnLeftClick += (evt, uiElement) => {
					if (selectedTopic == index)
						return;

					DisplayTopic(index);
					SoundEngine.PlaySound(SoundID.MenuTick);
				};

				topicsPanel.Append(uIImageButtonWithPanel);
			}
		}
		protected void DisplayTopic(int i) {
			displayedTopicPanel?.RemoveAllChildren();
			displayedTopicPanel = new();
			displayedTopicPanel.Height.Set(topicsPanel.Height.Pixels, 0f);
			float imageButtonsSpace = GuideBookUIState.ImageButtonsSize + GuideBookUIState.Spacing * 2f;
			displayedTopicPanel.Width.Set(topicsPanel.Width.Pixels - imageButtonsSpace, 0f);
			displayedTopicPanel.Left.Set(imageButtonsSpace, 0f);
			displayedTopicPanel.BackgroundColor = Color.Transparent;
			displayedTopicPanel.SetPadding(5f);
			displayedTopicPanel.PaddingBottom = 2f;
			sectionsPanel.Append(displayedTopicPanel);

			selectedTopic = i;
			sections[selectedSection].topics[selectedTopic].func(displayedTopicPanel);
			topicsPanel.Append(displayedTopicPanel);
		}

		#endregion

		public virtual void Load(Mod mod) {
			
		}

		public virtual void Unload() {
			
		}
	}
}
