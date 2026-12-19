using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;

namespace androLib.Common.Utility {
	public static class PathFinderSharedFunctions {
		public static void GetBoundaries(int x, int y, int xMin, int xMax, int yMin, int yMax, int radius, out short left, out short up, out short right, out short down) {
			if (radius == -1) {
				left = (short)(xMin - x);
				up = (short)(yMin - y);
				right = (short)(xMax - x);
				down = (short)(yMax - y);
				return;
			}

			left = (short)Math.Max(-radius, xMin - x);
			up = (short)Math.Max(-radius, yMin - y);
			right = (short)Math.Min(radius, xMax - x);
			down = (short)Math.Min(radius, yMax - y);
		}

		/// <summary>
		/// Prevents the path from going almost in a circle by doing something such as down 1, left 1, up 1 if the previous coordinates count as a path.<br/>
		/// x0 and y0 are the coordinates of the current search.  x and y will be back 1 in both of the previous directions.<br/>
		/// . . 3 0<br/>
		/// . . 2 1<br/>
		/// . . . .<br/>
		/// . . . .<br/>
		/// Prevents the path to 3 because it can be reached by a shorter path from the starting point, 0.
		/// </summary>
		public static void GetPreviousDirection(int x0, int y0, int fromDirection, int previousFrom, out short x, out short y) {
			//directionID:  i,  j
			//down		0:  0,  1
			//right		1:  1,  0
			//up		2:  0, -1
			//left		3: -1,  0
			x = (short)x0;
			y = (short)y0;
			bool fromPositiveY = fromDirection == 0 || previousFrom == 0;
			bool fromPositiveX = fromDirection == 1 || previousFrom == 1;
			if (fromPositiveY) {
				y--;
			}
			else {
				y++;
			}

			if (fromPositiveX) {
				x--;
			}
			else {
				x++;
			}
		}
		public static void FillArray<T>(ref T[,] arr, int xLen, int yLen, T value) {
			arr = new T[xLen, yLen];
			for (int y = 0; y < yLen; y++) {
				for (int x = 0; x < xLen; x++) {
					arr[x, y] = value;
				}
			}
		}
	}
	public static class PathDirectionID {
		public const int None = -1;
		public const int Down = 0;
		public const int Right = 1;
		public const int Up = 2;
		public const int Left = 3;
		public static void GetDirection(int directionID, out short i, out short j) {
			i = (short)(directionID % 2);
			j = (short)(1 - i);
			if (directionID > 1) {
				i *= -1;
				j *= -1;
			}

			//directionID:  i,  j
			//down		0:  0,  1
			//right		1:  1,  0
			//up		2:  0, -1
			//left		3: -1,  0
		}
		public static void GetDirection(int directionID, int x, int y, out short i, out short j) => GetDirection(directionID, (short)x, (short)y, out i, out j);
        public static void GetDirection(int directionID, short x, short y, out short i, out short j) {
			GetDirection(directionID, out i, out j);
			i += x;
			j += y;
		}
		public static int GetOppositeDirection(int directionID) => directionID >= 0 ? (directionID + 2) % 4 : None;
		public static void GetDirectionID(this Player player, int tileX, int tileY, out int directionID) {
			Point playerCenterTile = player.Center.ToTileCoordinates();
			int xDiff = tileX - playerCenterTile.X;
			int yDiff = tileY - playerCenterTile.Y;
			if (Math.Abs(xDiff) >= Math.Abs(yDiff)) {
				directionID = Main.LocalPlayer.direction == 1 ? Right : Left;
			}
			else {
				directionID = yDiff > 0 ? Down : Up;
			}
		}
		public static void GetDirectionID(int targetTileX, int targetTileY, int centerTileX, int centerTileY, out int directionID) {
			int xDiff = targetTileX - centerTileX;
			int yDiff = targetTileY - centerTileY;
			if (Math.Abs(xDiff) >= Math.Abs(yDiff)) {
				directionID = xDiff > 0 ? Right : Left;
			}
			else {
				directionID = yDiff > 0 ? Down : Up;
			}
		}
		public static bool GetDirectionCheckInWorld(int directionID, int tileX, int tileY, out short x, out short y) {
			GetDirection(directionID, tileX, tileY, out x, out y);
			switch (directionID) {
				case Down:
					if (y >= Main.maxTilesY)
						return false;
					break;
				case Right:
					if (x >= Main.maxTilesX)
						return false;
					break;
				case Up:
					if (y < 0)
						return false;
					break;
				case Left:
					if (x < 0)
						return false;
					break;
			}

			return true;
		}
	}
}