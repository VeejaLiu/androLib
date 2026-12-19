using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Terraria.GameContent.UI.Elements;
using Terraria.UI;
using Terraria;
using Microsoft.Xna.Framework;
using Terraria.GameInput;

namespace androLib.UI.GuideBook {
	public class AM_UIList : AM_UIElement, IEnumerable<AM_UIElement>, IEnumerable {
		public delegate bool ElementSearchMethod(AM_UIElement element);

		internal class AM_UIInnerList : AM_UIElement {
			public Func<AM_UIElement, bool> FilterMethod = DefaultFilterMethod;
			private static bool DefaultFilterMethod(AM_UIElement element) => true;
			public override bool ContainsPoint(Vector2 point) => true;

			protected override void DrawChildren(SpriteBatch spriteBatch) {
				Vector2 position = base.Parent.GetDimensions().Position();
				Vector2 dimensions = new Vector2(base.Parent.GetDimensions().Width, base.Parent.GetDimensions().Height);
				foreach (AM_UIElement element in Elements) {
					Vector2 position2 = element.GetDimensions().Position();
					Vector2 dimensions2 = new Vector2(element.GetDimensions().Width, element.GetDimensions().Height);
					if (Collision.CheckAABBvAABBCollision(position, dimensions, position2, dimensions2))
						element.Draw(spriteBatch);
				}
			}

			public override Rectangle GetViewCullingArea() => base.Parent.GetDimensions().ToRectangle();
		}

		//TML: Made public instead of protected.
		public List<AM_UIElement> _items = new List<AM_UIElement>();
		protected AM_UIScrollbar _scrollbar;
		//TML: Made internal instead of private.
		internal AM_UIInnerList _innerList = new AM_UIInnerList();
		private float _innerListHeight;
		public float ListPadding = 5f;
		public Action<List<AM_UIElement>> ManualSortMethod;
		public Func<AM_UIElement, bool> FilterMethod { get => _innerList.FilterMethod; set => _innerList.FilterMethod = value; }

		public int Count => _items.Count;

		public AM_UIList() {
			_innerList.OverflowHidden = false;
			_innerList.Width.Set(0f, 1f);
			_innerList.Height.Set(0f, 1f);
			OverflowHidden = true;
			Append(_innerList);
		}

		public float GetTotalHeight() => _innerListHeight;

		public void Goto(ElementSearchMethod searchMethod) {
			for (int i = 0; i < _items.Count; i++) {
				if (searchMethod(_items[i])) {
					_scrollbar.ViewPosition = _items[i].Top.Pixels;
					break;
				}
			}
		}

		public virtual void Add(AM_UIElement item) {
			_items.Add(item);
			_innerList.Append(item);
			UpdateOrder();
			_innerList.Recalculate();
		}

		public virtual bool Remove(AM_UIElement item) {
			_innerList.RemoveChild(item);
			UpdateOrder();
			return _items.Remove(item);
		}

		public virtual void Clear() {
			_innerList.RemoveAllChildren();
			_items.Clear();
		}

		public override void Recalculate() {
			base.Recalculate();
			UpdateScrollbar();
		}

		public override void ScrollWheel(AM_UIScrollWheelEvent evt) {
			base.ScrollWheel(evt);
			if (_scrollbar != null)
				_scrollbar.ViewPosition -= evt.ScrollWheelValue;
		}

		public override void RecalculateChildren() {
			base.RecalculateChildren();
			float num = 0f;
			for (int i = 0; i < _items.Count; i++) {
				float num2 = ((_items.Count == 1) ? 0f : ListPadding);
				_items[i].Top.Set(num, 0f);
				_items[i].Recalculate();
				num += _items[i].GetOuterDimensions().Height + num2;
			}

			_innerListHeight = num;
		}

		private void UpdateScrollbar() {
			if (_scrollbar != null) {
				float height = GetInnerDimensions().Height;
				_scrollbar.SetView(height, _innerListHeight);
			}
		}

		public void SetScrollbar(AM_UIScrollbar scrollbar) {
			_scrollbar = scrollbar;
			UpdateScrollbar();
		}

		public void UpdateOrder() {
			if (ManualSortMethod != null)
				ManualSortMethod(_items);
			else
				_items.Sort(SortMethod);

			UpdateScrollbar();
		}

		public int SortMethod(AM_UIElement item1, AM_UIElement item2) => item1.CompareTo(item2);

		public override List<AM_SnapPoint> GetAM_SnapPoints() {
			List<AM_SnapPoint> list = [];
			if (GetAM_SnapPoint(out var point))
				list.Add(point);

			foreach (AM_UIElement item in _items) {
				list.AddRange(item.GetAM_SnapPoints());
			}

			return list;
		}

		protected override void DrawSelf(SpriteBatch spriteBatch) {
			if (_scrollbar != null)
				_innerList.Top.Set(0f - _scrollbar.GetValue(), 0f);

			Recalculate();
		}

		public IEnumerator<AM_UIElement> GetEnumerator() => ((IEnumerable<AM_UIElement>)_items).GetEnumerator();
		IEnumerator IEnumerable.GetEnumerator() => ((IEnumerable<AM_UIElement>)_items).GetEnumerator();

		public float ViewPosition {
			get => _scrollbar.ViewPosition;
			set => _scrollbar.ViewPosition = value;
		}

		public virtual void AddRange(IEnumerable<AM_UIElement> items) {
			foreach (var item in items) {
				_items.Add(item);
				_innerList.Append(item);
			}

			UpdateOrder();
			_innerList.Recalculate();
		}
		public override void Update(GameTime gameTime) {
			base.Update(gameTime);
			if (IsMouseHovering)
				PlayerInput.LockVanillaMouseScroll("AndroLib/AL_UIList");
		}
	}
}
