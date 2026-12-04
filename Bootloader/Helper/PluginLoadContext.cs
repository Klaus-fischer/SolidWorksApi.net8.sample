// <copyright file="PluginLoadContext.cs" company="SIM Automation">
// Copyright (c) SIM Automation. All rights reserved.
// </copyright>

namespace SIM.SolidWorks.Bootloader;

using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Loader;
using System.Xml.Linq;

internal class PluginLoadContext : AssemblyLoadContext
{
    private AssemblyDependencyResolver resolver;

    public PluginLoadContext(string pluginPath)
        : base(true)
    {
        this.resolver = new AssemblyDependencyResolver(pluginPath);
    }

    protected override Assembly? Load(AssemblyName assemblyName)
    {
        string name = assemblyName.Name!;

        // WPF IMMER im Default-Kontext laden
        if (name is "PresentationCore"
            or "PresentationFramework"
            or "WindowsBase"
            or "System.Xaml")
        {
            return null; // Default-Kontext
        }

        // System/Microsoft Assemblies ebenfalls nicht im Plugin-Kontext laden
        if (name.StartsWith("System") || name.StartsWith("Microsoft"))
        {
            return null;
        }

        var assemblyPath = this.resolver.ResolveAssemblyToPath(assemblyName);

        return assemblyPath is null ? null :
            this.LoadFromAssemblyPath(assemblyPath);
    }

    protected override IntPtr LoadUnmanagedDll(string unmanagedDllName)
    {
        var libraryPath = this.resolver.ResolveUnmanagedDllToPath(unmanagedDllName);

        return libraryPath is null ? IntPtr.Zero :
            this.LoadUnmanagedDllFromPath(libraryPath);
    }
}