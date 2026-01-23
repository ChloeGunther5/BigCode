namespace FastReport.DevComponents.DotNetBar.Animation
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;

    internal class Storyline : Component
    {
        private bool _IsDisposed;
        private List<FastReport.DevComponents.DotNetBar.Animation.Animation> _Animations;
        private BackgroundWorker _Worker;
        private int _RepeatStoryTimes;
        private bool _AutoDispose;

        public Storyline();
        protected override void Dispose(bool disposing);
        public void Run();
        private void RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e);
        private void WorkerDoWork(object sender, DoWorkEventArgs e);

        public bool IsDisposed { get; }

        public List<FastReport.DevComponents.DotNetBar.Animation.Animation> Animations { get; }

        public int RepeatStoryTimes { get; set; }

        public bool AutoDispose { get; set; }
    }
}

