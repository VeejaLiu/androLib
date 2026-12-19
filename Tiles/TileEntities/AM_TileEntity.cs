using androLib.Common.Globals;
using androLib.Common.Utility;
using androLib.Tiles.TileEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace androLib.Tiles.TileEntities {
    public abstract class AM_TileEntity : ModTileEntity {
        public abstract HashSet<int> TileTypesToBePlacedOn { get; }
        public override bool IsTileValidForEntity(int x, int y) {
            return TileTypesToBePlacedOn.Contains(Main.tile[x, y].TileType);
        }
        public override void OnNetPlace() {
            if (Main.netMode == NetmodeID.Server) {
                NetMessage.SendData(MessageID.TileEntitySharing, number: ID, number2: Position.X, number3: Position.Y);
            }
        }
        public virtual void OnPlaceInWorld(int x, int y, int type, Item item) {
            if (this is IChestTE chestTE)
                chestTE.OnPlaceInWorld(x, y, type);
        }
        public override void OnKill() {
            if (this is IChestTE chestTE)
                chestTE.ChestTEOnKill();
        }

        private int sendCounter = 0;
        private const int sendCounterReset = 60;
        public override void Update() {
            if (this is IChestTE chestTE) {
                if (this is IChestIndicators) {
                    if (Main.netMode == NetmodeID.Server) {
                        sendCounter++;
                        if (sendCounter >= sendCounterReset) {
                            sendCounter = 0;
                            if (chestTE.TryGetMyChest(out int chestNum))
                                GlobalChest.MarkIndicatorChest(chestNum);
                        }
                    }
                }
            }

            if (this is IRunsContinuously) {
                if (this is IWiredTE && Position.AnyTileWireTopLeft())
                    return;

                GlobalFunctionalTile.HitWire(Position.X, Position.Y);
            }
        }

    }
}