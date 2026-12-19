using androLib.Common.Utility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.DataStructures;
using Terraria;
using Terraria.ModLoader;
using Terraria.ID;
using androLib.Tiles.TileEntities;

namespace androLib.Common.Globals {
    public class GlobalFunctionalTile : GlobalTile {
        private static GlobalFunctionalTile instance;
        public override void Load() {
            instance = this;
        }
        private static readonly Dictionary<int, IFunctionalTE> functionalTEs = [];
        public static bool IsFunctionalTile(int tileType) => functionalTEs.ContainsKey(tileType);
        internal static void AddFunctionalTile(int tileType, IFunctionalTE functionalTE) {
            if (functionalTEs.TryGetValue(tileType, out IFunctionalTE existingTE)) {
                if (!ReferenceEquals(functionalTE, existingTE))
                    throw new Exception($"There is already a functionalTE ({existingTE}) for tileType: {tileType}");

                $"There is already a functionalTE ({existingTE}) of this type for tileType: {tileType}".LogSimple();
                return;
            }

            functionalTEs[tileType] = functionalTE;
        }
        public static void HitWire(int i, int j) => instance.HitWire(i, j, Main.tile[i, j].TileType);
        public override void HitWire(int i, int j, int type) {
            Tile tile = Main.tile[i, j];
            int tileType = tile.TileType;

            if (!IsFunctionalTile(tileType))
                return;

            Point16 topLeft = AndroUtilityMethods.TilePositionToTileTopLeft(i, j);
            if (!TileEntity.ByPosition.TryGetValue(topLeft, out TileEntity te))
                return;

            if (te is not IFunctionalTE functionalTE)
                return;

            if (!Wiring.CheckMech(topLeft.X, topLeft.Y, functionalTE.Timer(tileType)))
                return;

            functionalTE.PerformFunction(i, j);
        }
    }
}