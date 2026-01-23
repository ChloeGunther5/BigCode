namespace FastReport.DevComponents.DotNetBar.Touch
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Runtime.InteropServices;
    using System.Threading;
    using System.Windows.Forms;

    public class TouchHandler
    {
        private EventHandler<GestureEventArgs> PanBegin;
        private EventHandler<GestureEventArgs> PanEnd;
        private EventHandler<GestureEventArgs> Pan;
        private EventHandler<GestureEventArgs> Begin;
        private EventHandler<GestureEventArgs> End;
        private EventHandler<GestureEventArgs> PressAndTap;
        private EventHandler<GestureEventArgs> RotateBegin;
        private EventHandler<GestureEventArgs> Rotate;
        private EventHandler<GestureEventArgs> RotateEnd;
        private EventHandler<GestureEventArgs> TwoFingerTap;
        private EventHandler<GestureEventArgs> ZoomBegin;
        private EventHandler<GestureEventArgs> Zoom;
        private EventHandler<GestureEventArgs> ZoomEnd;
        private EventHandler<TouchEventArgs> TouchDown;
        private EventHandler<TouchEventArgs> TouchUp;
        private EventHandler<TouchEventArgs> TouchMove;
        private Control _ParentControl;
        private eTouchHandlerType _HandlerType;
        private IntPtr _originalWindowProcId;
        private FastReport.DevComponents.DotNetBar.Touch.WinApi.WindowProcDelegate _windowProcDelegate;
        private GestureEventArgs _LastBeginEventArgs;
        private GestureEventArgs _LastEventArgs;
        private bool _DisablePalmRejection;
        private float _DpiX;
        private float _DpiY;

        public event EventHandler<GestureEventArgs> Begin
        {
            add
            {
                EventHandler<GestureEventArgs> begin = this.Begin;
                while (true)
                {
                    EventHandler<GestureEventArgs> comparand = begin;
                    EventHandler<GestureEventArgs> handler3 = comparand + value;
                    begin = Interlocked.CompareExchange<EventHandler<GestureEventArgs>>(ref this.Begin, handler3, comparand);
                    if (ReferenceEquals(begin, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler<GestureEventArgs> begin = this.Begin;
                while (true)
                {
                    EventHandler<GestureEventArgs> comparand = begin;
                    EventHandler<GestureEventArgs> handler3 = comparand - value;
                    begin = Interlocked.CompareExchange<EventHandler<GestureEventArgs>>(ref this.Begin, handler3, comparand);
                    if (ReferenceEquals(begin, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event EventHandler<GestureEventArgs> End
        {
            add
            {
                EventHandler<GestureEventArgs> end = this.End;
                while (true)
                {
                    EventHandler<GestureEventArgs> comparand = end;
                    EventHandler<GestureEventArgs> handler3 = comparand + value;
                    end = Interlocked.CompareExchange<EventHandler<GestureEventArgs>>(ref this.End, handler3, comparand);
                    if (ReferenceEquals(end, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler<GestureEventArgs> end = this.End;
                while (true)
                {
                    EventHandler<GestureEventArgs> comparand = end;
                    EventHandler<GestureEventArgs> handler3 = comparand - value;
                    end = Interlocked.CompareExchange<EventHandler<GestureEventArgs>>(ref this.End, handler3, comparand);
                    if (ReferenceEquals(end, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event EventHandler<GestureEventArgs> Pan
        {
            add
            {
                EventHandler<GestureEventArgs> pan = this.Pan;
                while (true)
                {
                    EventHandler<GestureEventArgs> comparand = pan;
                    EventHandler<GestureEventArgs> handler3 = comparand + value;
                    pan = Interlocked.CompareExchange<EventHandler<GestureEventArgs>>(ref this.Pan, handler3, comparand);
                    if (ReferenceEquals(pan, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler<GestureEventArgs> pan = this.Pan;
                while (true)
                {
                    EventHandler<GestureEventArgs> comparand = pan;
                    EventHandler<GestureEventArgs> handler3 = comparand - value;
                    pan = Interlocked.CompareExchange<EventHandler<GestureEventArgs>>(ref this.Pan, handler3, comparand);
                    if (ReferenceEquals(pan, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event EventHandler<GestureEventArgs> PanBegin
        {
            add
            {
                EventHandler<GestureEventArgs> panBegin = this.PanBegin;
                while (true)
                {
                    EventHandler<GestureEventArgs> comparand = panBegin;
                    EventHandler<GestureEventArgs> handler3 = comparand + value;
                    panBegin = Interlocked.CompareExchange<EventHandler<GestureEventArgs>>(ref this.PanBegin, handler3, comparand);
                    if (ReferenceEquals(panBegin, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler<GestureEventArgs> panBegin = this.PanBegin;
                while (true)
                {
                    EventHandler<GestureEventArgs> comparand = panBegin;
                    EventHandler<GestureEventArgs> handler3 = comparand - value;
                    panBegin = Interlocked.CompareExchange<EventHandler<GestureEventArgs>>(ref this.PanBegin, handler3, comparand);
                    if (ReferenceEquals(panBegin, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event EventHandler<GestureEventArgs> PanEnd
        {
            add
            {
                EventHandler<GestureEventArgs> panEnd = this.PanEnd;
                while (true)
                {
                    EventHandler<GestureEventArgs> comparand = panEnd;
                    EventHandler<GestureEventArgs> handler3 = comparand + value;
                    panEnd = Interlocked.CompareExchange<EventHandler<GestureEventArgs>>(ref this.PanEnd, handler3, comparand);
                    if (ReferenceEquals(panEnd, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler<GestureEventArgs> panEnd = this.PanEnd;
                while (true)
                {
                    EventHandler<GestureEventArgs> comparand = panEnd;
                    EventHandler<GestureEventArgs> handler3 = comparand - value;
                    panEnd = Interlocked.CompareExchange<EventHandler<GestureEventArgs>>(ref this.PanEnd, handler3, comparand);
                    if (ReferenceEquals(panEnd, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event EventHandler<GestureEventArgs> PressAndTap
        {
            add
            {
                EventHandler<GestureEventArgs> pressAndTap = this.PressAndTap;
                while (true)
                {
                    EventHandler<GestureEventArgs> comparand = pressAndTap;
                    EventHandler<GestureEventArgs> handler3 = comparand + value;
                    pressAndTap = Interlocked.CompareExchange<EventHandler<GestureEventArgs>>(ref this.PressAndTap, handler3, comparand);
                    if (ReferenceEquals(pressAndTap, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler<GestureEventArgs> pressAndTap = this.PressAndTap;
                while (true)
                {
                    EventHandler<GestureEventArgs> comparand = pressAndTap;
                    EventHandler<GestureEventArgs> handler3 = comparand - value;
                    pressAndTap = Interlocked.CompareExchange<EventHandler<GestureEventArgs>>(ref this.PressAndTap, handler3, comparand);
                    if (ReferenceEquals(pressAndTap, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event EventHandler<GestureEventArgs> Rotate
        {
            add
            {
                EventHandler<GestureEventArgs> rotate = this.Rotate;
                while (true)
                {
                    EventHandler<GestureEventArgs> comparand = rotate;
                    EventHandler<GestureEventArgs> handler3 = comparand + value;
                    rotate = Interlocked.CompareExchange<EventHandler<GestureEventArgs>>(ref this.Rotate, handler3, comparand);
                    if (ReferenceEquals(rotate, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler<GestureEventArgs> rotate = this.Rotate;
                while (true)
                {
                    EventHandler<GestureEventArgs> comparand = rotate;
                    EventHandler<GestureEventArgs> handler3 = comparand - value;
                    rotate = Interlocked.CompareExchange<EventHandler<GestureEventArgs>>(ref this.Rotate, handler3, comparand);
                    if (ReferenceEquals(rotate, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event EventHandler<GestureEventArgs> RotateBegin
        {
            add
            {
                EventHandler<GestureEventArgs> rotateBegin = this.RotateBegin;
                while (true)
                {
                    EventHandler<GestureEventArgs> comparand = rotateBegin;
                    EventHandler<GestureEventArgs> handler3 = comparand + value;
                    rotateBegin = Interlocked.CompareExchange<EventHandler<GestureEventArgs>>(ref this.RotateBegin, handler3, comparand);
                    if (ReferenceEquals(rotateBegin, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler<GestureEventArgs> rotateBegin = this.RotateBegin;
                while (true)
                {
                    EventHandler<GestureEventArgs> comparand = rotateBegin;
                    EventHandler<GestureEventArgs> handler3 = comparand - value;
                    rotateBegin = Interlocked.CompareExchange<EventHandler<GestureEventArgs>>(ref this.RotateBegin, handler3, comparand);
                    if (ReferenceEquals(rotateBegin, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event EventHandler<GestureEventArgs> RotateEnd
        {
            add
            {
                EventHandler<GestureEventArgs> rotateEnd = this.RotateEnd;
                while (true)
                {
                    EventHandler<GestureEventArgs> comparand = rotateEnd;
                    EventHandler<GestureEventArgs> handler3 = comparand + value;
                    rotateEnd = Interlocked.CompareExchange<EventHandler<GestureEventArgs>>(ref this.RotateEnd, handler3, comparand);
                    if (ReferenceEquals(rotateEnd, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler<GestureEventArgs> rotateEnd = this.RotateEnd;
                while (true)
                {
                    EventHandler<GestureEventArgs> comparand = rotateEnd;
                    EventHandler<GestureEventArgs> handler3 = comparand - value;
                    rotateEnd = Interlocked.CompareExchange<EventHandler<GestureEventArgs>>(ref this.RotateEnd, handler3, comparand);
                    if (ReferenceEquals(rotateEnd, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event EventHandler<TouchEventArgs> TouchDown
        {
            add
            {
                EventHandler<TouchEventArgs> touchDown = this.TouchDown;
                while (true)
                {
                    EventHandler<TouchEventArgs> comparand = touchDown;
                    EventHandler<TouchEventArgs> handler3 = comparand + value;
                    touchDown = Interlocked.CompareExchange<EventHandler<TouchEventArgs>>(ref this.TouchDown, handler3, comparand);
                    if (ReferenceEquals(touchDown, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler<TouchEventArgs> touchDown = this.TouchDown;
                while (true)
                {
                    EventHandler<TouchEventArgs> comparand = touchDown;
                    EventHandler<TouchEventArgs> handler3 = comparand - value;
                    touchDown = Interlocked.CompareExchange<EventHandler<TouchEventArgs>>(ref this.TouchDown, handler3, comparand);
                    if (ReferenceEquals(touchDown, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event EventHandler<TouchEventArgs> TouchMove
        {
            add
            {
                EventHandler<TouchEventArgs> touchMove = this.TouchMove;
                while (true)
                {
                    EventHandler<TouchEventArgs> comparand = touchMove;
                    EventHandler<TouchEventArgs> handler3 = comparand + value;
                    touchMove = Interlocked.CompareExchange<EventHandler<TouchEventArgs>>(ref this.TouchMove, handler3, comparand);
                    if (ReferenceEquals(touchMove, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler<TouchEventArgs> touchMove = this.TouchMove;
                while (true)
                {
                    EventHandler<TouchEventArgs> comparand = touchMove;
                    EventHandler<TouchEventArgs> handler3 = comparand - value;
                    touchMove = Interlocked.CompareExchange<EventHandler<TouchEventArgs>>(ref this.TouchMove, handler3, comparand);
                    if (ReferenceEquals(touchMove, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event EventHandler<TouchEventArgs> TouchUp
        {
            add
            {
                EventHandler<TouchEventArgs> touchUp = this.TouchUp;
                while (true)
                {
                    EventHandler<TouchEventArgs> comparand = touchUp;
                    EventHandler<TouchEventArgs> handler3 = comparand + value;
                    touchUp = Interlocked.CompareExchange<EventHandler<TouchEventArgs>>(ref this.TouchUp, handler3, comparand);
                    if (ReferenceEquals(touchUp, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler<TouchEventArgs> touchUp = this.TouchUp;
                while (true)
                {
                    EventHandler<TouchEventArgs> comparand = touchUp;
                    EventHandler<TouchEventArgs> handler3 = comparand - value;
                    touchUp = Interlocked.CompareExchange<EventHandler<TouchEventArgs>>(ref this.TouchUp, handler3, comparand);
                    if (ReferenceEquals(touchUp, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event EventHandler<GestureEventArgs> TwoFingerTap
        {
            add
            {
                EventHandler<GestureEventArgs> twoFingerTap = this.TwoFingerTap;
                while (true)
                {
                    EventHandler<GestureEventArgs> comparand = twoFingerTap;
                    EventHandler<GestureEventArgs> handler3 = comparand + value;
                    twoFingerTap = Interlocked.CompareExchange<EventHandler<GestureEventArgs>>(ref this.TwoFingerTap, handler3, comparand);
                    if (ReferenceEquals(twoFingerTap, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler<GestureEventArgs> twoFingerTap = this.TwoFingerTap;
                while (true)
                {
                    EventHandler<GestureEventArgs> comparand = twoFingerTap;
                    EventHandler<GestureEventArgs> handler3 = comparand - value;
                    twoFingerTap = Interlocked.CompareExchange<EventHandler<GestureEventArgs>>(ref this.TwoFingerTap, handler3, comparand);
                    if (ReferenceEquals(twoFingerTap, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event EventHandler<GestureEventArgs> Zoom
        {
            add
            {
                EventHandler<GestureEventArgs> zoom = this.Zoom;
                while (true)
                {
                    EventHandler<GestureEventArgs> comparand = zoom;
                    EventHandler<GestureEventArgs> handler3 = comparand + value;
                    zoom = Interlocked.CompareExchange<EventHandler<GestureEventArgs>>(ref this.Zoom, handler3, comparand);
                    if (ReferenceEquals(zoom, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler<GestureEventArgs> zoom = this.Zoom;
                while (true)
                {
                    EventHandler<GestureEventArgs> comparand = zoom;
                    EventHandler<GestureEventArgs> handler3 = comparand - value;
                    zoom = Interlocked.CompareExchange<EventHandler<GestureEventArgs>>(ref this.Zoom, handler3, comparand);
                    if (ReferenceEquals(zoom, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event EventHandler<GestureEventArgs> ZoomBegin
        {
            add
            {
                EventHandler<GestureEventArgs> zoomBegin = this.ZoomBegin;
                while (true)
                {
                    EventHandler<GestureEventArgs> comparand = zoomBegin;
                    EventHandler<GestureEventArgs> handler3 = comparand + value;
                    zoomBegin = Interlocked.CompareExchange<EventHandler<GestureEventArgs>>(ref this.ZoomBegin, handler3, comparand);
                    if (ReferenceEquals(zoomBegin, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler<GestureEventArgs> zoomBegin = this.ZoomBegin;
                while (true)
                {
                    EventHandler<GestureEventArgs> comparand = zoomBegin;
                    EventHandler<GestureEventArgs> handler3 = comparand - value;
                    zoomBegin = Interlocked.CompareExchange<EventHandler<GestureEventArgs>>(ref this.ZoomBegin, handler3, comparand);
                    if (ReferenceEquals(zoomBegin, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event EventHandler<GestureEventArgs> ZoomEnd
        {
            add
            {
                EventHandler<GestureEventArgs> zoomEnd = this.ZoomEnd;
                while (true)
                {
                    EventHandler<GestureEventArgs> comparand = zoomEnd;
                    EventHandler<GestureEventArgs> handler3 = comparand + value;
                    zoomEnd = Interlocked.CompareExchange<EventHandler<GestureEventArgs>>(ref this.ZoomEnd, handler3, comparand);
                    if (ReferenceEquals(zoomEnd, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler<GestureEventArgs> zoomEnd = this.ZoomEnd;
                while (true)
                {
                    EventHandler<GestureEventArgs> comparand = zoomEnd;
                    EventHandler<GestureEventArgs> handler3 = comparand - value;
                    zoomEnd = Interlocked.CompareExchange<EventHandler<GestureEventArgs>>(ref this.ZoomEnd, handler3, comparand);
                    if (ReferenceEquals(zoomEnd, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public TouchHandler(Control parentControl) : this(parentControl, eTouchHandlerType.Gesture)
        {
        }

        public TouchHandler(Control parentControl, eTouchHandlerType handlerType)
        {
            this._HandlerType = eTouchHandlerType.Gesture;
            this._ParentControl = parentControl;
            this._HandlerType = handlerType;
            if (IsTouchEnabled)
            {
                this._ParentControl.HandleCreated += new EventHandler(this.ParentControlHandleCreated);
                if (this._ParentControl.IsHandleCreated)
                {
                    this.Initialize();
                }
            }
        }

        private IEnumerable<TouchEventArgs> DecodeMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam, float dpiX, float dpiY)
        {
            int cInputs = FastReport.DevComponents.DotNetBar.Touch.WinApi.LoWord(FastReport.DevComponents.DotNetBar.WinApi.ToInt(wParam));
            FastReport.DevComponents.DotNetBar.Touch.WinApi.TOUCHINPUT[] pInputs = new FastReport.DevComponents.DotNetBar.Touch.WinApi.TOUCHINPUT[cInputs];
            if (!FastReport.DevComponents.DotNetBar.Touch.WinApi.GetTouchInputInfo(lParam, cInputs, pInputs, Marshal.SizeOf(pInputs[0])))
            {
                throw new Exception("Error calling GetTouchInputInfo API");
            }
            int index = 0;
            while (true)
            {
                if (index >= cInputs)
                {
                    yield break;
                }
                TouchEventArgs iteratorVariable3 = new TouchEventArgs(this, dpiX, dpiY, ref pInputs[index]);
                yield return iteratorVariable3;
                index++;
            }
        }

        private static uint GetGestureEventId(uint dwID, uint dwFlags) => 
            (dwID << 3) + (((dwID == 6) || ((dwID == 7) || ((dwID == 1) || (dwID == 2)))) ? 0 : (dwFlags & 5));

        private void Initialize()
        {
            if (!this.RegisterTouchWindow())
            {
                throw new NotSupportedException("Cannot register window");
            }
            this._windowProcDelegate = new FastReport.DevComponents.DotNetBar.Touch.WinApi.WindowProcDelegate(this.WindowProc);
            this._originalWindowProcId = (IntPtr.Size == 4) ? FastReport.DevComponents.DotNetBar.Touch.WinApi.SubclassWindow(this._ParentControl.Handle, -4, this._windowProcDelegate) : FastReport.DevComponents.DotNetBar.Touch.WinApi.SubclassWindow64(this._ParentControl.Handle, -4, this._windowProcDelegate);
            using (Graphics graphics = Graphics.FromHwnd(this._ParentControl.Handle))
            {
                this.DpiX = graphics.DpiX;
                this.DpiY = graphics.DpiY;
            }
        }

        protected virtual void OnBegin(GestureEventArgs e)
        {
            EventHandler<GestureEventArgs> begin = this.Begin;
            if (begin != null)
            {
                begin(this, e);
            }
        }

        protected virtual void OnEnd(GestureEventArgs e)
        {
            EventHandler<GestureEventArgs> end = this.End;
            if (end != null)
            {
                end(this, e);
            }
        }

        protected virtual void OnPan(GestureEventArgs e)
        {
            EventHandler<GestureEventArgs> pan = this.Pan;
            if (pan != null)
            {
                pan(this, e);
            }
        }

        protected virtual void OnPanBegin(GestureEventArgs e)
        {
            EventHandler<GestureEventArgs> panBegin = this.PanBegin;
            if (panBegin != null)
            {
                panBegin(this, e);
            }
        }

        protected virtual void OnPanEnd(GestureEventArgs e)
        {
            EventHandler<GestureEventArgs> panEnd = this.PanEnd;
            if (panEnd != null)
            {
                panEnd(this, e);
            }
        }

        protected virtual void OnPressAndTap(GestureEventArgs e)
        {
            EventHandler<GestureEventArgs> pressAndTap = this.PressAndTap;
            if (pressAndTap != null)
            {
                pressAndTap(this, e);
            }
        }

        protected virtual void OnRotate(GestureEventArgs e)
        {
            EventHandler<GestureEventArgs> rotate = this.Rotate;
            if (rotate != null)
            {
                rotate(this, e);
            }
        }

        protected virtual void OnRotateBegin(GestureEventArgs e)
        {
            EventHandler<GestureEventArgs> rotateBegin = this.RotateBegin;
            if (rotateBegin != null)
            {
                rotateBegin(this, e);
            }
        }

        protected virtual void OnRotateEnd(GestureEventArgs e)
        {
            EventHandler<GestureEventArgs> rotateEnd = this.RotateEnd;
            if (rotateEnd != null)
            {
                rotateEnd(this, e);
            }
        }

        protected virtual void OnTouchDown(TouchEventArgs e)
        {
            EventHandler<TouchEventArgs> touchDown = this.TouchDown;
            if (touchDown != null)
            {
                touchDown(this, e);
            }
        }

        protected virtual void OnTouchMove(TouchEventArgs e)
        {
            EventHandler<TouchEventArgs> touchMove = this.TouchMove;
            if (touchMove != null)
            {
                touchMove(this, e);
            }
        }

        protected virtual void OnTouchUp(TouchEventArgs e)
        {
            EventHandler<TouchEventArgs> touchUp = this.TouchUp;
            if (touchUp != null)
            {
                touchUp(this, e);
            }
        }

        protected virtual void OnTwoFingerTap(GestureEventArgs e)
        {
            EventHandler<GestureEventArgs> twoFingerTap = this.TwoFingerTap;
            if (twoFingerTap != null)
            {
                twoFingerTap(this, e);
            }
        }

        protected virtual void OnZoom(GestureEventArgs e)
        {
            EventHandler<GestureEventArgs> zoom = this.Zoom;
            if (zoom != null)
            {
                zoom(this, e);
            }
        }

        protected virtual void OnZoomBegin(GestureEventArgs e)
        {
            EventHandler<GestureEventArgs> zoomBegin = this.ZoomBegin;
            if (zoomBegin != null)
            {
                zoomBegin(this, e);
            }
        }

        protected virtual void OnZoomEnd(GestureEventArgs e)
        {
            EventHandler<GestureEventArgs> zoomEnd = this.ZoomEnd;
            if (zoomEnd != null)
            {
                zoomEnd(this, e);
            }
        }

        private void ParentControlHandleCreated(object sender, EventArgs e)
        {
            this.Initialize();
        }

        private bool RegisterTouchWindow()
        {
            bool flag = false;
            if (((short) (this._HandlerType & eTouchHandlerType.Gesture)) == 1)
            {
                FastReport.DevComponents.DotNetBar.Touch.WinApi.GESTURECONFIG[] pGestureConfig = new FastReport.DevComponents.DotNetBar.Touch.WinApi.GESTURECONFIG[] { new FastReport.DevComponents.DotNetBar.Touch.WinApi.GESTURECONFIG(0, 1, 0) };
                flag = FastReport.DevComponents.DotNetBar.Touch.WinApi.SetGestureConfig(this._ParentControl.Handle, 0, 1, pGestureConfig, (uint) Marshal.SizeOf(typeof(FastReport.DevComponents.DotNetBar.Touch.WinApi.GESTURECONFIG)));
            }
            if (((short) (this._HandlerType & eTouchHandlerType.Touch)) == 2)
            {
                flag |= FastReport.DevComponents.DotNetBar.Touch.WinApi.RegisterTouchWindow(this._ParentControl.Handle, this._DisablePalmRejection ? FastReport.DevComponents.DotNetBar.Touch.WinApi.TouchWindowFlag.WantPalm : ((FastReport.DevComponents.DotNetBar.Touch.WinApi.TouchWindowFlag) 0));
            }
            return flag;
        }

        public void Release()
        {
            this._ParentControl.HandleCreated -= new EventHandler(this.ParentControlHandleCreated);
            if (this._ParentControl.IsHandleCreated && (!this._ParentControl.IsDisposed && (this._originalWindowProcId != IntPtr.Zero)))
            {
                if (IntPtr.Size != 4)
                {
                    FastReport.DevComponents.DotNetBar.Touch.WinApi.SubclassWindow64(this._ParentControl.Handle, -4, this._originalWindowProcId);
                }
                else
                {
                    FastReport.DevComponents.DotNetBar.Touch.WinApi.SubclassWindow(this._ParentControl.Handle, -4, this._originalWindowProcId);
                }
                this._originalWindowProcId = IntPtr.Zero;
            }
        }

        private uint WindowProc(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam)
        {
            if ((msg == 0x240) && (((short) (this._HandlerType & eTouchHandlerType.Touch)) == 2))
            {
                bool flag = false;
                foreach (TouchEventArgs args in this.DecodeMessage(hWnd, msg, wParam, lParam, this.DpiX, this.DpiY))
                {
                    if (args.IsTouchDown)
                    {
                        this.OnTouchDown(args);
                    }
                    if (args.IsTouchMove)
                    {
                        this.OnTouchMove(args);
                    }
                    if (args.IsTouchUp)
                    {
                        this.OnTouchUp(args);
                    }
                    flag |= args.Handled;
                }
                if (flag)
                {
                    FastReport.DevComponents.DotNetBar.Touch.WinApi.CloseTouchInputHandle(lParam);
                    return 1;
                }
            }
            if (msg != 0x119L)
            {
                return FastReport.DevComponents.DotNetBar.Touch.WinApi.CallWindowProc(this._originalWindowProcId, hWnd, msg, wParam, lParam);
            }
            FastReport.DevComponents.DotNetBar.Touch.WinApi.GESTUREINFO pGestureInfo = new FastReport.DevComponents.DotNetBar.Touch.WinApi.GESTUREINFO {
                cbSize = (uint) Marshal.SizeOf(typeof(FastReport.DevComponents.DotNetBar.Touch.WinApi.GESTUREINFO))
            };
            if (!FastReport.DevComponents.DotNetBar.Touch.WinApi.GetGestureInfo(lParam, ref pGestureInfo))
            {
                throw new Exception("Cannot retrieve gesture information");
            }
            GestureEventArgs e = new GestureEventArgs(this, ref pGestureInfo);
            try
            {
                uint gestureEventId = GetGestureEventId(pGestureInfo.dwID, pGestureInfo.dwFlags);
                if (gestureEventId == GestureEventId.Begin)
                {
                    this.OnBegin(e);
                }
                else if (gestureEventId == GestureEventId.End)
                {
                    this.OnEnd(e);
                }
                else if (gestureEventId == GestureEventId.Pan)
                {
                    this.OnPan(e);
                }
                else if (gestureEventId == GestureEventId.PanBegin)
                {
                    this.OnPanBegin(e);
                }
                else if (gestureEventId == GestureEventId.PanEnd)
                {
                    this.OnPanEnd(e);
                }
                else if (gestureEventId == GestureEventId.PressAndTap)
                {
                    this.OnPressAndTap(e);
                }
                else if (gestureEventId == GestureEventId.Rotate)
                {
                    this.OnRotate(e);
                }
                else if (gestureEventId == GestureEventId.RotateBegin)
                {
                    this.OnRotateBegin(e);
                }
                else if (gestureEventId == GestureEventId.RotateEnd)
                {
                    this.OnRotateEnd(e);
                }
                else if (gestureEventId == GestureEventId.TwoFingerTap)
                {
                    this.OnTwoFingerTap(e);
                }
                else if (gestureEventId == GestureEventId.Zoom)
                {
                    this.OnZoom(e);
                }
                else if (gestureEventId == GestureEventId.ZoomBegin)
                {
                    this.OnZoomBegin(e);
                }
                else if (gestureEventId == GestureEventId.ZoomEnd)
                {
                    this.OnZoomEnd(e);
                }
            }
            catch (ArgumentOutOfRangeException)
            {
            }
            this.LastEventArgs = e;
            if (e.IsBegin)
            {
                this.LastBeginEventArgs = e;
            }
            if (!e.Handled)
            {
                return FastReport.DevComponents.DotNetBar.Touch.WinApi.CallWindowProc(this._originalWindowProcId, hWnd, msg, wParam, lParam);
            }
            FastReport.DevComponents.DotNetBar.Touch.WinApi.CloseGestureInfoHandle(lParam);
            return 1;
        }

        public Control ParentControl =>
            this._ParentControl;

        internal GestureEventArgs LastBeginEventArgs
        {
            get => 
                this._LastBeginEventArgs;
            set => 
                this._LastBeginEventArgs = value;
        }

        internal GestureEventArgs LastEventArgs
        {
            get => 
                this._LastEventArgs;
            set => 
                this._LastEventArgs = value;
        }

        public bool DisablePalmRejection
        {
            get => 
                this._DisablePalmRejection;
            set
            {
                if (this._DisablePalmRejection != value)
                {
                    this._DisablePalmRejection = value;
                    if (this._ParentControl.IsHandleCreated)
                    {
                        FastReport.DevComponents.DotNetBar.Touch.WinApi.UnregisterTouchWindow(this._ParentControl.Handle);
                        this.RegisterTouchWindow();
                    }
                }
            }
        }

        public float DpiX
        {
            get => 
                this._DpiX;
            set => 
                this._DpiX = value;
        }

        public float DpiY
        {
            get => 
                this._DpiY;
            set => 
                this._DpiY = value;
        }

        public static bool IsTouchEnabled =>
            ((byte) (FastReport.DevComponents.DotNetBar.Touch.WinApi.GetDigitizerStatus() & (FastReport.DevComponents.DotNetBar.Touch.WinApi.DigitizerStatus.MultiInput | FastReport.DevComponents.DotNetBar.Touch.WinApi.DigitizerStatus.StackReady))) != 0;


        private static class GestureEventId
        {
            public static readonly uint Begin = TouchHandler.GetGestureEventId(1, 0);
            public static readonly uint End = TouchHandler.GetGestureEventId(2, 0);
            public static readonly uint PanBegin = TouchHandler.GetGestureEventId(4, 1);
            public static readonly uint Pan = TouchHandler.GetGestureEventId(4, 0);
            public static readonly uint PanEnd = TouchHandler.GetGestureEventId(4, 4);
            public static readonly uint PressAndTap = TouchHandler.GetGestureEventId(7, 0);
            public static readonly uint RotateBegin = TouchHandler.GetGestureEventId(5, 1);
            public static readonly uint Rotate = TouchHandler.GetGestureEventId(5, 0);
            public static readonly uint RotateEnd = TouchHandler.GetGestureEventId(5, 4);
            public static readonly uint TwoFingerTap = TouchHandler.GetGestureEventId(6, 0);
            public static readonly uint ZoomBegin = TouchHandler.GetGestureEventId(3, 1);
            public static readonly uint Zoom = TouchHandler.GetGestureEventId(3, 0);
            public static readonly uint ZoomEnd = TouchHandler.GetGestureEventId(3, 4);
        }
    }
}

