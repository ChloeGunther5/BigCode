namespace FastReport.DevComponents.DotNetBar.Touch
{
    using System;
    using System.Drawing;

    public class TouchEventArgs : EventArgs
    {
        private readonly TouchHandler _ParentHandler;
        private readonly float _dpiXFactor;
        private readonly float _dpiYFactor;
        private Point _Location;
        private int _Id;
        private int _Flags;
        private int _Mask;
        private DateTime _AbsoluteTime;
        private int _Time;
        private Size? _ContactSize;
        private bool _Handled;

        internal TouchEventArgs(TouchHandler parentHandler, float dpiX, float dpiY, ref WinApi.TOUCHINPUT touchInput)
        {
            this._ParentHandler = parentHandler;
            this._dpiXFactor = 96f / dpiX;
            this._dpiYFactor = 96f / dpiY;
            this.DecodeTouch(ref touchInput);
        }

        private int AdjustDpiX(int value) => 
            (int) (value * this._dpiXFactor);

        private int AdjustDpiY(int value) => 
            (int) (value * this._dpiYFactor);

        private bool CheckFlag(int value) => 
            (this.Flags & value) != 0;

        private void DecodeTouch(ref WinApi.TOUCHINPUT touchInput)
        {
            if ((touchInput.dwMask & 4) != 0)
            {
                this.ContactSize = new Size(this.AdjustDpiX(touchInput.cyContact / 100), this.AdjustDpiY(touchInput.cyContact / 100));
            }
            this.Id = touchInput.dwID;
            Point point = this._ParentHandler.ParentControl.PointToClient(new Point(touchInput.x / 100, touchInput.y / 100));
            this.Location = point;
            this.Time = touchInput.dwTime;
            TimeSpan span = TimeSpan.FromMilliseconds((double) (Environment.TickCount - touchInput.dwTime));
            this.AbsoluteTime = DateTime.Now - span;
            this.Mask = touchInput.dwMask;
            this.Flags = touchInput.dwFlags;
        }

        public Point Location
        {
            get => 
                this._Location;
            private set => 
                this._Location = value;
        }

        public int Id
        {
            get => 
                this._Id;
            private set => 
                this._Id = value;
        }

        public int Flags
        {
            get => 
                this._Flags;
            private set => 
                this._Flags = value;
        }

        public int Mask
        {
            get => 
                this._Mask;
            private set => 
                this._Mask = value;
        }

        public DateTime AbsoluteTime
        {
            get => 
                this._AbsoluteTime;
            private set => 
                this._AbsoluteTime = value;
        }

        public int Time
        {
            get => 
                this._Time;
            private set => 
                this._Time = value;
        }

        public Size? ContactSize
        {
            get => 
                this._ContactSize;
            private set => 
                this._ContactSize = value;
        }

        public bool IsPrimaryContact =>
            (this.Flags & 0x10) != 0;

        public bool IsTouchMove =>
            this.CheckFlag(1);

        public bool IsTouchDown =>
            this.CheckFlag(2);

        public bool IsTouchUp =>
            this.CheckFlag(4);

        public bool IsTouchInRange =>
            this.CheckFlag(8);

        public bool IsTouchNoCoalesce =>
            this.CheckFlag(0x20);

        public bool IsTouchPen =>
            this.CheckFlag(0x40);

        public bool IsTouchPalm =>
            this.CheckFlag(0x80);

        public bool Handled
        {
            get => 
                this._Handled;
            set => 
                this._Handled = value;
        }
    }
}

