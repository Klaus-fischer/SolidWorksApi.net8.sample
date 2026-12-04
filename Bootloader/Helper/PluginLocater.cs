// <copyright file="PluginLocater.cs" company="SIM Automation">
// Copyright (c) SIM Automation. All rights reserved.
// </copyright>

namespace SIM.SolidWorks.Bootloader
{
    using System.Collections.Generic;
    using System.IO;
    using System.Text.Json;

    internal class PluginLocater
    {
        public IEnumerable<Plugin> GetPluginLocations(string sourceFilename)
        {
            if (!File.Exists(sourceFilename))
            {
                yield break;
            }

            var file = File.ReadAllText(sourceFilename);
            var source = JsonSerializer.Deserialize<PluginSource>(file);

            if (source is null || source.Plugins is null)
            {
                yield break;
            }

            foreach (var plugin in source.Plugins)
            {
                yield return plugin;
            }
        }
    }
}
