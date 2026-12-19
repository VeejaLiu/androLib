using androLib.Common.Globals;
using androLib.Tiles.TileEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace androLib.Tiles.TileEntities {
    public abstract class ItemTraderTE : ExtractorBaseTE, IItemTrader {
        public abstract ItemTrader ItemTrader { get; }
        internal static void ItemTraderTEStaticLoad() {
            On_Player.TryGettingItemTraderFromBlock += On_Player_TryGettingItemTraderFromBlock;
        }
        internal static void ItemTraderTEPostSetupContent() {
            foreach (AM_TileEntity entity in ModContent.GetContent<AM_TileEntity>()) {
                if (entity is not IItemTrader trader)
                    continue;

                AddItemTrader(entity.TileTypesToBePlacedOn, trader.ItemTrader);
            }
        }
        private static void AddItemTrader(IEnumerable<int> tileTypes, ItemTrader itemTrader) {
            foreach (int tileType in tileTypes) {
                AddItemTrader(tileType, itemTrader);
            }
        }
        private static void AddItemTrader(int tileType, ItemTrader itemTrader) {
            if (itemTraders.ContainsKey(tileType))
                throw new Exception($"An ItemTrader is already registered for tile type {tileType}.");

            itemTraders[tileType] = itemTrader;
        }
        private static readonly Dictionary<int, ItemTrader> itemTraders = [];
        private static ItemTrader On_Player_TryGettingItemTraderFromBlock(On_Player.orig_TryGettingItemTraderFromBlock orig, Tile targetBlock) {
            if (itemTraders.TryGetValue(targetBlock.TileType, out ItemTrader itemTrader))
                return itemTrader;

            return orig(targetBlock);
        }
    }
}