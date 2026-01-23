namespace FastReport.DevComponents.DotNetBar.Animation
{
    using System;
    using System.ComponentModel;

    internal class AnimationRectangle : FastReport.DevComponents.DotNetBar.Animation.Animation
    {
        public AnimationRectangle(AnimationEasing animationEasing, int animationDuration);
        public AnimationRectangle(AnimationRequest animationRequest, AnimationEasing animationEasing, int animationDuration);
        public AnimationRectangle(AnimationRequest[] animationRequests, AnimationEasing animationEasing, int animationDuration);
        protected override object GetPropertyValueCorrectType(double value);
        private bool IsDisposed(object p);
        protected override void WorkerDoWork(object sender, DoWorkEventArgs e);
    }
}

