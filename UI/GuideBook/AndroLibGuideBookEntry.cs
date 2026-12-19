using androLib.Common.Utility;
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
	public class AndroLibGuideBookEntry : GuideBookEntry {
		public override string ModName => AndroMod.ModName;

		protected override List<GuideBookSection> sections => null;

		public override void CreateGuideBook(AM_UIPanel panel) {
            panel.SetPadding(GuideBookUIState.Padding);

            AddListAndScrollbar(panel, out AM_UIList list);

            if (GuideBookSystem.AllGuideBookEntries.Count <= 1) {
                list.Add(MakeText("YOU DON'T HAVE ANY MODS ENABLED THAT ADD GUIDEBOOK ENTRIES!"));
                string[] modsWithGuidebookEntries = [
                    AndroMod.engagedSkyblockModName,
                    AndroMod.terrariaAutomationsModName
                ];

                foreach (string modName in modsWithGuidebookEntries) {
                    var modNameText = MakeText($"{modName.AddSpaces()}");
                    modNameText.TextColor = new(1f, 0f, 0f);
                    list.Add(modNameText);
                }
            }
            else {
                list.Add(MakeTitle("Mods with guidebook entries:"));
                foreach (GuideBookEntry guideBookEntry in GuideBookUIState.AllGuideBookEntries) {
                    list.Add(MakeModLink(guideBookEntry.ModName));
                }
            }

            list.Add(MakeNewLine());
            list.Add(MakeTitle("How to navigate the Guidebook"));
			list.Add(MakeText("Select a mod using the buttons at the top."));
            list.Add(GetScreenshotImage("ModButtons"));
            list.Add(MakeNewLine());

            list.Add(MakeText("Select a section using the buttons under the mod buttons."));
            list.Add(MakeText("Sections are organized groups of topics."));
            list.Add(GetScreenshotImage("SectionButtons"));
            list.Add(MakeNewLine());

            list.Add(MakeText("Select a topic using the buttons on the left."));
            list.Add(GetScreenshotImage("TopicButtons"));
            list.Add(MakeNewLine());

            if (AndroMod.engagedSkyblockEnabled) {
                list.Add(MakeText("If you are just starting an Engaged Skyblock playthrough, try the Guided Walkthrough:"));
                list.Add(MakeLink("Engaged Skyblock Full Walkthrough", AndroMod.engagedSkyblockModName, "Full Walkthrough", "Introduction"));
            }
		}
        public static AM_UIImage GetScreenshotImage(string screenshotName) {
            Asset<Texture2D> asset = ModContent.Request<Texture2D>($"AndroLib/Content/GuideBook/Screenshots/{screenshotName}", AssetRequestMode.ImmediateLoad);
            AM_UIImage image = new(asset);
            return image;
        }
    }
}