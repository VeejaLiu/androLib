using androLib.Common.Utility;
using androLib.Tiles;
using Microsoft.Xna.Framework;
using Mono.Cecil;
using Mono.Cecil.Cil;
using MonoMod.Cil;
using MonoMod.RuntimeDetour;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace androLib.Common.Globals {
    public class IsChestGlobalTile : GlobalTile {
        private static readonly HashSet<int> chestTiles = [];
        public static bool IsChestTile(int tileType) => chestTiles.Contains(tileType);
        private static bool TryGetEntityChest(int x, int y, out int chest) => AndroUtilityMethods.TryGetChest(AndroUtilityMethods.TilePositionToTileTopLeft(x, y), out chest);
        internal static void AddChestTile(int tileType) {
            if (TileID.Sets.BasicChest[tileType])
                throw new ArgumentException($"Tile type {tileType} has TileID.Sets.BasicChest marked true.  BasicChest must be false to use IsChestGlobalTile.");

            TileID.Sets.IsAContainer[tileType] = true;
            Main.tileContainer[tileType] = true;
            chestTiles.Add(tileType);
        }
        internal static void RegisterHooks(List<Hook> hooks) {
            hooks.Add(new(OnTileRightClickInfo, TileLoaderRightClickDetour));
            IL_TileDrawing.CacheSpecialDraws_Part2 += IL_TileDrawing_CacheSpecialDraws_Part2;
            On_WorldGen.PlaceChestDirect += On_WorldGen_PlaceChestDirect;
            On_Player.IsInInteractionRangeToMultiTileHitbox += On_Player_IsInInteractionRangeToMultiTileHitbox;
        }
        private delegate bool orig_TileLoaderRightClick(int i, int j);
        private delegate bool hook_TileLoaderRightClick(orig_TileLoaderRightClick orig, int i, int j);
        private static MethodInfo OnTileRightClickInfo = typeof(TileLoader).GetMethod("RightClick", BindingFlags.Public | BindingFlags.Static);
        private static bool TileLoaderRightClickDetour(orig_TileLoaderRightClick orig, int i, int j) {
            bool result = orig(i, j);
            result |= OnRightClick(i, j);
            return result;
        }
        private static bool OnRightClick(int i, int j) {
            Tile tile = Main.tile[i, j];
            int tileType = tile.TileType;
            if (!IsChestTile(tileType))
                return false;

            Point16 topLeft = AndroUtilityMethods.TilePositionToTileTopLeft(i, j);
            int x = topLeft.X;
            int y = topLeft.Y;

            Player player = Main.LocalPlayer;
            Main.mouseRightRelease = false;

            player.CloseSign();
            player.SetTalkNPC(-1);
            Main.npcChatCornerItem = 0;
            Main.npcChatText = "";
            if (Main.editChest) {
                SoundEngine.PlaySound(SoundID.MenuTick);
                Main.editChest = false;
                Main.npcChatText = string.Empty;
            }

            if (player.editedChestName) {
                NetMessage.SendData(MessageID.SyncPlayerChest, -1, -1, NetworkText.FromLiteral(Main.chest[player.chest].name), player.chest, 1f);
                player.editedChestName = false;
            }

            bool isLocked = Chest.IsLocked(x, y);
            if (Main.netMode == NetmodeID.MultiplayerClient && !isLocked) {
                if (x == player.chestX && y == player.chestY && player.chest != -1) {
                    player.chest = -1;
                    Recipe.FindRecipes();
                    SoundEngine.PlaySound(SoundID.MenuClose);
                }
                else {
                    NetMessage.SendData(MessageID.RequestChestOpen, -1, -1, null, x, y);
                    Main.stackSplit = 600;
                }
            }
            else {
                if (isLocked) {
                    //Chest for the AutoExtractors should never be locked.  Force it to unlock.
                    if (Chest.Unlock(x, y)) {
                        if (Main.netMode == NetmodeID.MultiplayerClient) {
                            NetMessage.SendData(MessageID.LockAndUnlock, -1, -1, null, player.whoAmI, 1f, x, y);
                        }
                    }
                }
                else {
                    if (AndroUtilityMethods.TryGetChest(topLeft, out int chestId)) {
                        Main.stackSplit = 600;
                        if (chestId == player.chest) {
                            player.chest = -1;
                            SoundEngine.PlaySound(SoundID.MenuClose);
                        }
                        else {
                            SoundEngine.PlaySound(player.chest < 0 ? SoundID.MenuOpen : SoundID.MenuTick);
                            player.OpenChest(x, y, chestId);
                        }

                        Recipe.FindRecipes();
                    }
                    else {
                        $"Failed to find chest at ({x}, {y})".LogSimple();
                    }
                }
            }

            Console.WriteLine($"player.chest: {player.chest}, player.chestX: {player.chestX}, player.chestY: {player.chestY}, chest pos: ({x}, {y})");

            return true;
        }
        private static void On_WorldGen_PlaceChestDirect(On_WorldGen.orig_PlaceChestDirect orig, int x, int y, ushort type, int style, int id) {
            if (IsChestTile(type)) {
                if (TileObject.CanPlace(x, y, type, style, 1, out TileObject objectData)) {
                    TileObject.Place(objectData);
                    Chest.CreateChest(objectData.xCoord, objectData.yCoord, id);
                }

                return;
            }

            orig(x, y, type, style, id);
        }
        private static void IL_TileDrawing_CacheSpecialDraws_Part2(ILContext il) {
            ILCursor c = new(il);

            //// if (TileID.Sets.BasicChest[drawData.typeCache])
            //IL_0000: ldsfld bool[] Terraria.ID.TileID / Sets::BasicChest
            //IL_0005: ldarg.3
            //IL_0006: ldfld uint16 Terraria.DataStructures.TileDrawInfo::typeCache
            //IL_000b: ldelem.u1
            //IL_000c: brfalse IL_013d

            FieldReference tileTypeRef = null;
            if (!c.TryGotoNext(MoveType.After,
                i => i.MatchLdsfld(out _),
                i => i.MatchLdarg3(),
                i => i.MatchLdfld(out tileTypeRef),
                i => i.MatchLdelemU1()
                )) {
                throw new Exception("Failed to find instructions for IL_TileDrawing_CacheSpecialDraws_Part2");
            }

            c.Emit(OpCodes.Ldarg_3);
            c.Emit(OpCodes.Ldfld, tileTypeRef);
            c.EmitDelegate((bool basicChest, int tileType) => {
                if (basicChest) {
                    if (IsChestTile(tileType))
                        return false;//TODO: Why is this needed?  What does it actually do?
                }

                return basicChest;
            });
        }
        private static bool On_Player_IsInInteractionRangeToMultiTileHitbox(On_Player.orig_IsInInteractionRangeToMultiTileHitbox orig, Player self, int chestPointX, int chestPointY) {
            int num = (int)(((double)self.position.X + (double)self.width * 0.5) / 16.0);
            int num2 = (int)(((double)self.position.Y + (double)self.height * 0.5) / 16.0);
            Rectangle r = Rectangle.Empty;
            Tile tile = Main.tile[chestPointX, chestPointY];
            if (tile.TileType == 463 || tile.TileType == 491)
                r = new Rectangle(chestPointX * 16 - 16, chestPointY * 16 - 32, 48, 64);

            if (TileID.Sets.BasicChest[tile.TileType] || tile.TileType == 97)
                r = new Rectangle(chestPointX * 16, chestPointY * 16, 32, 32);

            if (TileID.Sets.BasicDresser[tile.TileType])
                r = new Rectangle(chestPointX * 16, chestPointY * 16, 48, 32);

            if (tile.TileType == 29)
                r = new Rectangle(chestPointX * 16, chestPointY * 16, 32, 16);

            if (r == Rectangle.Empty) {
                TileObjectData tileData = TileObjectData.GetTileData(tile);
                if (tileData != null) {
                    r = new(chestPointX * 16, chestPointY * 16, tileData.Width * 16, tileData.Height * 16);
                }
            }

            r.Inflate(-1, -1);
            Point point = r.ClosestPointInRect(self.Center).ToTileCoordinates();
            chestPointX = point.X;
            chestPointY = point.Y;
            return num >= chestPointX - Player.tileRangeX && num <= chestPointX + Player.tileRangeX + 1 && num2 >= chestPointY - Player.tileRangeY && num2 <= chestPointY + Player.tileRangeY + 1;
        }
        public override bool CanKillTile(int i, int j, int type, ref bool blockDamaged) {
            if (!IsChestTile(Main.tile[i, j].TileType))
                return true;

            if (TryGetEntityChest(i, j, out int chestId)) {
                Chest chest = Main.chest[chestId];
                bool canDestroyChest = Chest.CanDestroyChest(chest.x, chest.y);
                return canDestroyChest;
            }

            return true;
        }
    }
}