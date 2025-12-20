using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.UI;

namespace androLib.UI.GuideBook {
	public interface ISearchableUIElement {
		public IEnumerable<string> SearchStrings { get; }
	}
}
