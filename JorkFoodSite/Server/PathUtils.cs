using Microsoft.Win32;
using System.Diagnostics;
using System.Net;
using System.Reflection;

namespace JorkFoodSite.Server
{
    public static class PathUtils
    {
        public static string GetBasePath(Type t)
        {
            string folder = GetAssemblyBasePath(t);

            if (string.IsNullOrEmpty(folder))
            {
                folder = GetFolderPathFromFile(Process.GetCurrentProcess()?.MainModule?.FileName);
            }

            //Environment.CurrentDirectory = folder;

            return folder;
        }

        private static string GetAssemblyBasePath(Type t)
        {
            string folder;

            string assemblyPath = GetFolderPathFromFile(Assembly.GetAssembly(t)?.Location);

            if (string.IsNullOrEmpty(assemblyPath))
            {
                folder = AppDomain.CurrentDomain.BaseDirectory;
            }
            else if (IsUNCPath(assemblyPath, out string folderPath))
            {
                folder = folderPath;
            }
            else
            {
                folder = assemblyPath;
            }

            return folder;
        }

        private static string GetFolderPathFromFile(string filePath)
        {
            if (!string.IsNullOrEmpty(filePath))
            {
                var file = new FileInfo(filePath);

                return file.DirectoryName;
            }

            return null;
        }

        public static bool IsUNCPath(string path, out string convertedPath)
        {
            convertedPath = null;

            if (Uri.TryCreate(path, UriKind.RelativeOrAbsolute, out Uri uri))
            {
                // Attempt to find the physical path that the UNC path corresponds to.
                Dictionary<string, string> mappings = GetShareUNCPathToPhysicalPathMappings();

                foreach (string shareUNCPath in mappings.Keys)
                {
                    if (path.StartsWith(shareUNCPath))
                    {
                        convertedPath = mappings[shareUNCPath] + path.Remove(0, shareUNCPath.Length);
                    }
                }

                return uri.IsUnc;
            }

            return false;
        }

        private static Dictionary<string, string> GetShareUNCPathToPhysicalPathMappings()
        {
            // Create a blank dictionary to hold the mappings.
            Dictionary<string, string> mappings = new Dictionary<string, string>();

            // Get this PC's host name.
            string hostName = Dns.GetHostName();

            // Get the registry key that contains the share information.
            using (RegistryKey shareKey = Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Services\LanmanServer\Shares"))
            {
                // If the registry key isn't null...
                if (shareKey != null)
                {
                    // Get the share names and go through each one...
                    string[] shareNames = shareKey.GetValueNames();
                    foreach (string shareName in shareNames)
                    {
                        // Get the properties for the share and go through each one.
                        string[] shareProperties = (string[])shareKey.GetValue(shareName);
                        foreach (string shareProperty in shareProperties)
                        {
                            // Find the path property for the share and create the mapping.
                            if (shareProperty.StartsWith("Path="))
                            {
                                mappings[string.Format(@"\\{0}\{1}\", hostName, shareName)] = shareProperty.Remove(0, 5) + @"\";
                                break;
                            }
                        }
                    }
                }
            }

            // Return the mappings.
            return mappings;
        }
    }
}
