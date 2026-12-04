// <copyright file="Bootloader.cs" company="SIM Automation">
// Copyright (c) SIM Automation. All rights reserved.
// </copyright>

namespace SIM.SolidWorks.Bootloader
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Runtime.InteropServices;
    using System.Windows;
    using global::SolidWorks.Interop.swpublished;
    using Microsoft.Win32;
    using SW = global::SolidWorks.Interop.sldworks;

    /// <summary>
    /// The Plugin that is fixed installed on the machine.
    /// </summary>
    [Guid("48C2D65D-DECC-4AE5-BDA5-672BE8ECD87A")]
    [ComVisible(true)]
    [SolidWorksPlugin("Toolbox Bootloader", Description = "Basisinstallation der SIM Toolbox, welche dynamische Updates zulässt.", LoadAtStartupByDefault = true)]
    public class Bootloader : ISwAddin
    {
        private static readonly int ProcessId = Environment.ProcessId;
        private static readonly DateTime Today = DateTime.Today;
        private static readonly string PathToLogFile =
            Path.Combine(
                Path.GetTempPath(),
                $"SimToolBox",
                "BootloaderLog",
                $"SIM-Toolbox_{Today:yyyy-MM-dd}_{ProcessId}.log");

        private static readonly string[] Locations =
        {
            Path.GetDirectoryName(typeof(Bootloader).Assembly.Location) + @"\PluginSources.json",
            Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + @"\SIM\ToolboxBootloader\PluginSources.json",
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData) + @"\SIM\ToolboxBootloader\PluginSources.json",
        };

        private SW.ISldWorks? sldWorks;
        private int cookie;

        /// <summary>
        /// Initializes a new instance of the <see cref="Bootloader"/> class.
        /// </summary>
        public Bootloader()
        {
            PathToLogFile.EnsureDirectoryExists();
            File.WriteAllText(PathToLogFile, $"Bootloader gestartet: {DateTime.Now}");

            // to load wpf and dependencies
            var wnd = new Window();
            wnd.Show();
            wnd.Close();
        }

        /// <summary>
        /// Com register function for types derived from <see cref="SolidWorksAddin"/>.
        /// </summary>
        /// <param name="t">Type to register.</param>
        [ComRegisterFunction]
        public static void RegisterFunction(Type t) => SwComInterop.RegisterToKey(Registry.LocalMachine, t);

        /// <summary>
        /// Com unregister function for types derived from <see cref="SolidWorksAddin"/>.
        /// </summary>
        /// <param name="t">Type to unregister.</param>
        [ComUnregisterFunction]
        public static void UnregisterFunction(Type t) => SwComInterop.UnregisterFromKey(Registry.LocalMachine, t);

        /// <summary>
        /// Gets the collection of loaded plugins.
        /// </summary>
        private ICollection<LoadedPlugin> LoadedPlugins { get; } = new List<LoadedPlugin>();

        /// <inheritdoc/>
        public bool ConnectToSW(object ThisSW, int Cookie)
        {
            this.sldWorks = (SW.ISldWorks)ThisSW;
            this.cookie = Cookie;
            this.GetPlugins();
            this.LoadPlugins();

            return true;
        }

        /// <inheritdoc/>
        public bool DisconnectFromSW()
        {
            this.UnloadPlugins();
            return true;
        }

        private void GetPlugins()
        {
            this.LoadedPlugins.Clear();

            foreach (var location in Locations)
            {
                try
                {
                    this.Log($"Lade {location}");
                    this.GetPlugins(location);
                }
                catch (Exception ex)
                {
                    this.LogException(ex);
                }
            }
        }

        private void GetPlugins(string location)
        {
            var locater = new PluginLocater();

            foreach (var plugin in locater.GetPluginLocations(location))
            {
                this.Log($"Plugin gefunden: {plugin.Location}");

                if (!plugin.IsValid())
                {
                    continue;
                }

                var loadedPlugin = new LoadedPlugin(plugin);
                this.LoadedPlugins.Add(loadedPlugin);
            }
        }

        private void LoadPlugins()
        {
            foreach (var plugin in this.LoadedPlugins)
            {
                try
                {
                    this.Log($"Lade Plugin: {plugin.Name} aus {plugin.Plugin.Location}");
                    plugin.Load();
                    plugin.Connect(this.sldWorks!, this.cookie);
                }
                catch (Exception ex)
                {
                    this.LogException(ex);
                }
            }
        }

        private void UnloadPlugins()
        {
            foreach (var plugin in this.LoadedPlugins)
            {
                try
                {
                    plugin.Unload();
                }
                catch (Exception ex)
                {
                    this.LogException(ex);
                }
            }

            this.LoadedPlugins.Clear();
        }

        private void Log(params string[] message)
        {
            File.AppendAllLines(PathToLogFile, message);
        }

        private void LogException(Exception ex)
        {
            var lines = new List<string>()
            {
                ex.GetType().Name,
                ex.Message,
                ex.StackTrace ?? string.Empty,
            };

            File.AppendAllLines(PathToLogFile, lines);
        }
    }
}
