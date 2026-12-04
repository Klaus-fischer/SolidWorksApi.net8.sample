// <copyright file="Plugin.cs" company="SIM Automation">
// Copyright (c) SIM Automation. All rights reserved.
// </copyright>

namespace SIM.SolidWorks.Bootloader
{
    using System.IO;
    using System.Reflection;

    public class Plugin
    {
        public string Name { get; set; } = string.Empty;

        public string Location { get; set; } = string.Empty;

        public override int GetHashCode()
        {
            return this.Location.GetHashCode();
        }
    }

    public static class PluginExtensions
    {
        public static bool IsValid(this Plugin? plugin)
        {
            if (plugin is null)
            {
                return false;
            }

            if (plugin.Name is null || plugin.Location is null)
            {
                return false;
            }

            if (!File.Exists(plugin.Location))
            {
                return false;
            }

            return true;
        }

        public static AssemblyName GetAssemblyName(this Plugin plugin)
        {
            return new AssemblyName(Path.GetFileNameWithoutExtension(plugin.Location));
        }
    }
}
