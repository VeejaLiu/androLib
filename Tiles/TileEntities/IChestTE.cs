using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.ID;
using Terraria;
using Microsoft.Xna.Framework;
using androLib.Common.Utility;
using Terraria.ModLoader;
using System.Runtime.CompilerServices;
using Terraria.DataStructures;

namespace androLib.Tiles.TileEntities {
    public interface IChestTE {
        private static readonly List<Func<Item, Point16, bool>> tryStoreFunctions = [];
        public static void RegisterTryStoreFunc(Func<Item, Point16, bool> func) {
            tryStoreFunctions.Add(func);
        }
        public static bool HasTryStoreFuncs => tryStoreFunctions.Count > 0;
        public bool TryGetMyChest(out int chestNum) => TryGetMyChest((ModTileEntity)this, out chestNum);
        internal static bool TryGetMyChest(ModTileEntity te, out int chestNum) => AndroUtilityMethods.TryGetChest(te.Position.X, te.Position.Y, out chestNum);
        public bool TryStoreFuncs(Item item) => TryStoreFuncs(item, (ModTileEntity)this);
        private static bool TryStoreFuncs(Item item, ModTileEntity te) {
            foreach (Func<Item, Point16, bool> func in tryStoreFunctions) {
                if (func(item, te.Position)) {
                    return true;
                }
            }

            return false;
        }
        /// <returns>true if the item was stored.  false if it was spawned.</returns>
        public bool StoreOrSpawnItem(Item item, out int itemIndex) => StoreOrSpawnItem(item, (ModTileEntity)this, out itemIndex);
        /// <returns>true if the item was stored.  false if it was spawned.</returns>
        public bool StoreOrSpawnItem(Item item) => StoreOrSpawnItem(item, (ModTileEntity)this, out _);
        /// <returns>true if the item was stored.  false if it was spawned.</returns>
        private static bool StoreOrSpawnItem(Item item, ModTileEntity te, out int itemIndex) {
            if (TryStoreFuncs(item, te)) {
                itemIndex = -1;
                return true;
            }

            return DepositOrSpawnItem(item, te, out itemIndex);
        }
        public bool TryStoreItem(Item item) => TryStoreItem(item, (ModTileEntity)this);
        private static bool TryStoreItem(Item item, ModTileEntity te) {
            if (TryStoreFuncs(item, te))
                return true;

            return TryDepositItem(item, te);
        }
        public bool TryDepositItem(Item item) => TryDepositItem(item, (ModTileEntity)this);
        private static bool TryDepositItem(Item item, ModTileEntity te) {
            if (!TryGetMyChest(te, out int chestNum)) {
                $"Failed to find chest for {te} at ({te.Position})".LogSimple();
                return false;
            }

            if (Main.netMode == NetmodeID.SinglePlayer || Chest.UsingChest(chestNum) == -1) {
                Item[] inv = Main.chest[chestNum]?.item;
                if (inv == null) {
                    $"Chest inventory was null: chestNum: {chestNum}".LogSimple();
                    return false;
                }

                return inv.Deposit(item, out _);
            }

            return false;
        }
        public void SpawnItem(Item item, out int itemIndex) => SpawnItem(item, (ModTileEntity)this, out itemIndex);
        public void SpawnItem(Item item) => SpawnItem(item, (ModTileEntity)this, out _);
        private static void SpawnItem(Item item, ModTileEntity te, out int itemIndex) {
            for (int i = 0; i < Main.maxItems; i++) {
                Item worldItem = Main.item[i];
                if (!worldItem.active)
                    continue;

                if (ReferenceEquals(item, worldItem)) {
                    if (Debugger.IsAttached)
                        $"This item already exists in the world: {item} ({i})".LogSimple();

                    itemIndex = i;
                    return;
                }
            }

            Vector2 extractorWordCoordinates = te.Position.ToWorldCoordinates();
            itemIndex = Item.NewItem(null, (int)extractorWordCoordinates.X, (int)extractorWordCoordinates.Y, 1, 1, item.type, item.stack, noBroadcast: false, -1);

            if (Main.netMode == NetmodeID.MultiplayerClient) {
                NetMessage.SendData(MessageID.SyncItem, -1, -1, null, itemIndex, 1f);
            }

            item.TurnToAir();

            return;
        }
        /// <returns>true if the item was stored.  false if it was spawned.</returns>
        public bool DepositOrSpawnItem(Item item, out int itemIndex) => DepositOrSpawnItem(item, (ModTileEntity)this, out itemIndex);
        /// <returns>true if the item was stored.  false if it was spawned.</returns>
        public bool DepositOrSpawnItem(Item item) => DepositOrSpawnItem(item, (ModTileEntity)this, out _);
        /// <returns>true if the item was stored.  false if it was spawned.</returns>
        public static bool DepositOrSpawnItem(Item item, ModTileEntity te, out int itemIndex) {
            if (TryDepositItem(item, te)) {
                itemIndex = -1;
                return true;
            }

            SpawnItem(item, te, out itemIndex);
            return true;
        }
        internal void ChestTEOnKill() {
            if (this is not ModTileEntity te)
                throw new InvalidOperationException("IChestTE can only be implemented by ModTileEntity classes.");

            if (!TryGetMyChest(out int chestNum)) {
                $"ChestTileEntity.OnKill() Failed to find chest for the entity at {te.Position}".LogSimple();
                return;
            }

            int x = te.Position.X;
            int y = te.Position.Y;
            if (!Chest.DestroyChest(x, y)) {
                Item[] items = Main.chest[chestNum]?.item;
                if (items == null) {
                    $"ChestTileEntity.OnKill() Main.chest[{chestNum}]?.item was null".LogSimple();
                }
                else {
                    EntitySource_TileBreak source = new(x, y, "Breaking ChestTileEntity");
                    for (int k = 0; k < items.Length; k++) {
                        Item item = items[k];
                        Item.NewItem(source, x * 16, y * 16, 1, 1, item.type, item.stack, noBroadcast: false, -1);
                        item.TurnToAir();
                    }
                }

                Chest.DestroyChestDirect(x, y, chestNum);
            }
        }
        internal void OnPlaceInWorld(int x, int y, int type) {
            int chestNum = Chest.AfterPlacement_Hook(x, y, type);
            if (chestNum == -1)
                $"Failed to find an empty chest at ({x}, {y}) for TE: {this}".LogSimple();
        }
    }
}