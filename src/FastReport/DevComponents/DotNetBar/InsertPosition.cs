namespace FastReport.DevComponents.DotNetBar
{
    using System;

    public class InsertPosition
    {
        public int Position;
        public bool Before;
        public IDesignTimeProvider TargetProvider;

        public InsertPosition()
        {
            this.Position = -1;
            this.Before = false;
            this.TargetProvider = null;
        }

        public InsertPosition(int iPosition, bool bBefore, IDesignTimeProvider target)
        {
            this.Position = iPosition;
            this.Before = bBefore;
            this.TargetProvider = target;
        }

        public override string ToString() => 
            (this.TargetProvider != null) ? $"TargetProvider={this.TargetProvider}, Position={this.Position}, Before={this.Before}" : $"TargetProvider={"null"}, Position={this.Position}, Before={this.Before}";
    }
}

