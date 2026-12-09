using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DXS.PCE.Main.Preferences
{
    public static class PreferenceAppSettings
    {

        public static bool AutoCheckEnabled { get; set; } = true;
        public static bool CleanUpBuildEnabled { get; set; } = true;
        public static bool FastLoad { get; set; } = true;
        public static bool FastBuild { get; set; } = true;
        public static bool LogOnCloseProject { get; set; } = true;
        public static int MaxWatchCount { get; set; } = 5;
        public static int MaxEditorCount { get; set; } = 10;
        public static bool MemoryLogging { get; set; } = false;
        public static bool OptimizeProjectFiles { get; set; } = false;

        public static bool ShowLowLevelBuildWarnings { get; set; } = false;

        public static bool AutomaticConvertDS66toDS66_Flexible { get; set; } = true;


    }
}
