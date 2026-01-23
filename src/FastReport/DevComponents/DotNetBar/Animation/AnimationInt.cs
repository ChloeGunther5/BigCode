namespace FastReport.DevComponents.DotNetBar.Animation
{
    using System;

    internal class AnimationInt : FastReport.DevComponents.DotNetBar.Animation.Animation
    {
        public AnimationInt(AnimationEasing animationEasing, int animationDuration) : base(new AnimationRequest[0], animationEasing, animationDuration)
        {
        }

        public AnimationInt(AnimationRequest animationRequest, AnimationEasing animationEasing, int animationDuration) : base(requestArray, animationEasing, animationDuration)
        {
            AnimationRequest[] requestArray = new AnimationRequest[] { animationRequest };
        }

        public AnimationInt(AnimationRequest[] animationRequests, AnimationEasing animationEasing, int animationDuration) : base(animationRequests, animationEasing, animationDuration)
        {
        }

        protected override object GetPropertyValueCorrectType(double value) => 
            (int) value;
    }
}

