namespace FastReport.DevComponents.DotNetBar.Touch
{
    using System;
    using System.Drawing;
    using System.Windows.Forms;

    public class GestureEventArgs : EventArgs
    {
        private readonly uint _Flags;
        private uint _GestureId;
        private ulong _GestureArguments;
        private Point _Location;
        private double _RotateAngle;
        private Point _Center;
        private double _ZoomFactor;
        private Size _PanTranslation;
        private Size _PanVelocity;
        private GestureEventArgs _LastBeginEvent;
        private GestureEventArgs _LastEvent;
        private bool _Handled;

        internal GestureEventArgs(TouchHandler handler, ref WinApi.GESTUREINFO gestureInfo)
        {
            this._Flags = gestureInfo.dwFlags;
            this.GestureId = gestureInfo.dwID;
            this.GestureArguments = gestureInfo.ullArguments;
            this.LastEvent = handler.LastEventArgs;
            this.LastBeginEvent = handler.LastBeginEventArgs;
            this.ParseGesture(handler.ParentControl, ref gestureInfo);
            if (this.IsBegin)
            {
                this.LastBeginEvent = null;
                this.LastEvent = null;
            }
        }

        private void ParseGesture(Control parentControl, ref WinApi.GESTUREINFO gestureInfo)
        {
            this.Location = parentControl.PointToClient(new Point(gestureInfo.ptsLocation.x, gestureInfo.ptsLocation.y));
            this.Center = this.Location;
            switch (this.GestureId)
            {
                case 3:
                {
                    Point point = this.IsBegin ? this.Location : this.LastBeginEvent.Location;
                    this.Center = new Point((this.Location.X + point.X) / 2, (this.Location.Y + point.Y) / 2);
                    this.ZoomFactor = this.IsBegin ? 1.0 : (((double) gestureInfo.ullArguments) / ((double) this.LastEvent.GestureArguments));
                    return;
                }
                case 4:
                {
                    this.PanTranslation = this.IsBegin ? new Size(0, 0) : new Size(this.Location.X - this.LastEvent.Location.X, this.Location.Y - this.LastEvent.Location.Y);
                    int number = WinApi.HiDWord((long) gestureInfo.ullArguments);
                    this.PanVelocity = new Size(WinApi.LoWord(number), WinApi.HiWord(number));
                    return;
                }
                case 5:
                {
                    ushort num = this.IsBegin ? ((ushort) 0L) : ((ushort) this.LastEvent.GestureArguments);
                    this.RotateAngle = WinApi.GID_ROTATE_ANGLE_FROM_ARGUMENT((ushort) (gestureInfo.ullArguments - num));
                    return;
                }
            }
        }

        public uint GestureId
        {
            get => 
                this._GestureId;
            private set => 
                this._GestureId = value;
        }

        public ulong GestureArguments
        {
            get => 
                this._GestureArguments;
            private set => 
                this._GestureArguments = value;
        }

        public Point Location
        {
            get => 
                this._Location;
            private set => 
                this._Location = value;
        }

        public bool IsBegin =>
            (this._Flags & 1) != 0;

        public bool IsEnd =>
            (this._Flags & 4) != 0;

        public bool IsInertia =>
            (this._Flags & 2) != 0;

        public double RotateAngle
        {
            get => 
                this._RotateAngle;
            private set => 
                this._RotateAngle = value;
        }

        public Point Center
        {
            get => 
                this._Center;
            private set => 
                this._Center = value;
        }

        public double ZoomFactor
        {
            get => 
                this._ZoomFactor;
            private set => 
                this._ZoomFactor = value;
        }

        public Size PanTranslation
        {
            get => 
                this._PanTranslation;
            set => 
                this._PanTranslation = value;
        }

        public Size PanVelocity
        {
            get => 
                this._PanVelocity;
            private set => 
                this._PanVelocity = value;
        }

        public GestureEventArgs LastBeginEvent
        {
            get => 
                this._LastBeginEvent;
            internal set => 
                this._LastBeginEvent = value;
        }

        public GestureEventArgs LastEvent
        {
            get => 
                this._LastEvent;
            internal set => 
                this._LastEvent = value;
        }

        public bool Handled
        {
            get => 
                this._Handled;
            set => 
                this._Handled = value;
        }
    }
}

