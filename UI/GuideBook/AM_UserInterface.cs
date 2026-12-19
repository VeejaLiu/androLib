using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using ReLogic.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.GameInput;
using Terraria.UI;
using Terraria;

namespace androLib.UI.GuideBook {
    public partial class AM_UserInterface {
        private delegate void MouseElementEvent(AM_UIElement element, AM_UIMouseEvent evt);

        private class InputPointerCache {
            public double LastTimeDown;
            public bool WasDown;
            public AM_UIElement LastDown;
            public AM_UIElement LastClicked;
            public MouseElementEvent MouseDownEvent;
            public MouseElementEvent MouseUpEvent;
            public MouseElementEvent ClickEvent;
            public MouseElementEvent DoubleClickEvent;

            public void Clear() {
                LastClicked = null;
                LastDown = null;
                LastTimeDown = 0.0;
            }
        }

        private const double DOUBLE_CLICK_TIME = 500.0;
        private const double STATE_CHANGE_CLICK_DISABLE_TIME = 200.0;
        private const int MAX_HISTORY_SIZE = 32;
        private const int HISTORY_PRUNE_SIZE = 4;
        public static AM_UserInterface ActiveInstance = new AM_UserInterface();
        private List<AM_UIState> _history = new List<AM_UIState>();
        private InputPointerCache LeftMouse = new InputPointerCache {
            MouseDownEvent = delegate (AM_UIElement element, AM_UIMouseEvent evt) {
                element.LeftMouseDown(evt);
            },
            MouseUpEvent = delegate (AM_UIElement element, AM_UIMouseEvent evt) {
                element.LeftMouseUp(evt);
            },
            ClickEvent = delegate (AM_UIElement element, AM_UIMouseEvent evt) {
                element.LeftClick(evt);
            },
            DoubleClickEvent = delegate (AM_UIElement element, AM_UIMouseEvent evt) {
                element.LeftDoubleClick(evt);
            }
        };
        private InputPointerCache RightMouse = new InputPointerCache {
            MouseDownEvent = delegate (AM_UIElement element, AM_UIMouseEvent evt) {
                element.RightMouseDown(evt);
            },
            MouseUpEvent = delegate (AM_UIElement element, AM_UIMouseEvent evt) {
                element.RightMouseUp(evt);
            },
            ClickEvent = delegate (AM_UIElement element, AM_UIMouseEvent evt) {
                element.RightClick(evt);
            },
            DoubleClickEvent = delegate (AM_UIElement element, AM_UIMouseEvent evt) {
                element.RightDoubleClick(evt);
            }
        };
        private InputPointerCache MiddleMouse = new InputPointerCache {
            MouseDownEvent = (element, evt) => element.MiddleMouseDown(evt),
            MouseUpEvent = (element, evt) => element.MiddleMouseUp(evt),
            ClickEvent = (element, evt) => element.MiddleClick(evt),
            DoubleClickEvent = (element, evt) => element.MiddleDoubleClick(evt)
        };
        private InputPointerCache XButton1Mouse = new InputPointerCache {
            MouseDownEvent = (element, evt) => element.XButton1MouseDown(evt),
            MouseUpEvent = (element, evt) => element.XButton1MouseUp(evt),
            ClickEvent = (element, evt) => element.XButton1Click(evt),
            DoubleClickEvent = (element, evt) => element.XButton1DoubleClick(evt)
        };
        private InputPointerCache XButton2Mouse = new InputPointerCache {
            MouseDownEvent = (element, evt) => element.XButton2MouseDown(evt),
            MouseUpEvent = (element, evt) => element.XButton2MouseUp(evt),
            ClickEvent = (element, evt) => element.XButton2Click(evt),
            DoubleClickEvent = (element, evt) => element.XButton2DoubleClick(evt)
        };
        public Vector2 MousePosition;
        private AM_UIElement _lastElementHover;
        private double _clickDisabledTimeRemaining;
        private bool _isStateDirty;
        public bool IsVisible;
        private AM_UIState _currentState;

        public AM_UIState CurrentState => _currentState;

        public void ClearPointers() {
            LeftMouse.Clear();
            RightMouse.Clear();
            MiddleMouse.Clear();
            XButton1Mouse.Clear();
            XButton2Mouse.Clear();
        }

        public void ResetLasts() {
            if (_lastElementHover != null)
                _lastElementHover.MouseOut(new AM_UIMouseEvent(_lastElementHover, MousePosition));

            ClearPointers();
            _lastElementHover = null;
        }

        public void EscapeElements() {
            ResetLasts();
        }

        public AM_UserInterface() {
            ActiveInstance = this;
        }

        public void Use() {
            if (ActiveInstance != this) {
                ActiveInstance = this;
                Recalculate();
            }
            else {
                ActiveInstance = this;
            }
        }

        private void ImmediatelyUpdateInputPointers() {
            LeftMouse.WasDown = Main.mouseLeft;
            RightMouse.WasDown = Main.mouseRight;
            MiddleMouse.WasDown = Main.mouseMiddle;
            XButton1Mouse.WasDown = Main.mouseXButton1;
            XButton2Mouse.WasDown = Main.mouseXButton2;
        }

        private void ResetState() {
            if (!Main.dedServ) {
                GetMousePosition();
                ImmediatelyUpdateInputPointers();
                if (_lastElementHover != null)
                    _lastElementHover.MouseOut(new AM_UIMouseEvent(_lastElementHover, MousePosition));
            }

            ClearPointers();
            _lastElementHover = null;
            _clickDisabledTimeRemaining = Math.Max(_clickDisabledTimeRemaining, 200.0);
        }

        private void GetMousePosition() {
            MousePosition = new Vector2(Main.mouseX, Main.mouseY);
        }

        public void Update(GameTime time) {
            if (_currentState == null)
                return;

            GetMousePosition();
            AM_UIElement uIElement = (Main.hasFocus ? _currentState.GetElementAt(MousePosition) : null);
            _clickDisabledTimeRemaining = Math.Max(0.0, _clickDisabledTimeRemaining - time.ElapsedGameTime.TotalMilliseconds);
            bool num = _clickDisabledTimeRemaining > 0.0;

            try {
                Update_Inner(time, uIElement, ref num);
            }
            catch {
                throw;
            }
            finally {
                Update_End(time);
            }
        }

        // A split to add a try-catch-finally block without indentation issues.
        private void Update_Inner(GameTime time, AM_UIElement uIElement, ref bool num) {
            if (uIElement != _lastElementHover) {
                if (_lastElementHover != null)
                    _lastElementHover.MouseOut(new AM_UIMouseEvent(_lastElementHover, MousePosition));

                uIElement?.MouseOver(new AM_UIMouseEvent(uIElement, MousePosition));
                _lastElementHover = uIElement;
            }

            if (!num) {
                HandleClick(LeftMouse, time, Main.mouseLeft && Main.hasFocus, uIElement);
                HandleClick(RightMouse, time, Main.mouseRight && Main.hasFocus, uIElement);
                HandleClick(MiddleMouse, time, Main.mouseMiddle && Main.hasFocus, uIElement);
                HandleClick(XButton1Mouse, time, Main.mouseXButton1 && Main.hasFocus, uIElement);
                HandleClick(XButton2Mouse, time, Main.mouseXButton2 && Main.hasFocus, uIElement);
            }

            if (PlayerInput.ScrollWheelDeltaForUI != 0) {
                uIElement?.ScrollWheel(new AM_UIScrollWheelEvent(uIElement, MousePosition, PlayerInput.ScrollWheelDeltaForUI));
                // Moved to after SystemHooks.UpdateUI(gameTime);
                /*
                PlayerInput.ScrollWheelDeltaForUI = 0;
                */
            }
        }

        // Another split, to be called in 'finally'.
        private void Update_End(GameTime time) {
            if (_currentState != null)
                _currentState.Update(time);
        }

        private void HandleClick(InputPointerCache cache, GameTime time, bool isDown, AM_UIElement mouseElement) {
            if (isDown && !cache.WasDown && mouseElement != null) {
                cache.LastDown = mouseElement;
                cache.MouseDownEvent(mouseElement, new AM_UIMouseEvent(mouseElement, MousePosition));
                if (cache.LastClicked == mouseElement && time.TotalGameTime.TotalMilliseconds - cache.LastTimeDown < 500.0) {
                    cache.DoubleClickEvent(mouseElement, new AM_UIMouseEvent(mouseElement, MousePosition));
                    cache.LastClicked = null;
                }

                cache.LastTimeDown = time.TotalGameTime.TotalMilliseconds;
            }
            else if (!isDown && cache.WasDown && cache.LastDown != null) {
                AM_UIElement lastDown = cache.LastDown;
                if (lastDown.ContainsPoint(MousePosition)) {
                    cache.ClickEvent(lastDown, new AM_UIMouseEvent(lastDown, MousePosition));
                    cache.LastClicked = cache.LastDown;
                }

                cache.MouseUpEvent(lastDown, new AM_UIMouseEvent(lastDown, MousePosition));
                cache.LastDown = null;
            }

            cache.WasDown = isDown;
        }

        public void Draw(SpriteBatch spriteBatch, GameTime time) {
            Use();
            if (_currentState != null) {
                if (_isStateDirty) {
                    _currentState.Recalculate();
                    _isStateDirty = false;
                }

                _currentState.Draw(spriteBatch);
            }
        }

        public void DrawDebugHitbox(BasicDebugDrawer drawer) {
            _ = _currentState;
        }

        public void SetState(AM_UIState state) {
            if (state == _currentState)
                return;

            if (state != null)
                AddToHistory(state);

            if (_currentState != null) {
                if (_lastElementHover != null)
                    _lastElementHover.MouseOut(new AM_UIMouseEvent(_lastElementHover, MousePosition));

                _currentState.Deactivate();
            }

            _currentState = state;
            ResetState();
            if (state != null) {
                _isStateDirty = true;
                state.Activate();
                state.Recalculate();
            }
        }

        public void GoBack() {
            if (_history.Count >= 2) {
                AM_UIState state = _history[_history.Count - 2];
                _history.RemoveRange(_history.Count - 2, 2);
                SetState(state);
            }
        }

        private void AddToHistory(AM_UIState state) {
            _history.Add(state);
            if (_history.Count > 32)
                _history.RemoveRange(0, 4);
        }

        public void Recalculate() {
            if (_currentState != null)
                _currentState.Recalculate();
        }

        public CalculatedStyle GetDimensions() {
            Vector2 originalScreenSize = PlayerInput.OriginalScreenSize;
            return new CalculatedStyle(0f, 0f, originalScreenSize.X / Main.UIScale, originalScreenSize.Y / Main.UIScale);
        }

        internal void RefreshState() {
            if (_currentState != null)
                _currentState.Deactivate();

            ResetState();
            _currentState.Activate();
            _currentState.Recalculate();
        }

        public bool IsElementUnderMouse() {
            if (IsVisible && _lastElementHover != null)
                return !(_lastElementHover is AM_UIState);

            return false;
        }
    }
}