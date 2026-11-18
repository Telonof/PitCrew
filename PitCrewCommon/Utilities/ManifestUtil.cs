using PitCrewCommon.Models;

namespace PitCrewCommon.Utilities
{
    public class ManifestUtil
    {
        public static bool IsValidMod(Mod parentMod, string rootDirectory, string fileLocation, string strPriority, bool import = false)
        {
            string issue = string.Format(Translatable.Get("parser.issue-found"), parentMod.Id, fileLocation);

            if (string.IsNullOrWhiteSpace(fileLocation) || string.IsNullOrWhiteSpace(strPriority))
            {
                Logger.Error(202, $"{issue} {Translatable.Get("parser.empty-string")}");
                return false;
            }

            if (!int.TryParse(strPriority, out int priority))
            {
                Logger.Error(203, $"{issue} {Translatable.Get("parser.not-integer")}");
                return false;
            }

            if (priority < 9)
            {
                Logger.Error(204, $"{issue} {string.Format(Translatable.Get("parser.too-low-priority"), 9)}");
                return false;
            }

            string fullPath = Path.Combine(rootDirectory, fileLocation);

            if (!import && !IsValidFile(fullPath))
            {
                Logger.Error(205, $"{issue} {Translatable.Get("compiler.file-not-found")}");
                return false;
            }

            return true;
        }

        public static bool IsValidFile(string item)
        {
            if (item.EndsWith(".xml"))
            {
                if (File.Exists(item))
                    return true;

                return false;
            }

            string[] letters = ["f", "d"];
            foreach (string s in letters)
            {
                if (!File.Exists($"{item}.{s}at"))
                    return false;
            }
            return true;
        }

        public static int GetPackageVersion(string dir)
        {
            if (File.Exists(Path.Combine(dir, Constants.OODLE_FILE)))
                return 6;

            return 5;
        }
        
        public static int GetPackagePlatform(string dir)
        {
            if (File.Exists(Path.Combine(dir, "eboot.bin")))
                return 5;
            
            if (File.Exists(Path.Combine(dir, "default.xex")))
                return 2;

            return 1;
        }

        public static string FormatVersion(string version = Constants.VERSION)
        {
            int extraInfoIndex = Math.Max(0, version.IndexOf('-'));
            int start = version.StartsWith('v') ? 1 : 0;
            
            if (extraInfoIndex == 0 && start == 1)
                extraInfoIndex = start;

            return version.Substring(start, version.Length - extraInfoIndex);
        }

        /// <summary>
        /// Returns 0 if program version is equal to input.<br></br>
        /// Returns 1 if program version is higher than input.<br></br>
        /// Returns -1 if program version is lower than input.
        /// </summary>
        public static int CompareVersion(string inputVersion)
        {
            return CompareVersion(FormatVersion(), FormatVersion(inputVersion));
        }

        /// <summary>
        /// Returns 0 if a is equal to b.<br></br>
        /// Returns 1 if a is higher than b.<br></br>
        /// Returns -1 if a is lower than b.
        /// </summary>
        public static int CompareVersion(string a, string b)
        {
            if (string.IsNullOrWhiteSpace(a) || string.IsNullOrWhiteSpace(b))
                return 0;
            
            Version vA = Version.Parse(a);
            Version vB = Version.Parse(b);

            return vA.CompareTo(vB);
        }
    }
}
