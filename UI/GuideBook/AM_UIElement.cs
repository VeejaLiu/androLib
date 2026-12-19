using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using ReLogic.Graphics;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.GameContent.UI.Elements;
using Terraria.UI;
using Terraria;

namespace androLib.UI.GuideBook {
    public class AM_UIElement : IComparable {
        public delegate void MouseEvent(AM_UIMouseEvent evt, AM_UIElement listeningElement);

        public delegate void ScrollWheelEvent(AM_UIScrollWheelEvent evt, AM_UIElement listeningElement);

        public delegate void ElementEvent(AM_UIElement affectedElement);

        public delegate void AM_UIElementAction(AM_UIElement element);

        protected readonly List<AM_UIElement> Elements = new List<AM_UIElement>();
        /// <summary> How far down from the top edge of the <see cref="Parent"/> element's <see cref="GetInnerDimensions"/> that this element will be positioned. See also <see cref="HAlign"/> for another positioning option. </summary>
        public StyleDimension Top;
        /// <summary> How far right from the left edge of the <see cref="Parent"/> element's <see cref="GetInnerDimensions"/> that this element will be positioned. See also <see cref="VAlign"/> for another positioning option. </summary>
        public StyleDimension Left;
        /// <summary> How wide this element intends to be. The calculated width will be clamped between <see cref="MinWidth"/> and <see cref="MaxWidth"/> according to the <see cref="GetInnerDimensions"/> of the parent element. </summary>
        public StyleDimension Width;
        /// <summary> How tall this element intends to be. The calculated height will be clamped between <see cref="MinHeight"/> and <see cref="MaxHeight"/> according to the <see cref="GetInnerDimensions"/> of the parent element. </summary>
        public StyleDimension Height;
        /// <summary> The maximum width of this element. Defaults to the full width. </summary>
        public StyleDimension MaxWidth = StyleDimension.Fill;
        /// <summary> The maximum height of this element. Defaults to the full height. </summary>
        public StyleDimension MaxHeight = StyleDimension.Fill;
        /// <summary> The minimum width of this element. Defaults to no width. </summary>
        public StyleDimension MinWidth = StyleDimension.Empty;
        /// <summary> The maximum width of this element. Defaults to no height. </summary>
        public StyleDimension MinHeight = StyleDimension.Empty;
        private bool _isInitialized;
        /// <summary>
        /// If true, this element will be ignored for mouse interactions. This can be used to allow AM_UIElement placed over other  AM_UIElement to not be the target of mouse clicks. Defaults to false.
        /// </summary>
        public bool IgnoresMouseInteraction;
        public bool OverflowHidden;
        public SamplerState OverrideSamplerState;
        /// <summary>
        /// Additional spacing between this element's <see cref="GetDimensions"/> and the position of its children placed within.
        /// </summary>
        public float PaddingTop;
        /// <inheritdoc cref="PaddingTop"/>
        public float PaddingLeft;
        /// <inheritdoc cref="PaddingTop"/>
        public float PaddingRight;
        /// <inheritdoc cref="PaddingTop"/>
        public float PaddingBottom;
        /// <summary>
        /// Additional spacing between this element and the <see cref="GetInnerDimensions"/> of its parent element.
        /// </summary>
        public float MarginTop;
        /// <inheritdoc cref="MarginTop"/>
        public float MarginLeft;
        /// <inheritdoc cref="MarginTop"/>
        public float MarginRight;
        /// <inheritdoc cref="MarginTop"/>
        public float MarginBottom;
        /// <summary>
        /// Aligns the element horizontally within the available space. A value of 1 will place the element at the right side. A value of 0.5 will place the element centered horizontally.
        /// </summary>
        public float HAlign;
        /// <summary>
        /// Aligns the element vertically within the available space. A value of 1 will place the element at the bottom. A value of 0.5 will place the element centered vertically.
        /// </summary>
        public float VAlign;
        private CalculatedStyle _innerDimensions;
        private CalculatedStyle _dimensions;
        private CalculatedStyle _outerDimensions;
        private static readonly RasterizerState OverflowHiddenRasterizerState = new RasterizerState {
            CullMode = CullMode.None,
            ScissorTestEnable = true
        };
        public bool UseImmediateMode;
        private AM_SnapPoint _snapPoint;
        private static int _idCounter = 0;

        /// <summary>
        /// The element this element is appended to.
        /// </summary>
        public AM_UIElement Parent { get; private set; }

        public int UniqueId { get; private set; }

        public IEnumerable<AM_UIElement> Children => Elements;

        /// <summary>
        /// True when the mouse is hovering over this AM_UIElement. Useful for setting hover tooltips in DrawSelf or drawing hover visual indicators.
        /// <para/> Note that this is true for all elements in the hierarchy that are hovered, not just the topmost element. For example, hovering over a button that is appended to a panel will mean that IsMouseHovering is true for the button and the panel. Use this or <c>ContainsPoint(Main.MouseScreen)</c> for behaviors that use this logic, such as setting <see cref="Player.mouseInterface"/> to true.
        /// </summary>
        public bool IsMouseHovering { get; private set; }

        public event MouseEvent OnLeftMouseDown;
        public event MouseEvent OnLeftMouseUp;
        public event MouseEvent OnLeftClick;
        public event MouseEvent OnLeftDoubleClick;
        public event MouseEvent OnRightMouseDown;
        public event MouseEvent OnRightMouseUp;
        public event MouseEvent OnRightClick;
        public event MouseEvent OnRightDoubleClick;
        /// <summary> Called by <see cref="MouseOver(AM_UIMouseEvent)"/>. Use this event instead of inheritance if suitable. </summary>
        public event MouseEvent OnMouseOver;
        /// <summary> Called by <see cref="MouseOut(AM_UIMouseEvent)"/>. Use this event instead of inheritance if suitable. </summary>
        public event MouseEvent OnMouseOut;
        public event ScrollWheelEvent OnScrollWheel;
        /// <summary> Called at the start of <see cref="Update(GameTime)"/>. Use this event instead of inheritance if suitable. </summary>
        public event ElementEvent OnUpdate;
        /// <summary> Called at the start of <see cref="Draw(SpriteBatch)"/>. Use this event instead of inheritance if suitable. </summary>
        public event ElementEvent OnDraw;

        public AM_UIElement() {
            UniqueId = _idCounter++;
        }

        public void SetSnapPoint(string name, int id, Vector2? anchor = null, Vector2? offset = null) {
            if (!anchor.HasValue)
                anchor = new Vector2(0.5f);

            if (!offset.HasValue)
                offset = Vector2.Zero;

            _snapPoint = new AM_SnapPoint(name, id, anchor.Value, offset.Value);
        }

        public bool GetAM_SnapPoint(out AM_SnapPoint point) {
            point = _snapPoint;
            if (_snapPoint != null)
                _snapPoint.Calculate(this);

            return _snapPoint != null;
        }

        public virtual void ExecuteRecursively(AM_UIElementAction action) {
            action(this);
            foreach (AM_UIElement element in Elements) {
                element.ExecuteRecursively(action);
            }
        }

        /// <summary>
        /// Used to draw this element (not the children). Use this to give an element custom visuals. Use <see cref="GetDimensions"/> to determine the area to draw in.
        /// </summary>
        protected virtual void DrawSelf(SpriteBatch spriteBatch) {
        }

        /// <summary> Calls <see cref="Draw(SpriteBatch)"/> on each child element in the order they were added. </summary>
        protected virtual void DrawChildren(SpriteBatch spriteBatch) {
            foreach (AM_UIElement element in Elements) {
                element.Draw(spriteBatch);
            }
        }

        /// <summary>
        /// Adds the element as a child of this element. The UI system expects children elements to be positioned within the bounds of the parent element and will not work correctly if this restriction is not followed.
        /// </summary>
        public void Append(AM_UIElement element) {
            element.Remove();
            element.Parent = this;
            Elements.Add(element);
            element.Recalculate();
        }

        public void Remove() {
            if (Parent != null)
                Parent.RemoveChild(this);
        }

        public void RemoveChild(AM_UIElement child) {
            Elements.Remove(child);
            child.Parent = null;
        }

        public void RemoveAllChildren() {
            foreach (AM_UIElement element in Elements) {
                element.Parent = null;
            }

            Elements.Clear();
        }

        /// <summary>
        /// Handles drawing this element and all of its children over this element. Calls <see cref="DrawSelf(SpriteBatch)"/> and then <see cref="DrawChildren(SpriteBatch)"/>. Custom rendering for a AM_UIElement is most typically done in <see cref="DrawSelf(SpriteBatch)"/>. Overriding this method can be useful if logic needs to run after children are drawn, just remember to not delete <c>base.Draw(spriteBatch);</c>.
        /// </summary>
        public virtual void Draw(SpriteBatch spriteBatch) {
            if (this.OnDraw != null)
                this.OnDraw(this);

            bool overflowHidden = OverflowHidden;
            bool useImmediateMode = UseImmediateMode;
            RasterizerState rasterizerState = spriteBatch.GraphicsDevice.RasterizerState;
            Rectangle scissorRectangle = spriteBatch.GraphicsDevice.ScissorRectangle;
            SamplerState anisotropicClamp = SamplerState.AnisotropicClamp;
            if (useImmediateMode || OverrideSamplerState != null) {
                spriteBatch.End();
                spriteBatch.Begin(useImmediateMode ? SpriteSortMode.Immediate : SpriteSortMode.Deferred, BlendState.AlphaBlend, (OverrideSamplerState != null) ? OverrideSamplerState : anisotropicClamp, DepthStencilState.None, OverflowHiddenRasterizerState, null, Main.UIScaleMatrix);
                DrawSelf(spriteBatch);
                spriteBatch.End();
                spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, anisotropicClamp, DepthStencilState.None, OverflowHiddenRasterizerState, null, Main.UIScaleMatrix);
            }
            else {
                DrawSelf(spriteBatch);
            }

            if (overflowHidden) {
                spriteBatch.End();
                Rectangle clippingRectangle = GetClippingRectangle(spriteBatch);

                /*
                spriteBatch.GraphicsDevice.ScissorRectangle = clippingRectangle;
                */
                Rectangle adjustedClippingRectangle = Rectangle.Intersect(clippingRectangle, spriteBatch.GraphicsDevice.ScissorRectangle);
                spriteBatch.GraphicsDevice.ScissorRectangle = adjustedClippingRectangle;

                spriteBatch.GraphicsDevice.RasterizerState = OverflowHiddenRasterizerState;
                spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, anisotropicClamp, DepthStencilState.None, OverflowHiddenRasterizerState, null, Main.UIScaleMatrix);
            }

            DrawChildren(spriteBatch);
            if (overflowHidden) {
                // TML: save a new rasterizer state snapshot to restore
                rasterizerState = spriteBatch.GraphicsDevice.RasterizerState;

                spriteBatch.End();
                spriteBatch.GraphicsDevice.ScissorRectangle = scissorRectangle;
                spriteBatch.GraphicsDevice.RasterizerState = rasterizerState;
                spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, anisotropicClamp, DepthStencilState.None, rasterizerState, null, Main.UIScaleMatrix);
            }
        }

        /// <summary> Calls <see cref="OnUpdate"/> and then calls <see cref="Update(GameTime)"/> on each child element in the order they were added.  </summary>
        public virtual void Update(GameTime gameTime) {
            if (this.OnUpdate != null)
                this.OnUpdate(this);

            foreach (AM_UIElement element in Elements) {
                element.Update(gameTime);
            }
        }

        public Rectangle GetClippingRectangle(SpriteBatch spriteBatch) {
            Vector2 vector = new Vector2(_innerDimensions.X, _innerDimensions.Y);
            Vector2 position = new Vector2(_innerDimensions.Width, _innerDimensions.Height) + vector;
            vector = Vector2.Transform(vector, Main.UIScaleMatrix);
            position = Vector2.Transform(position, Main.UIScaleMatrix);
            Rectangle rectangle = new Rectangle((int)vector.X, (int)vector.Y, (int)(position.X - vector.X), (int)(position.Y - vector.Y));
            int num = (int)((float)Main.screenWidth * Main.UIScale);
            int num2 = (int)((float)Main.screenHeight * Main.UIScale);
            rectangle.X = Utils.Clamp(rectangle.X, 0, num);
            rectangle.Y = Utils.Clamp(rectangle.Y, 0, num2);
            rectangle.Width = Utils.Clamp(rectangle.Width, 0, num - rectangle.X);
            rectangle.Height = Utils.Clamp(rectangle.Height, 0, num2 - rectangle.Y);
            Rectangle scissorRectangle = spriteBatch.GraphicsDevice.ScissorRectangle;
            int num3 = Utils.Clamp(rectangle.Left, scissorRectangle.Left, scissorRectangle.Right);
            int num4 = Utils.Clamp(rectangle.Top, scissorRectangle.Top, scissorRectangle.Bottom);
            int num5 = Utils.Clamp(rectangle.Right, scissorRectangle.Left, scissorRectangle.Right);
            int num6 = Utils.Clamp(rectangle.Bottom, scissorRectangle.Top, scissorRectangle.Bottom);
            return new Rectangle(num3, num4, num5 - num3, num6 - num4);
        }

        public virtual List<AM_SnapPoint> GetAM_SnapPoints() {
            List<AM_SnapPoint> list = new List<AM_SnapPoint>();
            if (GetAM_SnapPoint(out var point))
                list.Add(point);

            foreach (AM_UIElement element in Elements) {
                list.AddRange(element.GetAM_SnapPoints());
            }

            return list;
        }

        public virtual void Recalculate() {
            CalculatedStyle parentDimensions = ((Parent == null) ? UserInterface.ActiveInstance.GetDimensions() : Parent.GetInnerDimensions());
            if (Parent != null && Parent is UIList)
                parentDimensions.Height = float.MaxValue;

            CalculatedStyle calculatedStyle = (_outerDimensions = GetDimensionsBasedOnParentDimensions(parentDimensions));
            calculatedStyle.X += MarginLeft;
            calculatedStyle.Y += MarginTop;
            calculatedStyle.Width -= MarginLeft + MarginRight;
            calculatedStyle.Height -= MarginTop + MarginBottom;
            _dimensions = calculatedStyle;
            calculatedStyle.X += PaddingLeft;
            calculatedStyle.Y += PaddingTop;
            calculatedStyle.Width -= PaddingLeft + PaddingRight;
            calculatedStyle.Height -= PaddingTop + PaddingBottom;
            _innerDimensions = calculatedStyle;
            RecalculateChildren();
        }

        private CalculatedStyle GetDimensionsBasedOnParentDimensions(CalculatedStyle parentDimensions) {
            CalculatedStyle result = default(CalculatedStyle);
            result.X = Left.GetValue(parentDimensions.Width) + parentDimensions.X;
            result.Y = Top.GetValue(parentDimensions.Height) + parentDimensions.Y;
            float value = MinWidth.GetValue(parentDimensions.Width);
            float value2 = MaxWidth.GetValue(parentDimensions.Width);
            float value3 = MinHeight.GetValue(parentDimensions.Height);
            float value4 = MaxHeight.GetValue(parentDimensions.Height);
            result.Width = MathHelper.Clamp(Width.GetValue(parentDimensions.Width), value, value2);
            result.Height = MathHelper.Clamp(Height.GetValue(parentDimensions.Height), value3, value4);
            result.Width += MarginLeft + MarginRight;
            result.Height += MarginTop + MarginBottom;
            result.X += parentDimensions.Width * HAlign - result.Width * HAlign;
            result.Y += parentDimensions.Height * VAlign - result.Height * VAlign;
            return result;
        }

        public AM_UIElement GetElementAt(Vector2 point) {
            AM_UIElement uIElement = null;
            for (int num = Elements.Count - 1; num >= 0; num--) {
                AM_UIElement uIElement2 = Elements[num];
                if (!uIElement2.IgnoresMouseInteraction && uIElement2.ContainsPoint(point)) {
                    uIElement = uIElement2;
                    break;
                }
            }

            if (uIElement != null)
                return uIElement.GetElementAt(point);

            if (IgnoresMouseInteraction)
                return null;

            if (ContainsPoint(point))
                return this;

            return null;
        }

        public virtual bool ContainsPoint(Vector2 point) {
            if (point.X > _dimensions.X && point.Y > _dimensions.Y && point.X < _dimensions.X + _dimensions.Width)
                return point.Y < _dimensions.Y + _dimensions.Height;

            return false;
        }

        public virtual Rectangle GetViewCullingArea() => _dimensions.ToRectangle();

        /// <summary>
        /// Sets the padding (Additional spacing between this element's <see cref="GetDimensions"/> and the position of its children placed within) on all sides.
        /// </summary>
        public void SetPadding(float pixels) {
            PaddingBottom = pixels;
            PaddingLeft = pixels;
            PaddingRight = pixels;
            PaddingTop = pixels;
        }

        public virtual void RecalculateChildren() {
            foreach (AM_UIElement element in Elements) {
                element.Recalculate();
            }
        }

        /// <summary> The dimensions of the area within this element suitable for placing children elements. Takes into account <see cref="PaddingLeft"/>/Right/Top/Bottom. </summary>
        public CalculatedStyle GetInnerDimensions() => _innerDimensions;
        /// <summary>
        /// The dimensions of the area covered by this element. This is the area of this element interactible by the mouse.
        /// <para/> The width and height are derived from the <see cref="Width"/> and <see cref="Height"/> values of this element and will be limited by <see cref="MinWidth"/>/MaxWidth/MinHeight/MaxHeight as well as the <see cref="GetInnerDimensions"/> of the parent element.
        /// <para/> The position is derived from the <see cref="Top"/>, <see cref="Left"/>, <see cref="HAlign"/>, <see cref="VAlign"/>, and <see cref="MarginLeft"/>/Right/Top/Bottom values of this element as well as the <see cref="GetInnerDimensions"/> of the parent element.
        /// </summary>
        public CalculatedStyle GetDimensions() => _dimensions;
        /// <summary> The dimensions of the area covered by this element plus the additional <see cref="MarginLeft"/>/Right/Top/Bottom. </summary>
        public CalculatedStyle GetOuterDimensions() => _outerDimensions;

        public void CopyStyle(AM_UIElement element) {
            Top = element.Top;
            Left = element.Left;
            Width = element.Width;
            Height = element.Height;
            PaddingBottom = element.PaddingBottom;
            PaddingLeft = element.PaddingLeft;
            PaddingRight = element.PaddingRight;
            PaddingTop = element.PaddingTop;
            HAlign = element.HAlign;
            VAlign = element.VAlign;
            MinWidth = element.MinWidth;
            MaxWidth = element.MaxWidth;
            MinHeight = element.MinHeight;
            MaxHeight = element.MaxHeight;
            Recalculate();
        }

        /// <summary>
        /// Called when the AM_UIElement under the mouse is left clicked. The default code calls the <see cref="OnLeftMouseDown"/> event and then calls <see cref="LeftMouseDown"/> on the <see cref="Parent"/> element.
        /// <para/> Since the method is called on all parent elements in the hierarchy, check <c>if (evt.Target == this)</c> for code only interested in direct clicks to this element. Children elements overlaying this element can be ignored by setting <see cref="IgnoresMouseInteraction"/> to true on them.
        /// </summary>
        /// <param name="evt"></param>
        public virtual void LeftMouseDown(AM_UIMouseEvent evt) {
            if (this.OnLeftMouseDown != null)
                this.OnLeftMouseDown(evt, this);

            if (Parent != null)
                Parent.LeftMouseDown(evt);
        }

        public virtual void LeftMouseUp(AM_UIMouseEvent evt) {
            if (this.OnLeftMouseUp != null)
                this.OnLeftMouseUp(evt, this);

            if (Parent != null)
                Parent.LeftMouseUp(evt);
        }

        public virtual void LeftClick(AM_UIMouseEvent evt) {
            if (this.OnLeftClick != null)
                this.OnLeftClick(evt, this);

            if (Parent != null)
                Parent.LeftClick(evt);
        }

        public virtual void LeftDoubleClick(AM_UIMouseEvent evt) {
            if (this.OnLeftDoubleClick != null)
                this.OnLeftDoubleClick(evt, this);

            if (Parent != null)
                Parent.LeftDoubleClick(evt);
        }

        public virtual void RightMouseDown(AM_UIMouseEvent evt) {
            if (this.OnRightMouseDown != null)
                this.OnRightMouseDown(evt, this);

            if (Parent != null)
                Parent.RightMouseDown(evt);
        }

        public virtual void RightMouseUp(AM_UIMouseEvent evt) {
            if (this.OnRightMouseUp != null)
                this.OnRightMouseUp(evt, this);

            if (Parent != null)
                Parent.RightMouseUp(evt);
        }

        public virtual void RightClick(AM_UIMouseEvent evt) {
            if (this.OnRightClick != null)
                this.OnRightClick(evt, this);

            if (Parent != null)
                Parent.RightClick(evt);
        }

        public virtual void RightDoubleClick(AM_UIMouseEvent evt) {
            if (this.OnRightDoubleClick != null)
                this.OnRightDoubleClick(evt, this);

            if (Parent != null)
                Parent.RightDoubleClick(evt);
        }

        /// <summary>
        /// Called once when this AM_UIElement becomes moused over (hovered). Default implementation sets <see cref="IsMouseHovering"/> to true, calls <see cref="OnMouseOver"/> event, then calls this same method on the <see cref="Parent"/> element.
        /// <para/> Useful for changing visuals to indicate the element is interactable, as is the <see cref="OnMouseOver"/> event.
        /// <para/> Any code that needs to run as long as the element is hovered should use check <see cref="IsMouseHovering"/> in <see cref="Update(GameTime)"/>.
        /// <para/> <see cref="MouseOut(AM_UIMouseEvent)"/> will be called when it no longer hovered.
        /// </summary>
        public virtual void MouseOver(AM_UIMouseEvent evt) {
            IsMouseHovering = true;
            if (this.OnMouseOver != null)
                this.OnMouseOver(evt, this);

            if (Parent != null)
                Parent.MouseOver(evt);
        }

        /// <summary>
        /// Called once when this AM_UIElement is no longer moused over. Default implementation sets <see cref="IsMouseHovering"/> to false, calls <see cref="OnMouseOut"/> event, then calls this same method on the <see cref="Parent"/> element.
        /// <para/> Useful for changing visuals to indicate the element is no longer interactable, as is the <see cref="OnMouseOut"/> event.
        /// <para/> <see cref="MouseOver(AM_UIMouseEvent)"/> will be called when it is hovered once again.
        /// </summary>
        public virtual void MouseOut(AM_UIMouseEvent evt) {
            IsMouseHovering = false;
            if (this.OnMouseOut != null)
                this.OnMouseOut(evt, this);

            if (Parent != null)
                Parent.MouseOut(evt);
        }

        public virtual void ScrollWheel(AM_UIScrollWheelEvent evt) {
            if (this.OnScrollWheel != null)
                this.OnScrollWheel(evt, this);

            if (Parent != null)
                Parent.ScrollWheel(evt);
        }

        public void Activate() {
            if (!_isInitialized)
                Initialize();

            OnActivate();
            foreach (AM_UIElement element in Elements) {
                element.Activate();
            }
        }

        /// <summary>
        /// Called each time this element is activated, which is usually when a <see cref="UIState"/> is activated via <see cref="UserInterface.SetState(UIState)"/>. Use this to run code to update elements whenever the UI is toggled on.
        /// </summary>
        public virtual void OnActivate() {
        }

        [Conditional("DEBUG")]
        public void DrawDebugHitbox(BasicDebugDrawer drawer, float colorIntensity = 0f) {
            if (IsMouseHovering)
                colorIntensity += 0.1f;

            Color color = Main.hslToRgb(colorIntensity, colorIntensity, 0.5f);
            CalculatedStyle innerDimensions = GetInnerDimensions();
            drawer.DrawLine(innerDimensions.Position(), innerDimensions.Position() + new Vector2(innerDimensions.Width, 0f), 2f, color);
            drawer.DrawLine(innerDimensions.Position() + new Vector2(innerDimensions.Width, 0f), innerDimensions.Position() + new Vector2(innerDimensions.Width, innerDimensions.Height), 2f, color);
            drawer.DrawLine(innerDimensions.Position() + new Vector2(innerDimensions.Width, innerDimensions.Height), innerDimensions.Position() + new Vector2(0f, innerDimensions.Height), 2f, color);
            drawer.DrawLine(innerDimensions.Position() + new Vector2(0f, innerDimensions.Height), innerDimensions.Position(), 2f, color);
            foreach (AM_UIElement element in Elements) {
                _ = element;
            }
        }

        public void Deactivate() {
            OnDeactivate();
            foreach (AM_UIElement element in Elements) {
                element.Deactivate();
            }
        }

        public virtual void OnDeactivate() {
        }

        public void Initialize() {
            OnInitialize();
            _isInitialized = true;
        }

        /// <summary>
        /// Called before the first time this element is activated (see <see cref="OnActivate"/>). Use this method to create and append other AM_UIElement to this to build a UI.
        /// </summary>
        public virtual void OnInitialize() {
        }

        /// <inheritdoc cref="IComparable.CompareTo(object?)" path="//*[not(self::summary)]"/>
        /// <summary>
        /// <b>AM_UIElements specific docs:</b>
        /// <br/><br/> Used to order AM_UIElements in <see cref="UIList"/> (and <see cref="ModLoader.UI.Elements.UIGrid"/>) when using the default sort option. Another option for sorting UIList elements is to set <see cref="UIList.ManualSortMethod"/> and have the UIList decide how elements are sorted.
        /// <br/><br/> <b>Inherited IComparable.CompareTo docs:</b>
        /// <br/><br/> <inheritdoc cref="IComparable.CompareTo(object?)" path="/summary/node()"/>
        /// </summary>
        public virtual int CompareTo(object obj) => 0;

        public bool HasOnLeftClickEvents() => OnLeftClick != null;
        public bool HasOnLeftMouseDownEvents() => OnLeftMouseDown != null;
        public bool HasAnyLeftEvents() => HasOnLeftClickEvents() || HasOnLeftMouseDownEvents();

        public event MouseEvent OnMiddleMouseDown;
        public event MouseEvent OnMiddleMouseUp;
        public event MouseEvent OnMiddleClick;
        public event MouseEvent OnMiddleDoubleClick;
        public event MouseEvent OnXButton1MouseDown;
        public event MouseEvent OnXButton1MouseUp;
        public event MouseEvent OnXButton1Click;
        public event MouseEvent OnXButton1DoubleClick;
        public event MouseEvent OnXButton2MouseDown;
        public event MouseEvent OnXButton2MouseUp;
        public event MouseEvent OnXButton2Click;
        public event MouseEvent OnXButton2DoubleClick;

        public bool HasChild(AM_UIElement child) => Elements.Contains(child);

        public virtual void MiddleMouseDown(AM_UIMouseEvent evt) {
            OnMiddleMouseDown?.Invoke(evt, this);
            Parent?.MiddleMouseDown(evt);
        }

        public virtual void MiddleMouseUp(AM_UIMouseEvent evt) {
            OnMiddleMouseUp?.Invoke(evt, this);
            Parent?.MiddleMouseUp(evt);
        }

        public virtual void MiddleClick(AM_UIMouseEvent evt) {
            OnMiddleClick?.Invoke(evt, this);
            Parent?.MiddleClick(evt);
        }

        public virtual void MiddleDoubleClick(AM_UIMouseEvent evt) {
            OnMiddleDoubleClick?.Invoke(evt, this);
            Parent?.MiddleDoubleClick(evt);
        }

        public virtual void XButton1MouseDown(AM_UIMouseEvent evt) {
            OnXButton1MouseDown?.Invoke(evt, this);
            Parent?.XButton1MouseDown(evt);
        }

        public virtual void XButton1MouseUp(AM_UIMouseEvent evt) {
            OnXButton1MouseUp?.Invoke(evt, this);
            Parent?.XButton1MouseUp(evt);
        }

        public virtual void XButton1Click(AM_UIMouseEvent evt) {
            OnXButton1Click?.Invoke(evt, this);
            Parent?.XButton1Click(evt);
        }

        public virtual void XButton1DoubleClick(AM_UIMouseEvent evt) {
            OnXButton1DoubleClick?.Invoke(evt, this);
            Parent?.XButton1DoubleClick(evt);
        }

        public virtual void XButton2MouseDown(AM_UIMouseEvent evt) {
            OnXButton2MouseDown?.Invoke(evt, this);
            Parent?.XButton2MouseDown(evt);
        }

        public virtual void XButton2MouseUp(AM_UIMouseEvent evt) {
            OnXButton2MouseUp?.Invoke(evt, this);
            Parent?.XButton2MouseUp(evt);
        }

        public virtual void XButton2Click(AM_UIMouseEvent evt) {
            OnXButton2Click?.Invoke(evt, this);
            Parent?.XButton2Click(evt);
        }

        public virtual void XButton2DoubleClick(AM_UIMouseEvent evt) {
            OnXButton2DoubleClick?.Invoke(evt, this);
            Parent?.XButton2DoubleClick(evt);
        }
    }
}