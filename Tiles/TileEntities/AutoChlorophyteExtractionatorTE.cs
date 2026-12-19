using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.GameContent;

namespace androLib.Tiles.TileEntities {
    public abstract class AutoChlorophyteExtractionatorTE : AutoExtractinatorTE, IItemTrader {
        protected static Vector2 ChlorophyteOffset => new(0f, 16f);
        public abstract ItemTrader ItemTrader { get; }
    }
}