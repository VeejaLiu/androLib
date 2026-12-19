using androLib.Common.Utility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.ID;
using Terraria;
using Terraria.ModLoader;
using Microsoft.Xna.Framework;
using Terraria.DataStructures;
using Terraria.GameContent;
using System.Reflection;
using System.Collections;
using androLib.Tiles.TileEntities;
using MonoMod.Cil;
using MonoMod.RuntimeDetour;
using Mono.Cecil.Cil;
using androLib.Common.Globals;

namespace androLib.Tiles.TileEntities {
    public abstract class ExtractorBaseTE : MachineTE {
        public static bool IsExtractorTile(int tileType) => extractorTileTypes.Contains(tileType);
        private static HashSet<int> extractorTileTypes = [];
        internal static void ExtractorBaseTEStaticLoad() {
            ItemTraderTE.ItemTraderTEStaticLoad();//Needs to be before IL_Player.PlaceThing_ItemInExtractinator
            IL_Player.PlaceThing_ItemInExtractinator += IL_Player_PlaceThing_ItemInExtractinator;
            AutoExtractinatorTE.AutoExtractinatorTEStaticLoad();
        }
        internal static void ExtractorBaseTEPostSetupContent() {
            extractorTileTypes = [.. ModContent.GetContent<ExtractorBaseTE>().Select(te => te.TileTypesToBePlacedOn).SelectMany(t => t)];
        }
        private static readonly MethodInfo tryGettingItemTraderFromBlockMI = typeof(Player).GetMethod("TryGettingItemTraderFromBlock", BindingFlags.NonPublic | BindingFlags.Static);
        private static ItemTrader TryGettingItemTraderFromBlock(Tile tile) => (ItemTrader)tryGettingItemTraderFromBlockMI.Invoke(null, [tile]);
        private static readonly HashSet<int> checkedItems = new(40);
        private static readonly HashSet<int> duplicateItems = new(40);
        private static readonly List<int> nonAirItems = new(40);
        private static readonly Dictionary<int, int> itemsToReceive = [];
        public override void PerformFunction(int x, int y) {
            if (this is not IChestTE chestTE)
                throw new Exception("ExtractorBaseTE.PerformFunction called on a TE that does not implement IChestTE.");

            if (chestTE.TryGetMyChest(out int chestNum)) {
                if (Main.netMode == NetmodeID.SinglePlayer || Chest.UsingChest(chestNum) == -1) {
                    Tile tile = Main.tile[x, y];
                    ItemTrader itemTrader = TryGettingItemTraderFromBlock(tile);

                    Item[] inv = Main.chest[chestNum].item;
                    checkedItems.Clear();
                    duplicateItems.Clear();
                    nonAirItems.Clear();
                    itemsToReceive.Clear();

                    for (int i = 0; i < inv.Length; i++) {
                        Item item = inv[i];
                        if (item.NullOrAir())
                            continue;

                        nonAirItems.Add(i);
                        int itemType = item.type;
                        if (checkedItems.Contains(itemType)) {
                            duplicateItems.Add(itemType);
                        }
                        else {
                            if (item.stack < item.maxStack)
                                checkedItems.Add(itemType);
                        }
                    }

                    if (nonAirItems.Count == 0)
                        return;

                    //TryRemovingMyJunk(inv, itemTrader);

                    if (duplicateItems.Count > 0) {
                        for (int i = 0; i < nonAirItems.Count; i++) {
                            int index = nonAirItems[i];
                            Item item = inv[index];
                            if (item.NullOrAir())
                                continue;

                            if (!duplicateItems.Contains(item.type))
                                continue;

                            if (item.stack >= item.maxStack)
                                continue;

                            for (int j = nonAirItems.Count - 1; j > i; j--) {
                                int index2 = nonAirItems[j];
                                Item other = inv[index2];
                                if (item.type != other.type)
                                    continue;

                                int toTransfer = Math.Min(other.stack, item.maxStack - item.stack);
                                item.stack += toTransfer;
                                other.stack -= toTransfer;
                                if (other.stack <= 0)
                                    other.TurnToAir();

                                if (item.stack >= item.maxStack)
                                    break;
                            }
                        }
                    }

                    for (int i = 0; i < nonAirItems.Count; i++) {
                        int index = nonAirItems[i];
                        Item item = inv[index];
                        if (item.NullOrAir())
                            continue;

                        int itemType = item.type;

                        ItemTrader.TradeOption option = null;
                        bool hasItemTrader = itemTrader != null && itemTrader.TryGetTradeOption(item, out option);
                        bool canExtract = hasItemTrader || ItemID.Sets.ExtractinatorMode[itemType] >= 0 && AutoExtractinatorTE.IsAutoExtractinatorTile(tile.TileType);
                        if (!canExtract)
                            continue;

                        int requiredStack = option != null ? option.TakingItemStack : 1;

                        int consumeTimes = Math.Min(ConsumeMultiplier(tile.TileType), item.stack / requiredStack);
                        if (consumeTimes == 0)
                            continue;

                        int toConsume = Math.Min(item.stack, consumeTimes * requiredStack);
                        if (toConsume > item.stack)
                            throw new Exception("Logic error in AutoExtractorTE item consumption.");

                        item.stack -= toConsume;
                        if (item.stack <= 0)
                            item.TurnToAir();

                        for (int j = 0; j < consumeTimes; j++) {
                            int type;
                            int stack;
                            if (hasItemTrader) {
                                type = option.GivingITemType;
                                stack = option.GivingItemStack;
                            }
                            else {
                                int extractinatorMode = ItemID.Sets.ExtractinatorMode[itemType];
                                AutoExtractinatorTE.AutoExtractinatorUse(extractinatorMode, tile.TileType, out type, out stack);
                            }

                            if (type > ItemID.None && type < ItemLoader.ItemCount) {
                                if (stack > 0)
                                    itemsToReceive.AddOrSet(type, stack);
                            }
                            else {
                                throw new Exception("Invalid item type received from AutoExtractorTE extraction.");
                            }
                        }

                        foreach (var kvp in itemsToReceive) {
                            int type = kvp.Key;
                            int stack = kvp.Value;
                            DepositOrSpawnItem(type, stack, itemTrader);
                        }

                        break;
                    }

                    checkedItems.Clear();
                    duplicateItems.Clear();
                    nonAirItems.Clear();
                    itemsToReceive.Clear();
                }
            }
            else {
                $"Failed to find chest for the AutoExtractor at ({Position.X}, {Position.Y})".LogSimple();
            }
        }
        //private void TryRemovingMyJunk(IList<Item> myChestInv, ItemTrader itemTrader) {
        //    if (!IChestTE.HasTryStoreFuncs)
        //        return;

        //    foreach (Item item in myChestInv) {
        //        if (item.NullOrAir() || item.stack < 1)
        //            continue;

        //        if (!IsJunk(item, itemTrader))
        //            continue;

        //        if (this is not IChestTE chestTE)
        //            throw new Exception("ExtractorBaseTE.TryRemovingMyJunk called on a TE that does not implement IChestTE.");

        //        chestTE.TryStoreFuncs(item);
        //    }
        //}
        //private static bool IsJunk(Item item, ItemTrader itemTrader) => itemTrader != null ? !itemTrader.TryGetTradeOption(item, out _) : ItemID.Sets.ExtractinatorMode[item.type] < 0;
        protected void DepositOrSpawnItem(int itemType, int stack, ItemTrader itemTrader) {
            if (itemType <= ItemID.None)
                return;

            if (itemType >= ItemLoader.ItemCount)
                throw new Exception("Invalid item type in AutoExtractorTE.TryDepositToChest.");

            if (stack <= 0)
                return;

            while (stack > 0) {
                Item item = new(itemType, stack);
                int itemStack = stack;
                if (item.stack > item.maxStack) {
                    item.stack = item.maxStack;
                    itemStack = item.stack;
                }

                if (this is not IChestTE chestTE)
                    throw new Exception("ExtractorBaseTE.DepositOrSpawnItem called on a TE that does not implement IChestTE.");

                chestTE.StoreOrSpawnItem(item);

                int newStack = item.NullOrAir() ? 0 : item.stack;
                stack -= itemStack - newStack;
            }
        }
        protected struct AutoExtractorInfo(float tier, int timer, int consumeMultiplier, Vector2 chestIndicatorOffset, float useSpeedMultiplier) {
            public float Tier = tier;
            public int Timer = timer;
            public int ConsumeMultiplier = consumeMultiplier;
            public Vector2 ChestIndicatorOffset = chestIndicatorOffset;
            public float UseSpeedMultiplier = useSpeedMultiplier;
        }
        protected abstract Dictionary<int, AutoExtractorInfo> AutoExtractorInfos { get; }
        public virtual float Tier(int tileType) => AutoExtractorInfos[tileType].Tier;
        public override int Timer(int tileType) => AutoExtractorInfos[tileType].Timer;
        protected virtual int ConsumeMultiplier(int tileType) => AutoExtractorInfos[tileType].ConsumeMultiplier;
        public override Vector2 IndicatorOffset(int tileType) => AutoExtractorInfos[tileType].ChestIndicatorOffset;
        public virtual float UseSpeedMultiplier(int tileType) => AutoExtractorInfos[tileType].UseSpeedMultiplier;



        //TODO: Need to go through all of this to see when it's actaully used, and sort it between ExtractorBaseTE and AutoExtractorTE.


        #region Detours and Reflection

        private static void IL_Player_PlaceThing_ItemInExtractinator(ILContext il) {
            ILCursor c = new(il);
            // float num = 1f;
            //IL_012b: ldc.r4 1
            //IL_0130: stloc.2
            //// if (targetBlock.type == 642)
            //IL_0131: ldloca.s 0
            //IL_0133: call instance uint16& Terraria.Tile::get_type()
            //IL_0138: ldind.u2
            //IL_0139: ldc.i4 642
            //IL_013e: bne.un.s IL_0148

            //// num *= 0.33f;
            //IL_0140: ldloc.2
            //IL_0141: ldc.r4 0.33
            //IL_0146: mul
            //IL_0147: stloc.2

            // ItemTrader itemTrader = Player.TryGettingItemTraderFromBlock(targetBlock);
            //IL_0148: ldloc.0
            //IL_0149: call class Terraria.GameContent.ItemTrader Terraria.Player::TryGettingItemTraderFromBlock(valuetype Terraria.Tile)
            //IL_014e: stloc.3

            // if (itemTrader != null && itemTrader.TryGetTradeOption(item, out var option))
            //IL_014f: ldloc.3
            //IL_0150: brfalse.s IL_01c3

            //IL_0152: ldloc.3
            //IL_0153: ldloc.1
            //IL_0154: ldloca.s 4
            //IL_0156: callvirt instance bool Terraria.GameContent.ItemTrader::TryGetTradeOption(class Terraria.Item, class Terraria.GameContent.ItemTrader/TradeOption&)
            //IL_015b: brfalse.s IL_01c3

            //// SoundEngine.PlaySound(7);
            //IL_015d: ldc.i4.7
            //IL_015e: ldc.i4.m1
            //IL_015f: ldc.i4.m1
            //IL_0160: ldc.i4.1
            //IL_0161: ldc.r4 1
            //IL_0166: ldc.r4 0.0
            //IL_016b: call class [FNA]Microsoft.Xna.Framework.Audio.SoundEffectInstance Terraria.Audio.SoundEngine::PlaySound(int32, int32, int32, int32, float32, float32)
            //IL_0170: pop
            //// this.ApplyItemTime(item, num, null);
            //IL_0171: ldarg.0
            //IL_0172: ldloc.1
            //IL_0173: ldloc.2
            //IL_0174: ldloca.s 5
            //IL_0176: initobj valuetype [System.Runtime]System.Nullable`1<bool>
            //IL_017c: ldloc.s 5

            // else if (ItemID.Sets.ExtractinatorMode[item.type] >= 0 && (targetBlock.type == 219 || targetBlock.type == 642))
            //IL_01c2: ret

            //IL_01c3: ldsfld int32[] Terraria.ID.ItemID/Sets::ExtractinatorMode
            //IL_01c8: ldloc.1
            //IL_01c9: ldfld int32 Terraria.Item::'type'
            //IL_01ce: ldelem.i4
            //IL_01cf: ldc.i4.0
            //IL_01d0: blt.s IL_0234

            //IL_01d2: ldloca.s 0
            //IL_01d4: call instance uint16& Terraria.Tile::get_type()
            //IL_01d9: ldind.u2
            //IL_01da: ldc.i4 219
            //IL_01df: beq.s IL_01f0

            //IL_01e1: ldloca.s 0
            //IL_01e3: call instance uint16& Terraria.Tile::get_type()
            //IL_01e8: ldind.u2
            //IL_01e9: ldc.i4 642
            //IL_01ee: bne.un.s IL_0234

            //// this.ApplyItemTime(item, num, null);
            //IL_01f0: ldarg.0
            //IL_01f1: ldloc.1
            //IL_01f2: ldloc.2
            //IL_01f3: ldloca.s 5
            //IL_01f5: initobj valuetype [System.Runtime]System.Nullable`1<bool>
            //IL_01fb: ldloc.s 5

            if (!c.TryGotoNext(MoveType.Before,
                i => i.MatchStloc2()
                )) {
                throw new Exception("Failed to find instructions for IL_Player_PlaceThing_ItemInExtractinator 1/3");
            }

            c.Emit(OpCodes.Ldloca, 0);
            c.EmitDelegate((float extractinatorReuseDelay, ref Tile tile) => {
                if (TileEntityGlobalTile.TryGetTE(tile.TileType, out ExtractorBaseTE extractorBaseTE))
                    extractinatorReuseDelay /= extractorBaseTE.UseSpeedMultiplier(tile.TileType);

                return extractinatorReuseDelay;
            });
        }

        #endregion
    }

    //Don't Delete.  For testing chests and AutoExtractors - andro951
    /*
    public class TestingModSystem : ModSystem {
        public override void PostUpdateEverything() {
            for (int i = 0; i < Main.chest.Length; i++) {
                Chest chest = Main.chest[i];
                if (chest == null || chest.item == null)
                    continue;

                Point chestPosition = new(chest.x, chest.y);
                Dust testDust = Dust.NewDustPerfect(chestPosition.ToWorldCoordinates(), ModContent.DustType<ExtractinatorDust>(), Vector2.Zero, newColor: Color.Yellow);
                testDust.noGravity = true;
            }
        }
    }
    public class ExtractinatorDust : ModDust {
        public override string Texture => $"androLib/Tiles/ExtractinatorDust";
        private const int timer = 65;
        private const float endScale = 0.99f;
        private const float scaleStep = (1f - endScale) / (float)timer;
        public override bool Update(Dust dust) {
            dust.scale -= scaleStep;
            if (dust.scale < endScale) {
                dust.active = false;
            }

            return false;
        }
        public override void OnSpawn(Dust dust) {
            dust.scale = 1f;
            dust.noGravity = true;
        }
    }
    */
}