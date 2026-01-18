namespace ySwhEPxkj615viGueVq
{
    using NYWNgkfGbFkvUWPmWcs;
    using System;
    using System.Reflection;
    using System.Runtime.CompilerServices;
    using System.Security;

    internal class tFpouZx4TWN10CfsOs5
    {
        private string C5dRV3xE9M;
        private MethodInfo atQRon8kqS;
        private EIXnhyfWtw2FWYcQgoF IHpRpsqT4y;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public tFpouZx4TWN10CfsOs5(EIXnhyfWtw2FWYcQgoF  )
        {
            this.IHpRpsqT4y =  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void cyLRIEtmm7(string  )
        {
            this.C5dRV3xE9M =  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public string ncxR22RTZH() => 
            this.C5dRV3xE9M;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public object O7bRZXqANn(object[]  )
        {
            object obj2;
            if ((this.IHpRpsqT4y == null) || (this.IHpRpsqT4y.fXsIjP3ZP23() == null))
            {
                return null;
            }
            if (this.atQRon8kqS == null)
            {
                this.atQRon8kqS = this.IHpRpsqT4y.fXsIjP3ZP23().GetType().GetMethod(this.ncxR22RTZH(), BindingFlags.NonPublic | BindingFlags.Instance);
            }
            if (this.atQRon8kqS == null)
            {
                return null;
            }
            PermissionSet scriptRestrictions = this.IHpRpsqT4y.Report.ScriptRestrictions;
            if (scriptRestrictions != null)
            {
                scriptRestrictions.Deny();
            }
            try
            {
                obj2 = this.atQRon8kqS.Invoke(this.IHpRpsqT4y.fXsIjP3ZP23(),  );
            }
            finally
            {
                if (scriptRestrictions != null)
                {
                    CodeAccessPermission.RevertDeny();
                }
            }
            return obj2;
        }
    }
}

