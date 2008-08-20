
/*****************************************************************************
 *                                                                           *
 *  CilRenderer.cs                                                           *
 *  24 August 2007                                                           *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A class that converts the project tree into compiled assemblies.         *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using System.Text;
using MetaphysicsIndustries.Collections;
using Microsoft.CSharp;
using System.CodeDom.Compiler;
using System.Reflection;

namespace MetaphysicsIndustries.Build
{
    public class CilRenderer : IRenderer
    {
        private static byte[] _dosHeader = { 
            0x4d, 0x5a, 0x90, 0x00, 0x03, 0x00, 0x00, 0x00, 
            0x04, 0x00, 0x00, 0x00, 0xFF, 0xFF, 0x00, 0x00, 
            0xb8, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 
            0x40, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 
            0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 
            0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 
            0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 
            0x00, 0x00, 0x00, 0x00, 0x80, 0x00, 0x00, 0x00, 
            0x0e, 0x1f, 0xba, 0x0e, 0x00, 0xb4, 0x09, 0xcd, 
            0x21, 0xb8, 0x01, 0x4c, 0xcd, 0x21, 0x54, 0x68, 
            0x69, 0x73, 0x20, 0x70, 0x72, 0x6f, 0x67, 0x72, 
            0x61, 0x6d, 0x20, 0x63, 0x61, 0x6e, 0x6e, 0x6f, 
            0x74, 0x20, 0x62, 0x65, 0x20, 0x72, 0x75, 0x6e, 
            0x20, 0x69, 0x6e, 0x20, 0x44, 0x4f, 0x53, 0x20, 
            0x6d, 0x6f, 0x64, 0x65, 0x2e, 0x0d, 0x0d, 0x0a, 
            0x24, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 };

        public object RenderProject(Project project)
        {
            CSharpRenderer renderer = new CSharpRenderer();
            CSharpCodeProvider cscp = new CSharpCodeProvider();
            CompilerParameters options = new CompilerParameters(null, project.Name, true);

            options.GenerateExecutable = false;
            options.GenerateInMemory = true;
            Assembly[] a;
            a = AppDomain.CurrentDomain.GetAssemblies();
            foreach (Assembly an in a)
            {
                string s;
                s = an.CodeBase;

                s = (new System.Uri(s)).LocalPath;
                options.ReferencedAssemblies.Add(s);
            }
            object obj = renderer.RenderProject(project);
            List<string> sourcesList = new List<string>(((Dictionary<Type, string>)obj).Values);
            string[] sources = sourcesList.ToArray();

            CompilerResults results = cscp.CompileAssemblyFromSource(options, sources);

            if ((results.Errors != null && results.Errors.Count > 0) || results.CompiledAssembly == null)
            {
                throw new InvalidOperationException("There were errors while compiling: \r\n" +
                    results.Errors.ToString());
            }

            return results.CompiledAssembly;

            //CilRenderingManager man = new CilRenderingManager(project);
            //
            //Set<Type> types = GatherTypes(project.GlobalNamespace);
            //Set<String> strings = GatherStrings(project);
            //
            //ConstructTokens(types, strings, man);
            //
            //foreach (Type type in types)
            //{
            //
            //}
            //
            //return null;
        }

        private Set<string> GatherStrings(Project project)
        {
            Set<string> strings = new Set<string>("Noun", "Verb", "Adjective");
            return strings;
            //throw new Exception("The method or operation is not implemented.");
        }

        private void ConstructTokens(Set<Type> types, Set<string> strings, CilRenderingManager man)
        {
            throw new Exception("The method or operation is not implemented.");
        }

        private static Set<Type> GatherTypes(Namespace n)
        {
            Set<Type> types = new Set<Type>();
            GatherTypes(n, types);
            return types;
        }

        private static void GatherTypes(Namespace n, Set<Type> types)
        {
            foreach (Type t in n.Types)
            {
                types.Add(t);
            }
            foreach (Namespace n2 in n.Namespaces)
            {
                GatherTypes(n2, types);
            }
        }

        private byte[] ConstructPEHeader(int numberOfSections, DateTime timeStamp, int optionalHeaderSize, bool isDll)
        {
            byte[] header = {   0x50, 0x45, 0x00, 0x00,
                                0x4C, 0x01, 0x00, 0x00,
                                0x00, 0x00, 0x00, 0x00,
                                0x00, 0x00, 0x00, 0x00,
                                0x00, 0x00, 0x00, 0x00,
                                0x00, 0x00, 0x0E, 0x01  };

            header[6] = (byte)((numberOfSections & 0xFF));
            header[7] = (byte)((numberOfSections & 0xFF00) >> 8);

            TimeSpan span = timeStamp - new DateTime(1970, 1, 1, 0, 0, 0);
            int seconds = (int)Math.Truncate(span.TotalSeconds);

            header[ 8] = (byte)((seconds & 0xFF));
            header[ 9] = (byte)((seconds & 0xFF00) >> 8);
            header[10] = (byte)((seconds & 0xFF0000) >> 16);
            header[11] = (byte)((seconds & 0xFF000000) >> 24);

            header[20] = (byte)((optionalHeaderSize & 0xFF));
            header[21] = (byte)((optionalHeaderSize & 0xFF00) >> 8);

            if (isDll)
            {
                header[23] |= 0x20;
            }

            return header;
        }

        private byte[] ConstructPEOptionalHeaderStandardFields()
        {
            byte[] header = {   0x0B, 0x01, 0x06, 0x00, //00|00
                                0x00, 0x00, 0x00, 0x00, //*code size
                                0x00, 0x00, 0x00, 0x00, //*initialized data size
                                0x00, 0x00, 0x00, 0x00, //*unintitialized data size
                                0x00, 0x00, 0x00, 0x00, //10|16 //*entry point rva
                                0x00, 0x00, 0x00, 0x00, //*base of code
                                0x00, 0x00, 0x00, 0x00 };//*base of data

            //

            return header;
        }

        private byte[] ConstructPEOptionalHeaderNTFields()
        {
            byte[] header = {   0x00, 0x00, 0x40, 0x00, 
                                0x00, 0x20, 0x00, 0x00, //20|32
                                0x00, 0x10, 0x00, 0x00, 
                                0x04, 0x00, 0x00, 0x00, 
                                0x00, 0x00, 0x00, 0x00, 
                                0x04, 0x00, 0x00, 0x00, //30|48
                                0x00, 0x00, 0x00, 0x00, 
                                0x00, 0x00, 0x00, 0x00, //*image size
                                0x00, 0x00, 0x00, 0x00, //*header size
                                0x00, 0x00, 0x00, 0x00, //40|64 //*file checksum
                                0x00, 0x00, 0x00, 0x00, //*subsystem & dll flags
                                0x00, 0x00, 0x10, 0x00, //*stack reserve
                                0x00, 0x10, 0x00, 0x00, //*stack commit
                                0x00, 0x00, 0x10, 0x00, //50|80 //*heap reserve
                                0x00, 0x10, 0x00, 0x00, //*heap commit
                                0x00, 0x00, 0x00, 0x00, //*loader flags
                                0x10, 0x00, 0x00, 0x00  };//*number of data directories

            return header;
        }

        private byte[] ConstructPEOptionalHeaderDataDirectories()
        {
            byte[] header = {   0x00, 0x00, 0x00, 0x00, //60|96
                                0x00, 0x00, 0x00, 0x00, 
                                0x00, 0x00, 0x00, 0x00, //*rva and size of import table
                                0x00, 0x00, 0x00, 0x00, //*rva and size of import table
                                0x00, 0x00, 0x00, 0x00, //70|112
                                0x00, 0x00, 0x00, 0x00, 
                                0x00, 0x00, 0x00, 0x00, 
                                0x00, 0x00, 0x00, 0x00, 
                                0x00, 0x00, 0x00, 0x00, //80|128
                                0x00, 0x00, 0x00, 0x00, 
                                0x00, 0x00, 0x00, 0x00, //*relocation table
                                0x00, 0x00, 0x00, 0x00, //*relocation table
                                0x00, 0x00, 0x00, 0x00, //90|144
                                0x00, 0x00, 0x00, 0x00, 
                                0x00, 0x00, 0x00, 0x00, 
                                0x00, 0x00, 0x00, 0x00, 
                                0x00, 0x00, 0x00, 0x00, //A0|160
                                0x00, 0x00, 0x00, 0x00, 
                                0x00, 0x00, 0x00, 0x00, 
                                0x00, 0x00, 0x00, 0x00, 
                                0x00, 0x00, 0x00, 0x00, //B0|176
                                0x00, 0x00, 0x00, 0x00, 
                                0x00, 0x00, 0x00, 0x00, 
                                0x00, 0x00, 0x00, 0x00, 
                                0x00, 0x00, 0x00, 0x00, //C0|192 //*rva and size of import address table
                                0x00, 0x00, 0x00, 0x00, //*rva and size of import address table
                                0x00, 0x00, 0x00, 0x00, 
                                0x00, 0x00, 0x00, 0x00, 
                                0x00, 0x00, 0x00, 0x00, //D0|208 //*CLI header
                                0x00, 0x00, 0x00, 0x00, //*CLI header
                                0x00, 0x00, 0x00, 0x00, 
                                0x00, 0x00, 0x00, 0x00  };

            return header;
        }

        private byte[] ConstructSectionHeader()
        {
            byte[] header = 
                {
                    0x00, 0x00, 0x00, 0x00, //name
                    0x00, 0x00, 0x00, 0x00, //name
                    0x00, 0x00, 0x00, 0x00, //*total size of section in bytes
                    0x00, 0x00, 0x00, 0x00, //*virtual address (see docs page 303)
                    0x00, 0x00, 0x00, 0x00, //*size of raw data (see docs page 303)
                    0x00, 0x00, 0x00, 0x00, //*pointer to raw data (see docs page 303)
                    0x00, 0x00, 0x00, 0x00, //*rva of relocations section
                    0x00, 0x00, 0x00, 0x00, //pointer to line numbers, always 0
                    0x00, 0x00,             //*number of relocations
                    0x00, 0x00,             //number of line numbers, always 0
                    0x00, 0x00, 0x00, 0x00, //section's characteristics flags (see below)
                };

            //characteristics flags
            //IMAGE_SCN_CNT_CODE                0x00000020  Section contains executable code.
            //IMAGE_SCN_CNT_INITIALIZED_DATA    0x00000040  Section contains initialized data.
            //IMAGE_SCN_CNT_UNINITIALIZED_DATA  0x00000080  Section contains uninitialized data.
            //IMAGE_SCN_MEM_EXECUTE             0x20000000  Section can be executed as code.
            //IMAGE_SCN_MEM_READ                0x40000000  Section can be read.
            //IMAGE_SCN_MEM_WRITE               0x80000000  Section can be written to.

            return header;
        }
    }
}


