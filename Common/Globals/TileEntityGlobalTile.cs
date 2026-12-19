using androLib.Common.Utility;
using androLib.Tiles;
using androLib.Tiles.TileEntities;
using MonoMod.RuntimeDetour;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace androLib.Common.Globals {
    /// <summary>
    /// Used for creating and managing Tile Entities on any tile (Modded or Vanilla)
    /// </summary>
    public class TileEntityGlobalTile : GlobalTile {
        internal static void PostSetupContent() {
            foreach (AM_TileEntity amEntity in ModContent.GetContent<AM_TileEntity>()) {
                foreach (int tileType in amEntity.TileTypesToBePlacedOn) {
                    RegisterTE(tileType, amEntity);
                }
            }

            chestTileToItemType = ContentSamples.ItemsByType.Where(kvp => kvp.Value.createTile != -1 && TryGetTE(kvp.Value.createTile, out ModTileEntity entity) && entity is IChestTE).ToDictionary(kvp => kvp.Value.createTile, kvp => kvp.Key);
        }
        private static Dictionary<int, ModTileEntity> tileEntities = [];
        private static Dictionary<int, int> chestTileToItemType = null;
        public static bool HasTEGetter(int tileType) => tileEntities.ContainsKey(tileType);
        private static void RegisterTE(int tileType, ModTileEntity tileEntity) {
            if (tileEntities.TryGetValue(tileType, out ModTileEntity existingEntity))
                throw new Exception($"There is already a modTileEntity registered for tileType: {tileType}, {existingEntity}");

            tileEntities[tileType] = tileEntity;

            if (tileEntity is IWiredTE && tileEntity is not IFunctionalTE)
                throw new Exception($"{tileEntity} inherits from IWiredTE, but does not inherit from IFunctionalTE.  It must inherit from IFunctionalTE to work as intended.");

            if (tileEntity is IRunsContinuously) {
                if (tileEntity is not IFunctionalTE)
                    throw new Exception($"{tileEntity} inherits from IRunsContinuously, but does not inherit from IFunctionalTE.  It must inherit from IFunctionalTE to work as intended.");
            }

            if (tileEntity is IFunctionalTE) {
                if (tileEntity is not IWiredTE && tileEntity is not IRunsContinuously)
                    throw new Exception($"{tileEntity} inherits from IFunctionalTE, but does not inherit from IWiredTE or IRunsContinuously.  It must inherit from one of those to work as intended.");
            }

            if (tileEntity is IChestIndicators && tileEntity is not IChestTE)
                throw new Exception($"{tileEntity} inherits from IChestIndicators, but does not inherit from IChestTE.  It must inherit from IChestTE to work as intended.");

            if (tileEntity is IFunctionalTE functionalTE) {
                GlobalFunctionalTile.AddFunctionalTile(tileType, functionalTE);
            }

            if (tileEntity is IChestTE) {
                IsChestGlobalTile.AddChestTile(tileType);
                if (tileEntity is IChestIndicators chestIndicators) {
                    chestIndicators.Register(tileType);
                }
            }
        }
        public static void RegisterTE<T>(int tileType) where T : ModTileEntity {
            ModTileEntity tileEntity = ModContent.GetInstance<T>();
            if (tileEntity is AM_TileEntity)
                throw new Exception("AM_TileEntities are automatically registered.  Do not call RegisterTE() for AM_TileEntities.");

            RegisterTE(tileType, tileEntity);
        }
        public static bool TryGetTE<T>(int tileType, out T entity) where T : ModTileEntity {
            if (!tileEntities.TryGetValue(tileType, out ModTileEntity modTileEntity)) {
                entity = null;
                return false;
            }

            if (modTileEntity is T tEntity) {
                entity = tEntity;
                return true;
            }
            else {
                entity = null;
                return false;
            }
        }
        internal static void RegisterHooks(List<Hook> hooks) {
            hooks.Add(new(OnTileKillTileInfo, TileLoaderKillTileDetour));
            On_Player.TileInteractionsUse += On_Player_TileInteractionsUse;
        }
        private delegate void orig_TileLoaderKillTile(int i, int j, int type, ref bool fail, ref bool effectOnly, ref bool noItem);
        private delegate void hook_TileLoaderKillTile(orig_TileLoaderKillTile orig, int i, int j, int type, ref bool fail, ref bool effectOnly, ref bool noItem);
        private static MethodInfo OnTileKillTileInfo = typeof(TileLoader).GetMethod("KillTile", BindingFlags.Public | BindingFlags.Static);
        private static void TileLoaderKillTileDetour(orig_TileLoaderKillTile orig, int i, int j, int type, ref bool fail, ref bool effectOnly, ref bool noItem) {
            orig(i, j, type, ref fail, ref effectOnly, ref noItem);
            if (!fail && !effectOnly) {
                OnKillTile(i, j);
            }
        }
        private static void On_Player_TileInteractionsUse(On_Player.orig_TileInteractionsUse orig, Player self, int x, int y) {
            if (self.tileInteractAttempted) {
                Tile tile = Main.tile[x, y];
                int tileType = tile.TileType;
                if (HasTEGetter(tileType)) {
                    self.tileInteractAttempted = false;

                    orig(self, x, y);

                    self.tileInteractAttempted = true;
                    if (self.controlUseTile && self.releaseUseTile && !self.tileInteractionHappened && self.tileInteractAttempted) {
                        if (TileLoader.RightClick(x, y))
                            self.tileInteractionHappened = true;
                    }

                    return;
                }
            }

            orig(self, x, y);
        }
        private static void OnKillTile(int x, int y) {
            Tile tile = Main.tile[x, y];
            if (!tileEntities.TryGetValue(tile.TileType, out ModTileEntity entity))
                return;

            Point16 topLeft = AndroUtilityMethods.TilePositionToTileTopLeft(x, y);
            if (topLeft.X != x || topLeft.Y != y)
                return;

            entity.Kill(x, y);
        }
        public override void PlaceInWorld(int x, int y, int type, Item item) {
            if (!tileEntities.TryGetValue(type, out ModTileEntity entity))
                return;

            Point16 topLeft = AndroUtilityMethods.TileOriginToMultiTileTopLeft(x, y, type);
            if (Main.netMode == NetmodeID.MultiplayerClient) {
                NetMessage.SendData(MessageID.TileEntityPlacement, number: x, number2: y, number3: entity.Type);//TODO: Check if these should be (x, y) or (topLeft.X, topLeft.Y)
            }
            else {
                entity.Place(topLeft.X, topLeft.Y);
            }

            if (entity is AM_TileEntity amEntity)
                amEntity.OnPlaceInWorld(x, y, type, item);
        }
        public override void MouseOver(int i, int j, int type) {
            if (!chestTileToItemType.TryGetValue(type, out int itemType))
                return;

            Player player = Main.LocalPlayer;
            player.cursorItemIconID = itemType;
            player.cursorItemIconEnabled = true;
        }
    }
}