//------------------------------------------------------------------------------
// <copyright file="RegPkg.cs" company="Microsoft">
//     Copyright (c) Microsoft Corporation.  All rights reserved.
// </copyright>
//------------------------------------------------------------------------------

namespace Microsoft.VisualStudio.Tools {

    using Microsoft.VisualStudio.Shell;
    using Microsoft.VisualStudio.Shell.Interop;
    using Microsoft.Win32;
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.Design.Serialization;
    using System.Diagnostics;
    using System.Globalization;
    using System.IO;
    using System.Reflection;
    using System.Text;

    /// <include file='doc\RegPkg.uex' path='docs/doc[@for="RegPkg"]/*' />
    /// <devdoc>
    /// Registers a Visual Studio package.
    /// </devdoc>
    public sealed class RegPkg {

        private const short MODE_REGISTER = 0x01;
        private const short MODE_VRG = 0x02;
        private const short MODE_REG = 0x03;
        private const short MODE_RGS = 0x04;
        private const short MODE_RGS_RGM = 0x05;
        private const short MODE_UNREGISTER = 0x06;

        private static bool consoleMode;
        private static string outFile;

        /// <devdoc>
        ///     Private constructor to avoid creation of instances of this class.
        /// </devdoc>
        private RegPkg() {}

        /// <devdoc>
        ///     Calculates the default registry root from the assembly.
        /// </devdoc>
        private static string CalculateRoot(string fileName) {

            string root = null;
            bool packageDefined = false;
            try 
            {
                Assembly a = Assembly.LoadFrom(fileName);
                foreach(Type t in a.GetTypes())
                {
                    // Support attribute on package not derived from Package
                    if (typeof(IVsPackage).IsAssignableFrom(t) && t != typeof(Package) && !t.IsAbstract)
                    {
                        packageDefined = true;
                        foreach(DefaultRegistryRootAttribute attr in t.GetCustomAttributes(typeof(DefaultRegistryRootAttribute), true)) {
                            string localRoot = attr.Root;
                            if (root != null && !root.Equals(localRoot)) {
                                throw new ArgumentException(SR.GetString(SR.RegPkg_MultipleRegistryRoots));
                            }
                            root = localRoot;
                        }
                    }
                }
            }
            catch (ReflectionTypeLoadException e) 
            {
                // display detailed information to explain why the types failed to load
                foreach (Exception loaderException in e.LoaderExceptions)
                {
                    string errString = loaderException.Message;
                    Console.Error.WriteLine(errString);
                    Debug.WriteLine(errString);
                }

                // rethrow original exception
                throw;
            }

            if ( !packageDefined )
            {
                throw new ArgumentException(SR.GetString(SR.RegPkg_NoPackage));
            }
            if (root == null) {
                throw new ArgumentException(SR.GetString(SR.RegPkg_NoRegistryRoot));
            }

            return root;
        }

        /// <include file='doc\RegPkg.uex' path='docs/doc[@for="RegPkg.CreateReg"]/*' />
        /// <devdoc>
        /// Creates regfile format data for the given file name.
        /// </devdoc>
        public static string CreateReg(string fileName, string regRoot, RegistrationMethod registrationMethod) {

            if (fileName == null) {
                throw new ArgumentNullException("fileName");
            }

            // Calcuate the registry root
            //
            if (regRoot == null) {
                regRoot = CalculateRoot(fileName);
            }

            RegFileHive hive = new RegFileHive(regRoot);
            RegPkgContext cxt = new RegPkgContext(hive, true, registrationMethod);
            ProcessAssembly(fileName, hive, cxt, true, MODE_REG);
            return hive.ToString();
        }

        /// <include file='doc\RegPkg.uex' path='docs/doc[@for="RegPkg.CreateRgs"]/*' />
        /// <devdoc>
        /// Creates rgsfile format data for the given file name.
        /// </devdoc>
        public static string[] CreateRgs(string fileName, string regRoot, bool createRgm, RegistrationMethod registrationMethod) {

            if (fileName == null) {
                throw new ArgumentNullException("fileName");
            }

            // Calcuate the registry root
            //
            if (regRoot == null) {
                regRoot = CalculateRoot(fileName);
            }

            RgsFileHive hive = new RgsFileHive(regRoot, createRgm);
            RegPkgContext cxt = new RegPkgContext(hive, true, registrationMethod);
            ProcessAssembly(fileName, hive, cxt, true, MODE_RGS);
            return hive.GetStrings();
        }

        /// <include file='doc\RegPkg.uex' path='docs/doc[@for="RegPkg.CreateVrg"]/*' />
        /// <devdoc>
        /// Creates vrgfile format data for the given file name.
        /// </devdoc>
        public static string CreateVrg(string fileName, string regRoot, RegistrationMethod registrationMethod) {

            if (fileName == null) {
                throw new ArgumentNullException("fileName");
            }

            // Calcuate the registry root
            //
            if (regRoot == null) {
                regRoot = CalculateRoot(fileName);
            }

            RegFileHive hive = new VrgFileHive(regRoot);
            RegPkgContext cxt = new RegPkgContext(hive, true, registrationMethod);
            ProcessAssembly(fileName, hive, cxt, true, MODE_VRG);
            return hive.ToString();
        }

        /// <devdoc>
        ///     This method looks for the MsiTokenAttribute with the given name,
        ///     and if it finds it, returns the value.  If it doesn't find it
        ///     it will return "name", which is the default value of the token.
        /// </devdoc>
        private static string GetTokenValue(Type componentType, string name) {
            object[] attrs = componentType.GetCustomAttributes(typeof(MsiTokenAttribute), true);
            foreach(MsiTokenAttribute attr in attrs) {
                if (attr.Name.Equals(name)) {
                    return attr.Value;
                }
            }
            return name;
        }

        /// <devdoc>
        ///     Helper routine.  Returns "true" if value matches arg.
        ///     Does some smart checking based on arguments that can
        ///     have colons.
        /// </devdoc>
        private static bool IsArg(string value, string arg, bool supportColon) {
            // if "arg" has a : in it, parse that off.
            //
            if (supportColon) {
                int index = value.IndexOf(':');
                if (index != -1) {
                    value = value.Substring(0, index);
                }
            }
            return string.Compare(value, arg, StringComparison.OrdinalIgnoreCase) == 0;
        }

        /// <devdoc>
        ///     Main entry point.  Usage:
        ///
        ///     regpkg [/root:<root>] [/regfile:<regfile>] [/rgsfile:<rgsfile> [/rgm]] [/vrgfile:<vrgfile>] [/codebase | /assembly] [/unregister] AssemblyPath
        ///
        ///     Option                  Description
        ///     ------------------------------------
        ///     /root:root              The Visual Studio root to apply the registration to.  If no
        ///                             root is specified the root will be taken from the
        ///                             DefaultRegistryRootAttribute on the packages in the assembly.
        ///                             If there is more than one root listed, this is an error and
        ///                             registration will terminate.
        ///     /regfile:regfile        Instead of making changes to the registry, this option will
        ///                             route changes to the provided registry file.  Cannot be used
        ///                             in conjunction with /vrgfile or /rgsfile.
        ///     /rgsfile:rgsfile        Instead of making changes to the registry, this option will
        ///                             route changes to the provided registry file.  Cannot be used
        ///                             in conjunction with /vrgfile or /regfile.
        ///     /rgm                    Only valid when used in conjunction with /rgsfile, this option
        ///                             will generate a corresponding rgm merge file.
        ///     /vrgfile:vrgfile        Instead of making changes to the registry, this option will
        ///                             create a MSI compliant vrg file.  Cannot be used in
        ///                             conjunction with /root or /regfile or /rgsfile
        ///     /codebase | /assembly   Registers objects with the CodeBase specification in the registry
        ///                             if /codebase is specified.  Registers objects with the Assembly
        ///                             specification in the registry.  Overrides the default setting of 
        ///                             the package and its objects.
        ///     /unregister             Removes the registration information from the registry.  
        ///                             Cannot be used with /regfile or /vrgfile
        ///     AssemblyPath            The path to the file name to register.
        ///
        /// </devdoc>
        private static int Main(string[] arguments) {

            string fileName;
            string regRoot;
            RegistrationMethod registrationMethod;

            consoleMode = true;

            try {
                switch(ParseArgs(arguments, out fileName, out regRoot, out outFile, out registrationMethod)) {
                    case MODE_REGISTER:
                        Register(fileName, regRoot, registrationMethod);
                        break;
                    case MODE_VRG:
                        WriteFile(CreateVrg(fileName, regRoot, registrationMethod), outFile);
                        break;
                    case MODE_REG:
                        WriteFile(CreateReg(fileName, regRoot, registrationMethod), outFile);
                        break;
                    case MODE_RGS:
                        WriteFile(CreateRgs(fileName, regRoot, false, registrationMethod)[0], outFile);
                        break;
                    case MODE_RGS_RGM:
                        string[] files = CreateRgs(fileName, regRoot, true, registrationMethod);
                        WriteFile(files[0], outFile);
                        WriteFile(files[1], Path.ChangeExtension(outFile, ".rgm"));
                        break;
                    case MODE_UNREGISTER:
                        Unregister(fileName, regRoot, registrationMethod);
                        break;
                    default:
                        for (int i = 1; i <= 9; i++) {
                            WriteLine(SR.GetString("RegPkg_Usage" + i));
                        }
                        break;
                }
            }
            catch (Exception e) {

                if (e is ReflectionTypeLoadException) {
                    Console.Error.WriteLine(SR.GetString(SR.RegPkg_Error, e.Message));
                    foreach(Exception exLoader in ((ReflectionTypeLoadException)e).LoaderExceptions) {
                        Console.Error.WriteLine(exLoader.Message);
                    }
                }
                else {
                    while (e != null) {
                        if (e.Message != null && e.Message.Length > 0) {
                            Console.Error.WriteLine(SR.GetString(SR.RegPkg_Error, e.Message));
                        }
                        e = e.InnerException;
                    }
                }
                return 1;
            }
            return 0;
        }

        /// <devdoc>
        ///     Parses arguments.  Throws an exception if there is an error in argument parsing.
        ///     Returns a MODE constant to register in a partiulcar mode, or 0 to do nothing.
        /// </devdoc>
        private static short ParseArgs(string[] arguments, out string fileName, out string regRoot, out string outFile, out RegistrationMethod registrationMethod) {

            short mode = 0;
            bool createRgm = false;
            regRoot = null;
            outFile = null;
            fileName = null;

            registrationMethod = RegistrationMethod.Default;

            for (int i = 0; i < arguments.Length; i++) {
                string arg = arguments[i];
                if (arg.Length == 0) {
                    continue;
                }
                if (arg[0] == '/' || arg[0] == '-') {
                    arg = arg.Substring(1);
                }
                else {
                    if (fileName != null) {
                        throw new ArgumentException(SR.GetString(SR.RegPkg_MultipleFiles));
                    }
                    fileName = arg;
                    if (!File.Exists(fileName)) {
                        throw new ArgumentException(SR.GetString(SR.RegPkg_FileNotExist, fileName));
                    }
                    continue;
                }

                if (IsArg(arg, "unregister", false)) {
                    ValidateMode(mode, MODE_UNREGISTER);
                    mode = MODE_UNREGISTER;
                }
                else if (IsArg(arg, "regfile", true)) {
                    ValidateMode(mode, MODE_REG);
                    mode = MODE_REG;
                    outFile = ParseSubArg(arg);
                }
                else if (IsArg(arg, "rgsfile", true)) {
                    ValidateMode(mode, MODE_RGS);
                    mode = MODE_RGS;
                    outFile = ParseSubArg(arg);
                }
                else if (IsArg(arg, "vrgfile", true)) {
                    ValidateMode(mode, MODE_VRG);
                    mode = MODE_VRG;
                    outFile = ParseSubArg(arg);
                }
                else if (IsArg(arg, "codebase", true))
                {
                    if (registrationMethod != RegistrationMethod.Default)
                        throw new ArgumentException(SR.GetString(SR.RegPkg_MultipleRegistrationMethods));
                    registrationMethod = RegistrationMethod.CodeBase;
                }
                else if (IsArg(arg, "assembly", true))
                {
                    if (registrationMethod != RegistrationMethod.Default)
                        throw new ArgumentException(SR.GetString(SR.RegPkg_MultipleRegistrationMethods));
                    registrationMethod = RegistrationMethod.Assembly;
                }

                else if (IsArg(arg, "root", true)) {
                    if (regRoot != null) {
                        throw new ArgumentException(SR.GetString(SR.RegPkg_MultipleRoots));
                    }
                    regRoot = ParseSubArg(arg);
                }
                else if (IsArg(arg, "rgm", false)) {
                    createRgm = true;
                }
                else if (IsArg(arg, "?", false) || IsArg(arg, "help", false)) {
                    // abort the parse loop.  Returning a zero mode
                    // will cause main to print the usage.
                    return 0;
                }
                else {
                    throw new ArgumentException(SR.GetString(SR.RegPkg_InvalidParameter, arg));
                }
            }

            if (mode == 0 && fileName != null) {
                mode = MODE_REGISTER;
            }

            if (createRgm) {
                if (mode != MODE_RGS) {
                    throw new ArgumentException(SR.GetString(SR.RegPkg_RgmNeedsRgs));
                }
                else {
                    mode = MODE_RGS_RGM;
                }
            }

            if (mode != 0 && fileName == null) {
                throw new ArgumentException(SR.GetString(SR.RegPkg_NoFileSpecified));
            }

            return mode;
        }

        /// <devdoc>
        ///     Parses a sub argument.  Sub arguments are arguments that
        ///     come after a ":" in an argument.
        /// </devdoc>
        private static string ParseSubArg(string arg) {
            // First, check if anything lives after the : in arg
            int index = arg.IndexOf(':');
            if (index == -1) {
                throw new ArgumentException(SR.GetString(SR.RegPkg_MalformedArg, arg));
            }

            string subArg = null;

            index++;
            if (index < arg.Length) {
                subArg = arg.Substring(index).Trim();
            }

            if (subArg == null || subArg.Length == 0) {
                throw new ArgumentException(SR.GetString(SR.RegPkg_MissingSubarg, arg));
            }

            return subArg;
        }

        /// <devdoc>
        ///     This is the core registration routine.  It takes in a file and
        ///     a Hive object and creates the assembly information on the hive.
        /// </devdoc>
        private static void ProcessAssembly(string fileName, Hive hive, RegPkgContext cxt, bool register, short mode) {

            // Open the assembly and grock its data.  For each interesting type
            // we need to set it into our context.
            //
            Assembly a = Assembly.LoadFrom(fileName);
            AssemblyName name = a.GetName();

            string regText = null; 
            string rootText = SR.GetString(SR.RegPkg_NotifyRoot, hive.Root);

            switch (mode)
            {
                case MODE_REGISTER:
                    regText = SR.GetString(SR.RegPkg_NotifyFileRegistering, name.Name, name.Version);
                    break;

                case MODE_VRG:
                    regText = SR.GetString(SR.RegPkg_NotifyFileCreatingVRG, name.Name, name.Version, outFile);
                    break;

                case MODE_REG:
                    regText = SR.GetString(SR.RegPkg_NotifyFileCreatingREG, name.Name, name.Version, outFile);
                    break;

                case MODE_RGS:
                case MODE_RGS_RGM:
                    regText = SR.GetString(SR.RegPkg_NotifyFileCreatingRGS, name.Name, name.Version, outFile);
                    break;

                case MODE_UNREGISTER:
                    regText = SR.GetString(SR.RegPkg_NotifyFileUnregistering, name.Name, name.Version);
                    break;

                default:
                    throw new ArgumentException();
            }

            int maxText = rootText.Length;
            if (regText.Length > maxText)
            {
                maxText = regText.Length;
            }

            string b = new string('-', maxText);

            WriteLine(regText);
            WriteLine(rootText);
            WriteLine(b);

            // We need to sort types and attributes so that our output
            // is consistent.
            SortedList<Type,ArrayList> registrationTypes = new SortedList<Type, ArrayList>(TypeComparer.Default);

            foreach(Type t in a.GetTypes()) {

                // Seach the custom attributes of this type for something that
                // derives from RegistrationAttribute.  If we find it, register
                // it.
                //
                if (!t.IsAbstract) {
                    foreach (object attr in t.GetCustomAttributes(true)) {
                        if (attr is RegistrationAttribute) {
                            ArrayList list;
                            if (!registrationTypes.TryGetValue(t, out list)) {
                                list = new ArrayList();
                                registrationTypes.Add(t, list);
                            }

                            list.Add(attr);
                        }
                    }
                }
            }

            // Check if there is something to register. If no registration
            // attribute is provided, then raise an exception to notify the
            // user that nothing will happen.
            if (registrationTypes.Count == 0)
            {
                throw new ArgumentException(SR.GetString(SR.RegPkg_NoRegistrationData));
            }

            foreach(KeyValuePair<Type, ArrayList> kv in registrationTypes) {

                bool setType = false;
                kv.Value.Sort(RegistrationAttributeComparer.Default);

                foreach (RegistrationAttribute regAttr in kv.Value) {
                    // Setup the data in our context for this type.
                    //
                    if (!setType) {
                        setType = true;
                        cxt.SetType(kv.Key);
                    }

                    if (register)
                    {
                        regAttr.Register(cxt);
                    }
                    else
                    {
                        regAttr.Unregister(cxt);
                    }
                }
            }

            WriteLine(SR.GetString(SR.RegPkg_Success, name.Name));
        }

        /// <include file='doc\RegPkg.uex' path='docs/doc[@for="RegPkg.Register"]/*' />
        /// <devdoc>
        /// Public API that registers the given filename under the given root.  If
        /// no root is specified this uses the default root for the assembly.
        /// </devdoc>
        public static void Register(string fileName, string regRoot, RegistrationMethod registrationMethod) {

            // Calcuate the registry root
            //
            if (regRoot == null) {
                regRoot = CalculateRoot(fileName);
            }

            RegHive hive = new RegHive(regRoot);
            RegPkgContext cxt = new RegPkgContext(hive, false, registrationMethod);
            ProcessAssembly(fileName, hive, cxt, true, MODE_REGISTER);
            hive.Close();
        }

        /// <include file='doc\RegPkg.uex' path='docs/doc[@for="RegPkg.Unregister"]/*' />
        /// <devdoc>
        /// Public API that unregisters the given file name for the given root.  If
        /// no root is specified this uses the default root for the assembly.
        /// </devdoc>
        public static void Unregister(string fileName, string regRoot, RegistrationMethod registrationMethod) {
            // Calcuate the registry root
            //
            if (regRoot == null) 
            {
                regRoot = CalculateRoot(fileName);
            }

            RegHive hive = new RegHive(regRoot);
            RegPkgContext cxt = new RegPkgContext(hive, false, registrationMethod);
            ProcessAssembly(fileName, hive, cxt, false, MODE_UNREGISTER);
            hive.Close();
        }

        /// <devdoc>
        ///     Validates that the new mode is compatible with the current mode.
        /// </devdoc>
        private static void ValidateMode(int currentMode, int mode) {
            if (currentMode != 0) {
                string errCode = "RegPkg_InvalidMode" + currentMode.ToString(CultureInfo.InvariantCulture) + mode.ToString(CultureInfo.InvariantCulture);
                throw new ArgumentException(SR.GetString(errCode));
            }
        }

        /// <devdoc>
        ///     Takes a string of data and writes it to a file.
        /// </devdoc>
        private static void WriteFile(string data, string fileName) {
            using (FileStream fs = new FileStream(fileName, FileMode.Create))
            {
                using (TextWriter writer = new StreamWriter(fs))
                {
                    writer.Write(data);
                    writer.Flush();
                }
            }
        }

        /// <devdoc>
        ///     Console wrapper that outputs to the console, but only if
        ///     we were invoked through Main.
        /// </devdoc>
        private static void WriteLine(string line) {
            if (consoleMode) {
                Console.WriteLine(line);
            }
            // Always output the string to the debugger
            Debug.WriteLine(line);

        }

        /// <devdoc>
        ///     Compares registration attributes to sort them.
        /// </devdoc>
        private sealed class RegistrationAttributeComparer : IComparer {
            public static RegistrationAttributeComparer Default = new RegistrationAttributeComparer();

            public int Compare(object a, object b) {
                RegistrationAttribute ra = (RegistrationAttribute)a;
                RegistrationAttribute rb = (RegistrationAttribute)b;

                int result = string.Compare(ra.GetType().FullName, rb.GetType().FullName, StringComparison.Ordinal);
                if (result == 0 && ra.GetType() == rb.GetType()) {
                    foreach(PropertyDescriptor prop in TypeDescriptor.GetProperties(ra.GetType())) {
                        if (typeof(IComparable).IsAssignableFrom(prop.PropertyType)) {
                            IComparable valueA = prop.GetValue(ra) as IComparable;
                            IComparable valueB = prop.GetValue(rb) as IComparable;
                            if (valueA != null && valueB != null) {
                                result = valueA.CompareTo(valueB);
                                if (result != 0) {
                                    break;
                                }
                            }

                        }
                        else if (prop.PropertyType == typeof(Type)) {
                            Type valueA = prop.GetValue(ra) as Type;
                            Type valueB = prop.GetValue(rb) as Type;
                            if (valueA != null && valueB != null) {
                                result = string.Compare(valueA.FullName, valueB.FullName, StringComparison.Ordinal);
                                if (result != 0) {
                                    break;
                                }
                            }
                        }
                        else {
                            object valueA = prop.GetValue(ra);
                            object valueB = prop.GetValue(rb);
                            if (valueA != null && valueB != null) {
                                result = string.Compare(valueA.ToString(), valueB.ToString(), StringComparison.Ordinal);
                                if (result != 0) {
                                    break;
                                }
                            }
                        }
                    }

                }

                return result;
            }
        }

        /// <devdoc>
        ///     Compares types to sort them.
        /// </devdoc>
        private sealed class TypeComparer : IComparer<Type> {
            public static TypeComparer Default = new TypeComparer();
            public int Compare(Type x, Type y) {
                return string.Compare(x.FullName, y.FullName, StringComparison.Ordinal);
            }

            public bool Equals(Type x, Type y) {
                return x == y;
            }

            public int GetHashCode(Type obj) {
                return obj.GetHashCode();
            }

        }

        /// <devdoc>
        ///     Abstraction around the registry itself.
        /// </devdoc>
        private abstract class Hive {

            public abstract string Root { get; }
            public abstract RegistrationAttribute.Key CreateKey(string name);

            public abstract void RemoveKey(string name);
            public abstract void RemoveKeyIfEmpty(string name);
            public abstract void RemoveValue(string name, string valuename);

            protected string EscapePath(string path) {
                StringBuilder builder = new StringBuilder(path.Length);
                string[] parts = path.Split(new char[] {'\\'});
                foreach(string part in parts) {
                    if (builder.Length > 0) builder.Append("\\\\");
                    builder.Append(part);
                }
                return builder.ToString();
            }

            public virtual string GetComponentPath(Type componentType) {
                if (componentType != null) {
                    string path = componentType.Assembly.CodeBase;
                    path = new Uri(path).LocalPath;
                    path = Path.GetDirectoryName(path);
                    return path;
                }
                return null;
            }

            public virtual string GetCodeBase(Type componentType) {
                if (componentType != null) {
                   string codeBase = componentType.Assembly.CodeBase;
                   codeBase = new Uri(codeBase).LocalPath;
                   return codeBase;
                }
                return null;
            }

            public virtual string GetInprocServerPath(Type componentType) {

                if (componentType != null) {
                    string module = "mscoree.dll";
                    string path = module;

                    try {
                        ProcessModuleCollection modules = Process.GetCurrentProcess().Modules;
                        foreach (ProcessModule m in ((IEnumerable)modules)) {
                            if (string.Compare(m.ModuleName, module, StringComparison.OrdinalIgnoreCase) == 0) {
                                path = m.FileName;
                                break;
                            }
                        }
                    }
                    catch (Exception) {
                    }

                    return path;
                }

                return null;
            }
        }

        /// <devdoc>
        ///     Hive object that is used to produce .REG file data.
        /// </devdoc>
        private class RegFileHive : Hive {

            private readonly string root;
            private StringBuilder builder;
            private ArrayList children = new ArrayList();

            public RegFileHive(string regRoot) {
                builder = new StringBuilder();
                root = string.Format(CultureInfo.InvariantCulture, @"HKEY_LOCAL_MACHINE\{0}", regRoot);
            }

            public override string Root
            {
                get
                {
                    return root;
                }
            }

            protected virtual void AddHeader(StringBuilder b) {
                b.Append("REGEDIT4\r\n\r\n");
            }

            public override RegistrationAttribute.Key CreateKey(string name) {
                RegFileKey key = new RegFileKey(root, name);
                children.Add(key);
                return key;
            }

            public override void RemoveKey(string name)
            {
                return;
            }

            public override void RemoveKeyIfEmpty(string name)
            {
                return;
            }

            public override void RemoveValue(string name, string valuename)
            {
                return;
            }

            public override string GetComponentPath(Type componentType) {
                return EscapePath(base.GetComponentPath(componentType));
            }

            public override string GetCodeBase(Type componentType) {
                return EscapePath(base.GetCodeBase(componentType));
            }

            public override string GetInprocServerPath(Type componentType) {
                return EscapePath(base.GetInprocServerPath(componentType));
            }

            public override string ToString() {
                AddHeader(builder);
                foreach(RegFileKey key in children) {
                    builder.Append(key.ToString());
                }
                children.Clear();
                builder.Append("\r\n");
                return builder.ToString();
            }
        }

        /// <devdoc>
        ///     Key object that is used to produce .REG file data.
        /// </devdoc>
        private sealed class RegFileKey : RegistrationAttribute.Key {

            private StringBuilder builder;
            private string root;
            private string name;
            private ArrayList children = new ArrayList();

            internal RegFileKey(string root, string name) {
                this.builder = new StringBuilder();
                this.root = root;
                this.name = name;

                // Now fill in the string builder.
                //
                string[] subnames = name.Split(new char[] {'\\'});
                string prefix = String.Format(CultureInfo.InvariantCulture, "[{0}", root);
                StringBuilder key = new StringBuilder(prefix, prefix.Length + name.Length + 1);

                foreach(string subname in subnames) {
                    key.Append("\\");
                    key.Append(subname);
                    builder.Append(key);
                    builder.Append("]\r\n");
                }
            }

            public override void Close() {
            }

            public override RegistrationAttribute.Key CreateSubkey(string name) {
                RegFileKey key = new RegFileKey(string.Format(CultureInfo.InvariantCulture, "{0}\\{1}", root, this.name), name);
                children.Add(key);
                return key;
            }

            public override void SetValue(string valueName, object value) {
                if (valueName == null || valueName.Length == 0) {
                    valueName = "@";
                }
                else {
                    valueName = string.Format(CultureInfo.InvariantCulture, "\"{0}\"", valueName);
                }

                if (value == null) {
                    throw new ArgumentNullException("value");
                }

                // Only support string and dword values
                if (value.GetType().IsPrimitive) {
                    builder.AppendFormat("{0}=dword:{1:X8}\r\n", valueName, value);
                }
                else {
                    builder.AppendFormat("{0}=\"{1}\"\r\n", valueName, value);
                }
            }

            public override string ToString() {
                foreach(RegFileKey key in children) {
                    builder.Append(key.ToString());
                }
                children.Clear();
                return builder.ToString();
            }
        }

        /// <devdoc>
        ///     Hive object that is used to directly write to the registry
        /// </devdoc>
        private sealed class RegHive : Hive {

            private RegistryKey root;
            private string regRoot;

            public RegHive(string regRoot) {
                this.regRoot = regRoot;
                root = Registry.LocalMachine.CreateSubKey(regRoot);
            }

            public override string Root
            {
                get
                {
                    return regRoot;
                }
            }

            public void Close() {
                root.Close();
            }

            public override RegistrationAttribute.Key CreateKey(string name) {
                return new RegKey(root.CreateSubKey(name));
            }

            public override void RemoveKey(string name)
            {
                using (RegistryKey sub = root.OpenSubKey(name))
                {
                    if (sub != null)
                    {
                        root.DeleteSubKeyTree(name);
                    }
                }
            }

            public override void RemoveKeyIfEmpty(string name)
            {
                using (RegistryKey sub = root.OpenSubKey(name))
                {
                    if (sub == null)
                        return; // already deleted, nothing to do

                    if (sub.GetSubKeyNames().Length == 0
                        && sub.GetValueNames().Length == 0)
                    {
                        root.DeleteSubKey(name);
                    }
                }
            }

            public override void RemoveValue(string name, string valuename)
            {
                using (RegistryKey key = root.OpenSubKey(name, true))
                {
                    if (null != key)
                    {
                        key.DeleteValue(valuename, false);
                    }
                }
            }
        }

        /// <devdoc>
        ///     Key object that is used to produce .REG file data.
        /// </devdoc>
        private sealed class RegKey : RegistrationAttribute.Key {

            private RegistryKey key;

            internal RegKey(RegistryKey key) {
                if (key == null)
                    throw new ArgumentNullException("key");
                this.key = key;
            }

            public override void Close() {
                key.Close();
            }

            public override RegistrationAttribute.Key CreateSubkey(string name) {
                return new RegKey(key.CreateSubKey(name));
            }

            public override void SetValue(string valueName, object value) {

                // short is interpreted as a stringf by RegistryKey.
                //
                if (value is short) {
                    value = (int)(short)value;
                }
                key.SetValue(valueName, value);
            }
        }

        private sealed class RegPkgContext : RegistrationAttribute.RegistrationContext {

            private Hive hive;
            private bool escapePaths;
            private Type componentType;
            private RegistrationMethod registrationMethod;

            private TextWriter log;

            internal RegPkgContext(Hive hive, bool escapePaths, RegistrationMethod registerUsing) {
                this.hive = hive;
                this.escapePaths = escapePaths;
                this.registrationMethod = registerUsing;
            }

            public override string ComponentPath {
                get {
                    return hive.GetComponentPath(ComponentType);
                }
            }

            public override Type ComponentType {
                get {
                    return componentType;
                }
            }

            public override string InprocServerPath {
                get {
                    return hive.GetInprocServerPath(ComponentType);
                }
            }

            public override string CodeBase 
            {
                get {
                    return hive.GetCodeBase(ComponentType);
                }
            }

            public override RegistrationMethod RegistrationMethod
            {
                get
                {
                    return registrationMethod;
                }
            }

            public override TextWriter Log {
                get {
                    if (log == null) {
                        if (consoleMode) {
                            log = Console.Out;
                        }
                        else {
                            log = new StringWriter(CultureInfo.CurrentUICulture);
                        }
                    }

                    return log;
                }
            }

            public override RegistrationAttribute.Key CreateKey(string name) {
                return hive.CreateKey(name);
            }

            public override void RemoveKey(string name) 
            {
                hive.RemoveKey(name);
            }

            public override void RemoveKeyIfEmpty(string name)
            {
                hive.RemoveKeyIfEmpty(name);
            }

            public override void RemoveValue(string name, string valuename)
            {
                hive.RemoveValue(name, valuename);
            }


            /// <devdoc>
            /// Escape the string if needed
            /// This is used by the implementation of the Register method on attributes so that paths be escaped when
            /// needed. The attribute itself does not know if we are writting to a .reg file or directly to the registry.
            /// </devdoc>
            public override string EscapePath(string path) 
            {

                if (escapePaths) {
                    StringBuilder builder = new StringBuilder(path.Length);
                    string[] parts = path.Split(new char[] {'\\'});
                    foreach(string part in parts) {
                        if (builder.Length > 0) builder.Append("\\\\");
                        builder.Append(part);
                    }
                    return builder.ToString();
                }

                return path;
            }

            internal void SetType(Type t) {
                componentType = t;
            }
        }

        /// <devdoc>
        ///     Hive object that is used to produce .REG file data.
        /// </devdoc>
        private class RgsFileHive : Hive {

            private string                        root;
            private StringBuilder                 rgsBuilder;
            private Hashtable                     rgmHash;
            private ArrayList                     rgmKeys;
            private RgsFileKey                    rootKey;
            private RegistrationAttribute.Key     createKey;

            public RgsFileHive(string regRoot, bool createRgm) {
                root = regRoot;
                rgsBuilder = new StringBuilder();

                if (createRgm) {
                    rgmHash = new Hashtable();
                    rgmKeys = new ArrayList();
                }

                if (createRgm) {
                    rootKey = new RgsFileKey();
                    createKey = rootKey.CreateRegRootKey(regRoot, this);
                }
                else {
                    rootKey = new RgsFileKey();
                    createKey = rootKey.CreateSubkey(regRoot);
                }
            }

            public override string Root
            {
                get
                {
                    return root;
                }
            }

            public override RegistrationAttribute.Key CreateKey(string name) {
                return createKey.CreateSubkey(name);
            }

            public override void RemoveKey(string name) {
                return;
            }

            public override void RemoveKeyIfEmpty(string name)
            {
                return;
            }

            public override void RemoveValue(string keyName, string valueName)
            {
                return ;
            }

            public override string GetComponentPath(Type componentType) {

                string componentPath = null;

                if (componentType != null) {
                    componentPath = string.Format(CultureInfo.InvariantCulture, "[{0}]", RegPkg.GetTokenValue(componentType, "$ComponentPath"));
                    
                    // If we have been asked to generate an RGM, create a key for this component path
                    string componentID = string.Format(CultureInfo.InvariantCulture, "{0}_Path", componentType.Name.Replace('.', '_'));
                    componentPath = CreateSubstitutionString(componentID, componentPath, false);
                }

                return componentPath;
            }

            public override string GetCodeBase(Type componentType) {
 
                string message = "MSI based CodeBase registration not yet implemented";

                return message;
            }

            public override string GetInprocServerPath(Type componentType) {

                string inprocServerPath = null;

                if (componentType != null) {
                    inprocServerPath = string.Format(CultureInfo.InvariantCulture, "[{0}]mscoree.dll", RegPkg.GetTokenValue(componentType, "SystemFolder"));
                    inprocServerPath = CreateSubstitutionString("MSCOREE_PATH", inprocServerPath, false);
                }

                return inprocServerPath;
            }

            internal string CreateSubstitutionString(string substitution, string value, bool quote) {
                if (rgmHash != null) {
                    string existing = (string)rgmHash[substitution];
                    if (existing != null && !existing.Equals(value)) {
                        throw new InvalidOperationException(SR.GetString(SR.RegPkg_DuplicateSubstitution, substitution, existing, value));
                    }
                    if (quote) {
                        value = string.Format(CultureInfo.InvariantCulture, "\"{0}\"", value);
                    }

                    rgmHash[substitution] = value;
                    if (existing == null) {
                        rgmKeys.Add(substitution);
                    }

                    return string.Format(CultureInfo.InvariantCulture, "%{0}%", substitution);
                }
                return value;
            }

            public override string ToString() {
  //              Debug.Fail("Call GetStrings instead");
                return string.Empty;
            }

            public string[] GetStrings() {

                string[] retVal;

                // First, all of the children.  We can get to them simply by
                // closing the roots and returning ToString on them.
                //
                rootKey.Close();

                string registryData = rootKey.ToString();

                if (rgmKeys != null) {
                    retVal = new string[2];
                    retVal[0] = registryData;

                    StringBuilder builder = new StringBuilder();
                    foreach(object key in rgmKeys) {
                        builder.Append(string.Format(CultureInfo.InvariantCulture, "{0}={1}\r\n", key, rgmHash[key]));
                    }
                    retVal[1] = builder.ToString();
                }
                else {
                    retVal = new string[] {registryData};
                }

                return retVal;
            }
        }

        /// <devdoc>
        ///     Key object that is used to produce .REG file data.
        /// </devdoc>
        private sealed class RgsFileKey : RegistrationAttribute.Key {

            private string name;
            private string keyValue = null;
            private string beginRoot;
            private string endRoot;
            private ArrayList children = new ArrayList();
            private Hashtable nameChildren = new Hashtable();
            private ArrayList values = new ArrayList();

            internal RgsFileKey() {
                this.name = "HKLM";
            }

            private RgsFileKey(string name) {
                this.name = string.Format(CultureInfo.InvariantCulture, "'{0}'", name);
            }

            private RgsFileKey(string root, RgsFileHive hive) {
                hive.CreateSubstitutionString("[REGROOT]", root, true);
                beginRoot = hive.CreateSubstitutionString("REGROOTBEGIN", "*[REGROOT]", false);
                endRoot = hive.CreateSubstitutionString("REGROOTEND", "[REGROOT]*", false);
            }

            public override void Close() {
            }

            public RegistrationAttribute.Key CreateRegRootKey(string root, RgsFileHive hive) {
                RgsFileKey key = new RgsFileKey(root, hive);
                children.Add(key);
                return key;
            }

            public override RegistrationAttribute.Key CreateSubkey(string name) {

                // Parse subkeys
                //
                string[] subnames = name.Split(new char[] {'\\'});

                RgsFileKey returnSubKey = null;

                foreach(string subname in subnames) {
                    if (returnSubKey == null) {
                        returnSubKey = (RgsFileKey)nameChildren[subname];
                        if (returnSubKey == null) {
                            returnSubKey = new RgsFileKey(subname);
                            children.Add(returnSubKey);
                            nameChildren[subname] = returnSubKey;
                        }
                    }
                    else {
                        returnSubKey = (RgsFileKey)returnSubKey.CreateSubkey(subname);
                    }
                }

                return returnSubKey;
            }

            private string FormatValue(object value) {
                // Only support string and dword values
                if (value.GetType().IsPrimitive) {
                    return string.Format(CultureInfo.InvariantCulture, "d '{0}'", value);
                }
                else {
                    return string.Format(CultureInfo.InvariantCulture, "s '{0}'", value);
                }
            }

            public override void SetValue(string valueName, object value) {

                if (value == null) {
                    throw new ArgumentNullException("value");
                }

                if (valueName == null || valueName.Length == 0) {
                    keyValue = FormatValue(value);
                }
                else {
                    values.Add(string.Format(CultureInfo.InvariantCulture, "val '{0}' = {1}", valueName, FormatValue(value)));
                }
            }

            public override string ToString() {
                StringBuilder builder = new StringBuilder();
                ToString(builder, string.Empty);
                return builder.ToString();
            }

            private void ToString(StringBuilder builder, string margin) {

                string CRLF = "\r\n";

                builder.Append(margin);

                if (name != null) {
                    string keyLine = name;
                    if (keyValue != null) {
                        keyLine = string.Format(CultureInfo.InvariantCulture, "{0} = {1}", name, keyValue);
                    }

                    // The key name and opening brace
                    builder.Append(keyLine);
                    builder.Append(CRLF);
                    builder.Append(margin);
                    builder.Append("{");
                }
                else {
                    Debug.Assert(beginRoot != null, "Either name or root must be non-null");
                    builder.Append(beginRoot);
                }

                builder.Append(CRLF);

                // our own values
                string newMargin = margin + "    ";
                foreach(string value in values) {
                    builder.Append(newMargin);
                    builder.Append(value);
                    builder.Append(CRLF);
                }

                // Our children
                foreach(RgsFileKey child in children) {
                    child.ToString(builder, newMargin);
                }

                // And the closing brace / end root
                builder.Append(margin);

                if (name != null) {
                    builder.Append("}");
                }
                else {
                    Debug.Assert(endRoot != null, "Either name or root must be non-null");
                    builder.Append(endRoot);
                }

                builder.Append(CRLF);
            }
        }

        /// <devdoc>
        ///     Hive object that is used to produce .VRG file data.
        /// </devdoc>
        private sealed class VrgFileHive : RegFileHive {

            public VrgFileHive(string regRoot) : base(regRoot) {
            }

            protected override void AddHeader(StringBuilder b) {
                b.Append("VSREG7\r\n\r\n");
            }

            public override string GetComponentPath(Type componentType) {
                return string.Format(CultureInfo.InvariantCulture, "[{0}]", RegPkg.GetTokenValue(componentType, "$ComponentPath"));
            }

            public override string GetCodeBase(Type componentType) {
                return "MSI-based CodeBase not yet implemented";
            }

            public override string GetInprocServerPath(Type componentType) {
                return string.Format(CultureInfo.InvariantCulture, "[{0}]mscoree.dll", RegPkg.GetTokenValue(componentType, "SystemFolder"));
            }
        }
    }
}

