// <copyright file="LoadedPlugin.cs" company="SIM Automation">
// Copyright (c) SIM Automation. All rights reserved.
// </copyright>

namespace SIM.SolidWorks.Bootloader;

using System;
using System.Linq;
using System.Reflection;
using global::SolidWorks.Interop.sldworks;
using global::SolidWorks.Interop.swpublished;

internal class LoadedPlugin
{
    public LoadedPlugin(Plugin plugin)
    {
        this.Plugin = plugin;
        this.LoadContext = new PluginLoadContext(plugin.Location);
    }

    public Plugin Plugin { get; }

    public PluginLoadContext LoadContext { get; }

    public string Name => this.Plugin.Name;

    public Assembly? Assembly { get; set; }

    public ISwAddin? Addin { get; set; }

    internal void Load()
    {
        this.Assembly = this.LoadContext.LoadFromAssemblyName(this.Plugin.GetAssemblyName());

        var addinType = this.Assembly.GetExportedTypes().FirstOrDefault(o => o.IsAssignableTo(typeof(ISwAddin)));

        if (addinType is null)
        {
            throw new TypeLoadException("No Type defined, that implements the ISwAddin interface.");
        }

        this.Addin = Activator.CreateInstance(addinType) as ISwAddin;
        if (this.Addin is null)
        {
            throw new TypeLoadException($"Type '{addinType.Name}' Could not be created.");
        }
    }

    internal void Connect(ISldWorks sldWorks, int cookie)
    {
        this.Addin!.ConnectToSW(sldWorks, cookie);
    }

    internal void Unload()
    {
        this.Addin!.DisconnectFromSW();
        this.LoadContext.Unload();
    }
}
