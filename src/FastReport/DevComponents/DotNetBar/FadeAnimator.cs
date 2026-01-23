namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Collections;
    using System.Threading;

    internal class FadeAnimator
    {
        private static Thread fadeThread;
        private static ArrayList fadeInfoList;
        private static ReaderWriterLock rwImgListLock;
        [ThreadStatic]
        private static int threadWriterLockWaitCount;

        static FadeAnimator();
        private FadeAnimator();
        private static void AnimateFade50ms();
        public static void Fade(object caller, EventHandler onFadeChangedHandler);
        public static void StopFade(object caller, EventHandler onFrameChangedHandler);

        private class FadeInfo
        {
            private object m_Caller;
            private EventHandler m_OnFadeChangedHandler;

            public FadeInfo(object caller);
            public void Fade();
            protected void OnFadeChanged(EventArgs e);

            public EventHandler FadeChangedHandler { get; set; }

            internal object Caller { get; }
        }
    }
}

