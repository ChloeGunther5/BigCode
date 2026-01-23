namespace FastReport.DevComponents.DotNetBar.Animation
{
    using FastReport.DevComponents.DotNetBar;
    using FastReport.DevComponents.DotNetBar.Metro;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Drawing;
    using System.Reflection;
    using System.Runtime.CompilerServices;
    using System.Threading;
    using System.Windows.Forms;

    internal abstract class Animation : Component
    {
        private EventHandler AnimationCompleted;
        private BackgroundWorker _Worker;
        private AnimationEasing _EasingFunction;
        private double _Duration;
        private EasingFunctionDelegate[] _AnimationFunctions;
        private List<AnimationRequest> _AnimationList;
        private bool _AutoDispose;
        private bool _IsDisposed;
        private bool _IsCompleted;
        private Delegate _StepUpdateMethod;
        private Control _AnimationUpdateControl;
        private int _FixedStepCount;

        public event EventHandler AnimationCompleted
        {
            add
            {
                EventHandler animationCompleted = this.AnimationCompleted;
                while (true)
                {
                    EventHandler comparand = animationCompleted;
                    EventHandler handler3 = comparand + value;
                    animationCompleted = Interlocked.CompareExchange<EventHandler>(ref this.AnimationCompleted, handler3, comparand);
                    if (ReferenceEquals(animationCompleted, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler animationCompleted = this.AnimationCompleted;
                while (true)
                {
                    EventHandler comparand = animationCompleted;
                    EventHandler handler3 = comparand - value;
                    animationCompleted = Interlocked.CompareExchange<EventHandler>(ref this.AnimationCompleted, handler3, comparand);
                    if (ReferenceEquals(animationCompleted, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public Animation(AnimationEasing animationEasing, int animationDuration) : this(new AnimationRequest[0], animationEasing, animationDuration)
        {
        }

        public Animation(AnimationRequest animationRequest, AnimationEasing animationEasing, int animationDuration) : this(requestArray, animationEasing, animationDuration)
        {
            AnimationRequest[] requestArray = new AnimationRequest[] { animationRequest };
        }

        public Animation(AnimationRequest[] animationRequests, AnimationEasing animationEasing, int animationDuration)
        {
            this._EasingFunction = AnimationEasing.EaseOutQuad;
            this._Duration = 300.0;
            this._AnimationList = new List<AnimationRequest>();
            if ((animationRequests != null) && (animationRequests.Length > 0))
            {
                this._AnimationList.AddRange(animationRequests);
            }
            this._EasingFunction = animationEasing;
            this._Duration = animationDuration;
            this.InitializeAnimationFunctions();
        }

        protected override void Dispose(bool disposing)
        {
            this.Stop();
            this._IsDisposed = true;
            base.Dispose(disposing);
        }

        private double EaseInBounce(double t, double b, double c, double d) => 
            (c - this.EaseOutBounce(d - t, 0.0, c, d)) + b;

        private double EaseInCirc(double t, double b, double c, double d)
        {
            double num1 = t / d;
            return ((-c * (Math.Sqrt(1.0 - ((t = num1) * t)) - 1.0)) + b);
        }

        private double EaseInCubic(double t, double b, double c, double d)
        {
            double num1 = t / d;
            return ((((c * (t = num1)) * t) * t) + b);
        }

        private double EaseInElastic(double t, double b, double c, double d)
        {
            double num = 1.70158;
            double num2 = 0.0;
            double num3 = c;
            if (t == 0.0)
            {
                return b;
            }
            double num1 = t / d;
            if ((t = num1) == 1.0)
            {
                return (b + c);
            }
            if (num2 == 0.0)
            {
                num2 = d * 0.3;
            }
            if (num3 >= Math.Abs(c))
            {
                num = (num2 / 6.2831853071795862) * Math.Asin(c / num3);
            }
            else
            {
                num3 = c;
                num = num2 / 4.0;
            }
            double num4 = t - 1.0;
            return (-((num3 * Math.Pow(2.0, 10.0 * (t = num4))) * Math.Sin((((t * d) - num) * 6.2831853071795862) / num2)) + b);
        }

        private double EaseInExpo(double t, double b, double c, double d) => 
            (t == 0.0) ? b : ((c * Math.Pow(2.0, 10.0 * ((t / d) - 1.0))) + b);

        private double EaseInOutBounce(double t, double b, double c, double d) => 
            (t >= (d / 2.0)) ? (((this.EaseOutBounce((t * 2.0) - d, 0.0, c, d) * 0.5) + (c * 0.5)) + b) : ((this.EaseInBounce(t * 2.0, 0.0, c, d) * 0.5) + b);

        private double EaseInOutCirc(double t, double b, double c, double d)
        {
            double num1 = t / (d / 2.0);
            if ((t = num1) < 1.0)
            {
                return (((-c / 2.0) * (Math.Sqrt(1.0 - (t * t)) - 1.0)) + b);
            }
            double num2 = t - 2.0;
            return (((c / 2.0) * (Math.Sqrt(1.0 - ((t = num2) * t)) + 1.0)) + b);
        }

        private double EaseInOutCubic(double t, double b, double c, double d)
        {
            double num1 = t / (d / 2.0);
            if ((t = num1) < 1.0)
            {
                return (((((c / 2.0) * t) * t) * t) + b);
            }
            double num2 = t - 2.0;
            return (((c / 2.0) * ((((t = num2) * t) * t) + 2.0)) + b);
        }

        private double EaseInOutElastic(double t, double b, double c, double d)
        {
            double num = 1.70158;
            double num2 = 0.0;
            double num3 = c;
            if (t == 0.0)
            {
                return b;
            }
            double num1 = t / (d / 2.0);
            if ((t = num1) == 2.0)
            {
                return (b + c);
            }
            if (num2 == 0.0)
            {
                num2 = d * 0.44999999999999996;
            }
            if (num3 >= Math.Abs(c))
            {
                num = (num2 / 6.2831853071795862) * Math.Asin(c / num3);
            }
            else
            {
                num3 = c;
                num = num2 / 4.0;
            }
            if (t < 1.0)
            {
                double num4 = t - 1.0;
                return ((-0.5 * ((num3 * Math.Pow(2.0, 10.0 * (t = num4))) * Math.Sin((((t * d) - num) * 6.2831853071795862) / num2))) + b);
            }
            double num5 = t - 1.0;
            return (((((num3 * Math.Pow(2.0, -10.0 * (t = num5))) * Math.Sin((((t * d) - num) * 6.2831853071795862) / num2)) * 0.5) + c) + b);
        }

        private double EaseInOutExpo(double t, double b, double c, double d)
        {
            if (t == 0.0)
            {
                return b;
            }
            if (t == d)
            {
                return (b + c);
            }
            double num1 = t / (d / 2.0);
            if ((t = num1) < 1.0)
            {
                return (((c / 2.0) * Math.Pow(2.0, 10.0 * (t - 1.0))) + b);
            }
            double num2 = t - 1.0;
            return (((c / 2.0) * (-Math.Pow(2.0, -10.0 * (t = num2)) + 2.0)) + b);
        }

        private double EaseInOutQuad(double t, double b, double c, double d)
        {
            double num1 = t / (d / 2.0);
            if ((t = num1) < 1.0)
            {
                return ((((c / 2.0) * t) * t) + b);
            }
            double num2 = t - 1.0;
            return (((-c / 2.0) * (((t = num2) * (t - 2.0)) - 1.0)) + b);
        }

        private double EaseInOutQuart(double t, double b, double c, double d)
        {
            double num1 = t / (d / 2.0);
            if ((t = num1) < 1.0)
            {
                return ((((((c / 2.0) * t) * t) * t) * t) + b);
            }
            double num2 = t - 2.0;
            return (((-c / 2.0) * (((((t = num2) * t) * t) * t) - 2.0)) + b);
        }

        private double EaseInOutQuint(double t, double b, double c, double d)
        {
            double num1 = t / (d / 2.0);
            if ((t = num1) < 1.0)
            {
                return (((((((c / 2.0) * t) * t) * t) * t) * t) + b);
            }
            double num2 = t - 2.0;
            return (((c / 2.0) * ((((((t = num2) * t) * t) * t) * t) + 2.0)) + b);
        }

        private double EaseInOutSine(double t, double b, double c, double d) => 
            ((-c / 2.0) * (Math.Cos((3.1415926535897931 * t) / d) - 1.0)) + b;

        private double EaseInQuad(double t, double b, double c, double d)
        {
            double num1 = t / d;
            return (((c * (t = num1)) * t) + b);
        }

        private double EaseInQuart(double t, double b, double c, double d)
        {
            double num1 = t / d;
            return (((((c * (t = num1)) * t) * t) * t) + b);
        }

        private double EaseInQuint(double t, double b, double c, double d)
        {
            double num1 = t / d;
            return ((((((c * (t = num1)) * t) * t) * t) * t) + b);
        }

        private double EaseInSine(double t, double b, double c, double d) => 
            ((-c * Math.Cos((t / d) * 1.5707963267948966)) + c) + b;

        private double EaseOutBounce(double t, double b, double c, double d)
        {
            double num1 = t / d;
            if ((t = num1) < 0.36363636363636365)
            {
                return ((c * ((7.5625 * t) * t)) + b);
            }
            if (t < 0.72727272727272729)
            {
                double num2 = t - 0.54545454545454541;
                return ((c * (((7.5625 * (t = num2)) * t) + 0.75)) + b);
            }
            if (t < 0.90909090909090906)
            {
                double num3 = t - 0.81818181818181823;
                return ((c * (((7.5625 * (t = num3)) * t) + 0.9375)) + b);
            }
            double num4 = t - 0.95454545454545459;
            return ((c * (((7.5625 * (t = num4)) * t) + 0.984375)) + b);
        }

        private double EaseOutCirc(double t, double b, double c, double d)
        {
            double num1 = (t / d) - 1.0;
            return ((c * Math.Sqrt(1.0 - ((t = num1) * t))) + b);
        }

        private double EaseOutCubic(double t, double b, double c, double d)
        {
            double num1 = (t / d) - 1.0;
            return ((c * ((((t = num1) * t) * t) + 1.0)) + b);
        }

        private double EaseOutElastic(double t, double b, double c, double d)
        {
            double num = 1.70158;
            double num2 = 0.0;
            double num3 = c;
            if (t == 0.0)
            {
                return b;
            }
            double num1 = t / d;
            if ((t = num1) == 1.0)
            {
                return (b + c);
            }
            if (num2 == 0.0)
            {
                num2 = d * 0.3;
            }
            if (num3 >= Math.Abs(c))
            {
                num = (num2 / 6.2831853071795862) * Math.Asin(c / num3);
            }
            else
            {
                num3 = c;
                num = num2 / 4.0;
            }
            return ((((num3 * Math.Pow(2.0, -10.0 * t)) * Math.Sin((((t * d) - num) * 6.2831853071795862) / num2)) + c) + b);
        }

        private double EaseOutExpo(double t, double b, double c, double d) => 
            (t == d) ? (b + c) : ((c * (-Math.Pow(2.0, (-10.0 * t) / d) + 1.0)) + b);

        private double EaseOutQuad(double t, double b, double c, double d)
        {
            double num1 = t / d;
            return (((-c * (t = num1)) * (t - 2.0)) + b);
        }

        private double EaseOutQuart(double t, double b, double c, double d)
        {
            double num1 = (t / d) - 1.0;
            return ((-c * (((((t = num1) * t) * t) * t) - 1.0)) + b);
        }

        private double EaseOutQuint(double t, double b, double c, double d)
        {
            double num1 = (t / d) - 1.0;
            return ((c * ((((((t = num1) * t) * t) * t) * t) + 1.0)) + b);
        }

        private double EaseOutSine(double t, double b, double c, double d) => 
            (c * Math.Sin((t / d) * 1.5707963267948966)) + b;

        protected virtual void ExecuteStepUpdateMethod()
        {
            if (this._StepUpdateMethod != null)
            {
                this._StepUpdateMethod.DynamicInvoke(null);
            }
        }

        protected abstract object GetPropertyValueCorrectType(double value);
        private void InitializeAnimationFunctions()
        {
            this._AnimationFunctions = new EasingFunctionDelegate[0x1c];
            this._AnimationFunctions[0x18] = new EasingFunctionDelegate(this.EaseInBounce);
            this._AnimationFunctions[0x12] = new EasingFunctionDelegate(this.EaseInCirc);
            this._AnimationFunctions[3] = new EasingFunctionDelegate(this.EaseInCubic);
            this._AnimationFunctions[0x15] = new EasingFunctionDelegate(this.EaseInElastic);
            this._AnimationFunctions[15] = new EasingFunctionDelegate(this.EaseInExpo);
            this._AnimationFunctions[0x1a] = new EasingFunctionDelegate(this.EaseInOutBounce);
            this._AnimationFunctions[20] = new EasingFunctionDelegate(this.EaseInOutCirc);
            this._AnimationFunctions[5] = new EasingFunctionDelegate(this.EaseInOutCubic);
            this._AnimationFunctions[0x17] = new EasingFunctionDelegate(this.EaseInOutElastic);
            this._AnimationFunctions[0x11] = new EasingFunctionDelegate(this.EaseInOutExpo);
            this._AnimationFunctions[0] = new EasingFunctionDelegate(this.EaseInOutQuad);
            this._AnimationFunctions[8] = new EasingFunctionDelegate(this.EaseInOutQuart);
            this._AnimationFunctions[11] = new EasingFunctionDelegate(this.EaseInOutQuint);
            this._AnimationFunctions[14] = new EasingFunctionDelegate(this.EaseInOutSine);
            this._AnimationFunctions[1] = new EasingFunctionDelegate(this.EaseInQuad);
            this._AnimationFunctions[6] = new EasingFunctionDelegate(this.EaseInQuart);
            this._AnimationFunctions[9] = new EasingFunctionDelegate(this.EaseInQuint);
            this._AnimationFunctions[12] = new EasingFunctionDelegate(this.EaseInSine);
            this._AnimationFunctions[0x19] = new EasingFunctionDelegate(this.EaseOutBounce);
            this._AnimationFunctions[0x13] = new EasingFunctionDelegate(this.EaseOutCirc);
            this._AnimationFunctions[4] = new EasingFunctionDelegate(this.EaseOutCubic);
            this._AnimationFunctions[0x16] = new EasingFunctionDelegate(this.EaseOutElastic);
            this._AnimationFunctions[0x10] = new EasingFunctionDelegate(this.EaseOutExpo);
            this._AnimationFunctions[2] = new EasingFunctionDelegate(this.EaseOutQuad);
            this._AnimationFunctions[7] = new EasingFunctionDelegate(this.EaseOutQuart);
            this._AnimationFunctions[10] = new EasingFunctionDelegate(this.EaseOutQuint);
            this._AnimationFunctions[13] = new EasingFunctionDelegate(this.EaseOutSine);
            this._AnimationFunctions[0x1b] = new EasingFunctionDelegate(this.Linear);
        }

        private double Linear(double t, double b, double c, double d) => 
            ((t / d) * c) + b;

        protected virtual void OnAnimationCompleted(EventArgs e)
        {
            EventHandler animationCompleted = this.AnimationCompleted;
            if (animationCompleted != null)
            {
                animationCompleted(this, e);
            }
        }

        private void RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            BackgroundWorker worker = this._Worker;
            this._Worker = null;
            if (worker != null)
            {
                worker.DoWork -= new DoWorkEventHandler(this.WorkerDoWork);
                worker.RunWorkerCompleted -= new RunWorkerCompletedEventHandler(this.RunWorkerCompleted);
                worker.Dispose();
            }
            this._IsCompleted = true;
            this.OnAnimationCompleted(EventArgs.Empty);
            if (this._AutoDispose)
            {
                base.Dispose();
            }
        }

        public void SetStepUpdateMethod(Delegate method)
        {
            this._StepUpdateMethod = method;
        }

        protected virtual void SetTargetPropertyValue(object target, PropertyInfo property, object value)
        {
            MethodInvoker method = null;
            MethodInvoker invoker2 = null;
            Control c = target as Control;
            if (c != null)
            {
                if (method == null)
                {
                    method = delegate {
                        property.SetValue(target, value, null);
                        if (c.Parent != null)
                        {
                            c.Parent.Update();
                        }
                        else
                        {
                            c.Update();
                        }
                    };
                }
                c.Invoke(method);
            }
            else if (!(target is BaseItem))
            {
                property.SetValue(target, value, null);
            }
            else if (this._AnimationUpdateControl != null)
            {
                if (invoker2 == null)
                {
                    invoker2 = delegate {
                        property.SetValue(target, value, null);
                        if (value is Rectangle)
                        {
                            this._AnimationUpdateControl.Invalidate();
                        }
                    };
                }
                this._AnimationUpdateControl.Invoke(invoker2);
            }
            else if ((target is MetroTileItem) && (property.Name == "CurrentFrameOffset"))
            {
                ((MetroTileItem) target).CurrentFrameOffset = (int) value;
            }
            else
            {
                property.SetValue(target, value, null);
            }
        }

        public void Start()
        {
            this.Start(this._AnimationList.ToArray());
        }

        protected void Start(AnimationRequest[] requests)
        {
            if (this._Worker != null)
            {
                throw new InvalidOperationException("Animation is already running animations");
            }
            this._IsCompleted = false;
            this._Worker = new BackgroundWorker();
            this._Worker.WorkerSupportsCancellation = true;
            this._Worker.DoWork += new DoWorkEventHandler(this.WorkerDoWork);
            this._Worker.RunWorkerCompleted += new RunWorkerCompletedEventHandler(this.RunWorkerCompleted);
            this._Worker.RunWorkerAsync(requests);
        }

        public void Stop()
        {
            BackgroundWorker worker = this._Worker;
            if (worker != null)
            {
                worker.DoWork -= new DoWorkEventHandler(this.WorkerDoWork);
                worker.RunWorkerCompleted -= new RunWorkerCompletedEventHandler(this.RunWorkerCompleted);
                worker.CancelAsync();
                worker.Dispose();
                this._Worker = null;
            }
        }

        protected virtual void WorkerDoWork(object sender, DoWorkEventArgs e)
        {
            MethodInvoker method = null;
            AnimationRequest[] requestArray4;
            AnimationRequest[] argument = (AnimationRequest[]) e.Argument;
            double t = 0.0;
            DateTime utcNow = DateTime.UtcNow;
            double d = this._Duration;
            bool flag = true;
            if (this._FixedStepCount > 0)
            {
                try
                {
                    AnimationRequest[] requestArray3;
                    int num14;
                    int num7 = 0;
                    goto TR_0041;
                TR_002E:
                    if (!e.Cancel)
                    {
                        this.ExecuteStepUpdateMethod();
                        if (this._AnimationUpdateControl != null)
                        {
                            this._AnimationUpdateControl.Update();
                        }
                        if (!e.Cancel)
                        {
                            flag = false;
                            num7++;
                            goto TR_0041;
                        }
                    }
                    goto TR_0009;
                TR_003E:
                    while (true)
                    {
                        if (num14 < requestArray3.Length)
                        {
                            AnimationRequest request2 = requestArray3[num14];
                            double toValue = request2.GetToValue();
                            double fromValue = request2.GetFromValue();
                            double num10 = toValue - fromValue;
                            double num11 = num10 / ((double) this._FixedStepCount);
                            if (flag)
                            {
                                this.SetTargetPropertyValue(request2.Target, request2.Property, request2.From);
                            }
                            double num12 = fromValue + (num11 * (num7 + 1));
                            if (((num10 < 0.0) && (num12 < toValue)) || ((num10 > 0.0) && (num12 > toValue)))
                            {
                                num12 = toValue;
                                e.Cancel = true;
                            }
                            else
                            {
                                if (((num10 < 0.0) && (num12 > fromValue)) || ((num10 > 0.0) && (num12 < fromValue)))
                                {
                                    num12 = fromValue;
                                }
                                this.SetTargetPropertyValue(request2.Target, request2.Property, this.GetPropertyValueCorrectType(num12));
                                if (!e.Cancel)
                                {
                                    if (this._Duration <= 0.0)
                                    {
                                        break;
                                    }
                                    try
                                    {
                                        new ManualResetEvent(false).WaitOne((int) this._Duration);
                                        break;
                                    }
                                    catch
                                    {
                                    }
                                }
                            }
                            goto TR_002E;
                        }
                        else
                        {
                            goto TR_002E;
                        }
                        break;
                    }
                    num14++;
                    goto TR_003E;
                TR_0041:
                    while (true)
                    {
                        if (num7 >= this._FixedStepCount)
                        {
                            break;
                        }
                        requestArray3 = argument;
                        num14 = 0;
                        goto TR_003E;
                    }
                    goto TR_0009;
                }
                catch (TargetInvocationException exception4)
                {
                    if (!(exception4.InnerException is ObjectDisposedException))
                    {
                        throw;
                    }
                }
            }
            else
            {
                while (true)
                {
                    if (t <= d)
                    {
                        try
                        {
                            AnimationRequest[] requestArray2 = argument;
                            int index = 0;
                            while (true)
                            {
                                if (index < requestArray2.Length)
                                {
                                    AnimationRequest request = requestArray2[index];
                                    double toValue = request.GetToValue();
                                    double fromValue = request.GetFromValue();
                                    double c = toValue - fromValue;
                                    if (flag)
                                    {
                                        this.SetTargetPropertyValue(request.Target, request.Property, request.From);
                                    }
                                    double num6 = this._AnimationFunctions[(int) this._EasingFunction](t, fromValue, c, d);
                                    if (((c < 0.0) && (num6 < toValue)) || ((c > 0.0) && (num6 > toValue)))
                                    {
                                        num6 = toValue;
                                        e.Cancel = true;
                                    }
                                    else
                                    {
                                        if (((c < 0.0) && (num6 > fromValue)) || ((c > 0.0) && (num6 < fromValue)))
                                        {
                                            num6 = fromValue;
                                        }
                                        this.SetTargetPropertyValue(request.Target, request.Property, this.GetPropertyValueCorrectType(num6));
                                        t = DateTime.UtcNow.Subtract(utcNow).TotalMilliseconds;
                                        if (!e.Cancel)
                                        {
                                            index++;
                                            continue;
                                        }
                                    }
                                }
                                if (!e.Cancel)
                                {
                                    this.ExecuteStepUpdateMethod();
                                    if (this._AnimationUpdateControl != null)
                                    {
                                        if (!this._AnimationUpdateControl.InvokeRequired)
                                        {
                                            this._AnimationUpdateControl.Update();
                                        }
                                        else
                                        {
                                            if (method == null)
                                            {
                                                method = () => this._AnimationUpdateControl.Update();
                                            }
                                            this._AnimationUpdateControl.BeginInvoke(method);
                                        }
                                    }
                                    if (!e.Cancel)
                                    {
                                        flag = false;
                                        continue;
                                    }
                                }
                                break;
                            }
                        }
                        catch (TargetInvocationException exception1)
                        {
                            if (!(exception1.InnerException is ObjectDisposedException))
                            {
                                throw;
                            }
                            return;
                        }
                    }
                    break;
                }
                goto TR_0009;
            }
            return;
        TR_0009:
            requestArray4 = argument;
            for (int i = 0; i < requestArray4.Length; i++)
            {
                AnimationRequest request3 = requestArray4[i];
                try
                {
                    this.SetTargetPropertyValue(request3.Target, request3.Property, request3.To);
                }
                catch (TargetInvocationException exception5)
                {
                    if (!(exception5.InnerException is ObjectDisposedException))
                    {
                        throw;
                    }
                }
            }
        }

        public bool AutoDispose
        {
            get => 
                this._AutoDispose;
            set => 
                this._AutoDispose = value;
        }

        public List<AnimationRequest> Animations =>
            this._AnimationList;

        public bool IsDisposed
        {
            get => 
                this._IsDisposed;
            internal set => 
                this._IsDisposed = value;
        }

        public bool IsCompleted =>
            this._IsCompleted;

        public double Duration
        {
            get => 
                this._Duration;
            internal set => 
                this._Duration = value;
        }

        public AnimationEasing EasingFunction =>
            this._EasingFunction;

        protected EasingFunctionDelegate[] AnimationFunctions =>
            this._AnimationFunctions;

        public Control AnimationUpdateControl
        {
            get => 
                this._AnimationUpdateControl;
            set => 
                this._AnimationUpdateControl = value;
        }

        public int FixedStepCount
        {
            get => 
                this._FixedStepCount;
            set => 
                this._FixedStepCount = value;
        }

        protected delegate double EasingFunctionDelegate(double t, double b, double c, double d);
    }
}

