namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Collections;

    public class CommandManager
    {
        private static Hashtable _CommandBindings;
        private static bool _UseReflection;
        private static bool _AutoUpdateLayout;

        static CommandManager();
        internal static void ExecuteCommand(ICommandSource commandSource);
        internal static void ExecuteCommand(ICommandSource commandSource, ICommand command);
        public static ArrayList GetSubscribers(ICommand command);
        public static void RegisterCommand(ICommandSource commandSource, ICommand command);
        public static void UnRegisterCommand(ICommand command);
        public static void UnRegisterCommandSource(ICommandSource commandSource, ICommand command);

        public static bool UseReflection { get; set; }

        public static bool AutoUpdateLayout { get; set; }
    }
}

