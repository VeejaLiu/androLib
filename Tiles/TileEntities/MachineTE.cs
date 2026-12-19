using androLib.Tiles.TileEntities;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;

namespace androLib.Tiles.TileEntities {
    public abstract class MachineTE : AM_TileEntity, IFunctionalTE, IChestTE, IChestIndicators, IRunsContinuously, IWiredTE {
        public abstract void PerformFunction(int x, int y);
        public abstract int Timer(int tileType);
        public abstract Vector2 IndicatorOffset(int tileType);
    }
}