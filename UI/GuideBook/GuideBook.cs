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
using Terraria.GameContent;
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
		protected UIPanel sectionsPanel;
		protected UIPanel topicsPanel;
		protected UIPanel displayedTopicPanel;
		public virtual void CreateGuideBook(UIPanel panel) => DefaultGuideBookSetup(panel);
		public void DefaultGuideBookSetup(UIPanel panel) {
			sectionsPanel = panel;

			//AddSearchBar();//TODO:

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
		protected abstract List<GuideBookSection> sections { get; }
		protected void AddSectionButtons() {
			float nextLeft = GuideBookUIState.Spacing;
			for (int i = 0; i < sections.Count; i++) {
                GuideBookSection section = sections[i];
				int index = i;
				UIImageButtonWithPanel uIImageButtonWithPanel = new(section.Icon, () => index == selectedSection);
				uIImageButtonWithPanel.Left.Set(nextLeft, 0f);
				uIImageButtonWithPanel.Top.Set(GuideBookUIState.Spacing, 0f);
				nextLeft += GuideBookUIState.ImageButtonsSize + GuideBookUIState.Spacing;
				uIImageButtonWithPanel.OnLeftClick += (evt, uiElement) => {
					if (selectedSection == index)
						return;

					DisplaySection(index);
					SoundEngine.PlaySound(SoundID.MenuTick);
				};
                uIImageButtonWithPanel.OnDraw += (UIElement affectedElement) => {
                    if (affectedElement.IsMouseHovering) {
                        Main.hoverItemName = section.Name;
                        Main.mouseText = true;
                    }
                };

                sectionsPanel.Append(uIImageButtonWithPanel);
			}
		}
        protected bool DisplaySection(int i) {
            if (i < 0 || i >= sections.Count)
                return false;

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

			return DisplayTopic(0);
		}
        protected bool DisplaySection(string section) {
			for (int i = 0; i < sections.Count; i++) {
				if (sections[i].Name == section) {
					return DisplaySection(i);
				}
			}

			return false;
		}

        protected void AddTopicButtons() {
			float nextTop = GuideBookUIState.Spacing;
			for (int i = 0; i < sections[selectedSection].Topics.Count; i++) {
				GuideBookTopic topic = sections[selectedSection].Topics[i];
				int index = i;
				UIImageButtonWithPanel uIImageButtonWithPanel = new(topic.Icon, () => index == selectedTopic);
				uIImageButtonWithPanel.Left.Set(GuideBookUIState.Spacing, 0f);
				uIImageButtonWithPanel.Top.Set(nextTop, 0f);
				nextTop += GuideBookUIState.ImageButtonsSize + GuideBookUIState.Spacing;
				uIImageButtonWithPanel.OnLeftClick += (evt, uiElement) => {
					if (selectedTopic == index)
						return;

					DisplayTopic(index);
					SoundEngine.PlaySound(SoundID.MenuTick);
				};
                uIImageButtonWithPanel.OnDraw += (UIElement affectedElement) => {
                    if (affectedElement.IsMouseHovering) {
                        Main.hoverItemName = topic.Name;
                        Main.mouseText = true;
                    }
                };

                topicsPanel.Append(uIImageButtonWithPanel);
			}
		}
		protected bool DisplayTopic(int i) {
			if (selectedSection < 0 || selectedSection >= sections.Count)
				return false;

			List<GuideBookTopic> topics = sections[selectedSection].Topics;
			if (i < 0 || i >= topics.Count)
				return false;

			displayedTopicPanel?.RemoveAllChildren();
			displayedTopicPanel = new();
			displayedTopicPanel.Height.Set(topicsPanel.Height.Pixels, 0f);
			float imageButtonsSpace = GuideBookUIState.ImageButtonsSize + GuideBookUIState.Spacing * 2f;
			displayedTopicPanel.Width.Set(topicsPanel.Width.Pixels - imageButtonsSpace - 24, 0f);
			displayedTopicPanel.Left.Set(imageButtonsSpace, 0f);
			displayedTopicPanel.BackgroundColor = Color.Transparent;
			displayedTopicPanel.SetPadding(5f);
			displayedTopicPanel.PaddingBottom = 2f;
			sectionsPanel.Append(displayedTopicPanel);

			selectedTopic = i;
			topics[selectedTopic].SetupTopicPanel(displayedTopicPanel);
			topicsPanel.Append(displayedTopicPanel);

			return true;
		}
        protected bool DisplayTopic(string topic) {
			List<GuideBookTopic> topics = sections[selectedSection].Topics;
			for (int i = 0; i < topics.Count; i++) {
				if (topics[i].Name == topic) {
					return DisplayTopic(i);
                }
			}

			return false;
        }
		protected bool DisplayTopic(string section, string topic) {
            for (int i = 0; i < sections.Count; i++) {
				GuideBookSection gbs = sections[i];
                if (gbs.Name == section) {
                    for (int j = 0; j < gbs.Topics.Count; j++) {
						GuideBookTopic gbt = gbs.Topics[j];
						if (gbt.Name == topic) {
							return DisplaySection(i) && DisplayTopic(j);
						}
					}

					return false;
                }
            }

            return false;
        }

        #endregion

        public virtual void Load(Mod mod) {
			
		}

		public virtual void Unload() {
			
		}

        protected void AddListAndScrollbar(UIPanel topicPanel, out AM_UIList list) {
            list = new();
            list.Width.Set(0f, 1f);
            list.Height.Set(0f, 1f);
            list.ListPadding = 5f;
            list.ManualSortMethod = (List<UIElement> elements) => { };
            list.FilterMethod = (UIElement el) => {
                if (_searchString == null || _searchString == "")
                    return true;

                if (el is ISearchableUIElement searchableElement) {
                    foreach (string txt in searchableElement.SearchStrings) {
                        if (txt.Contains(_searchString)) {
                            return true;
                        }
                    }

                    return false;
                }

                return true;
            };
            topicPanel.Append(list);

            UIScrollbar _scrollbar = new UIScrollbar();
            _scrollbar.SetView(100f, 1000f);
            _scrollbar.Height.Set(0f, 0.98f);
            _scrollbar.HAlign = 1.03f;
            _scrollbar.VAlign = 0.51f;
            list.SetScrollbar(_scrollbar);
            topicPanel.Append(_scrollbar);
        }
        protected static Asset<Texture2D> GetVanillaItemTexture(int itemID) {
            Main.instance.LoadItem(itemID);
            return TextureAssets.Item[itemID];
        }
        protected static Asset<Texture2D> GetModItemTexture(int itemID) {
            return ModContent.Request<Texture2D>(
                ItemLoader.GetItem(itemID).Texture
            );
        }
        protected static SearchableUIText MakeTitle(string title) => new SearchableUIText(title, 1f, true);
        protected static SearchableUIText MakeText(string text) => new SearchableUIText(text);
        protected static SearchableUIText MakeTextButton(string text, Action<UIMouseEvent, UIElement> onClick) {
            SearchableUIText panel = new(text);
            panel.OnLeftClick += (me, e) => onClick(me, e);
            panel.TextColor = new(255, 92, 58);
            return panel;
        }
        protected static UIText MakeNewLine() => new UIText("");
    }
	public class GuideBookSection {
		public Asset<Texture2D> Icon;
		public string Name;
		public List<GuideBookTopic> Topics;
        public GuideBookSection(string name, Asset<Texture2D> icon, List<GuideBookTopic>? topics = null) {
			Name = name;
			Icon = icon;
			Topics = topics ?? [];
        }
		public void AddTopic(GuideBookTopic topic) {
            Topics.Add(topic);
        }
    }
	public class GuideBookTopic {
		public Asset<Texture2D> Icon;
		public string Name;

		public Action<UIPanel> SetupTopicPanel;
		public GuideBookTopic(string name, Asset<Texture2D> icon, Action<UIPanel> setupTopicPanel) {
			Name = name;
            Icon = icon;
            SetupTopicPanel = setupTopicPanel;
        }
	}
}
