using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace androLib.Tiles.TileEntities {
    /// <summary>
    /// Intended to only be used on a ModTileEntity
    /// </summary>
    public interface IFunctionalTE {
        public int Timer(int tileType);
        public void PerformFunction(int x, int y);
    }
}