using androLib.Common.Utility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria;
using Microsoft.Xna.Framework;

namespace androLib.Tiles.TileEntities {
    public interface IChestIndicators {
        public virtual bool CheckOnlyLeftRight => true;
        public Vector2 IndicatorOffset(int tileType);
        private static readonly Dictionary<int, Vector2> chestIndicatorOffsets = [];
        public static bool UsesChestIndicators(int tileType) => chestIndicatorOffsets.ContainsKey(tileType);
        public static void AddChestIndicatorOffset(int tileType, Vector2 offset) {
            chestIndicatorOffsets[tileType] = offset;
        }
        internal void Register(int tileType) => AddChestIndicatorOffset(tileType, IndicatorOffset(tileType));
        public static Vector2 GetChestIndicatorOffset(int tileType) {
            if (!chestIndicatorOffsets.TryGetValue(tileType, out Vector2 offset)) {
                offset = Vector2.Zero;
            }

            return offset;
        }
        public virtual bool ShouldDisplayChestIndicatorCheckLeftRight(int x, int y, Tile tile) => CheckOnlyLeftRight;
        public virtual bool ShouldDisplayChestIndicatorCheckAll(int x, int y, Tile tile) => !CheckOnlyLeftRight;
        public static bool ShouldDisplayChestIndicatorCheckLeftRight(int x, int y, out IChestIndicators iUseChestIndicators) {
            Tile tile = Main.tile[x, y];
            if (!GetTE(x, y, tile.TileType, out iUseChestIndicators))
                return false;

            return iUseChestIndicators.ShouldDisplayChestIndicatorCheckLeftRight(x, y, tile);
        }
        public static bool ShouldDisplayChestIndicatorCheckAll(int x, int y, out IChestIndicators iUseChestIndicators) {
            Tile tile = Main.tile[x, y];
            if (!GetTE(x, y, tile.TileType, out iUseChestIndicators))
                return false;

            return iUseChestIndicators.ShouldDisplayChestIndicatorCheckAll(x, y, tile);
        }
        private static bool GetTE(int x, int y, int tileType, out IChestIndicators iUseChestIndicators) {
            Point16 tePoint = AndroUtilityMethods.TilePositionToTileTopLeft(x, y);
            if (tileType == TileID.DisplayDoll)
                tePoint = new(tePoint.X + 1, tePoint.Y);

            if (TileEntity.ByPosition.TryGetValue(tePoint, out TileEntity te) && te is IChestIndicators foundTE) {
                iUseChestIndicators = foundTE;
                return true;
            }

            iUseChestIndicators = null;
            return false;
        }
    }
}