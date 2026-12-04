// <copyright file="PathExtensions.cs" company="SIM Automation">
// Copyright (c) SIM Automation. All rights reserved.
// </copyright>

namespace SIM.SolidWorks.Bootloader
{
    using System.IO;

    internal static class PathExtensions
    {
        public static void EnsureDirectoryExists(this string path)
        {
            var dir = Path.GetDirectoryName(path)!;
            if (!Directory.Exists(dir))
            {
                Directory.CreateDirectory(path: dir);
            }
        }
    }
}
