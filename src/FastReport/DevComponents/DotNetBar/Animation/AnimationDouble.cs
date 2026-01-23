namespace FastReport.DevComponents.DotNetBar.Animation
{
    using System;

    internal class AnimationDouble : FastReport.DevComponents.DotNetBar.Animation.Animation
    {
        public AnimationDouble(AnimationEasing animationEasing, int animationDuration);
        public AnimationDouble(AnimationRequest animationRequest, AnimationEasing animationEasing, int animationDuration);
        public AnimationDouble(AnimationRequest[] animationRequests, AnimationEasing animationEasing, int animationDuration);
        protected override object GetPropertyValueCorrectType(double value);
    }
}

