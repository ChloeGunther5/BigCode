namespace FastReport.DevComponents.DotNetBar.Animation
{
    using System;
    using System.ComponentModel;

    internal class AnimationPoint : FastReport.DevComponents.DotNetBar.Animation.Animation
    {
        public AnimationPoint(AnimationEasing animationEasing, int animationDuration);
        public AnimationPoint(AnimationRequest animationRequest, AnimationEasing animationEasing, int animationDuration);
        public AnimationPoint(AnimationRequest[] animationRequests, AnimationEasing animationEasing, int animationDuration);
        protected override object GetPropertyValueCorrectType(double value);
        protected override void WorkerDoWork(object sender, DoWorkEventArgs e);
    }
}

