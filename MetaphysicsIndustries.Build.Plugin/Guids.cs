// Guids.cs
// MUST match guids.h
using System;

namespace MetaphysicsIndustries.Build.Plugin
{
    static class GuidList
    {
        public const string guidMetaphysicsIndustries_Build_PluginPkgString = "4203638c-a5da-49b3-814f-7cf7cf160971";
        public const string guidMetaphysicsIndustries_Build_PluginCmdSetString = "fa256cbf-87a5-454d-b219-36b4e339f756";
        public const string guidEditorFactoryString = "a9eed1ab-cd9f-437b-9054-c058c8c215e3";

        public static readonly Guid guidMetaphysicsIndustries_Build_PluginPkg = new Guid(guidMetaphysicsIndustries_Build_PluginPkgString);
        public static readonly Guid guidMetaphysicsIndustries_Build_PluginCmdSet = new Guid(guidMetaphysicsIndustries_Build_PluginCmdSetString);
        public static readonly Guid guidEditorFactory = new Guid(guidEditorFactoryString);
    };
}