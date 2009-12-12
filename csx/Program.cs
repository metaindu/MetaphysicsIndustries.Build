using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.CSharp;
using System.CodeDom.Compiler;
using System.Reflection;

namespace csx
{
    public class Test
    {
        public static void Main()
        {
            Console.WriteLine("Test is successful");
        }
    }
    public class Program
    {
        static void Main(string[] args)
        {
            try
            {


                //args = new string[]{
                //    "/rSystem.dll",
                //    "/rSystem.Data.dll",
                //    "/rSystem.Design.dll",
                //    "/rSystem.Drawing.dll",
                //    "/rSystem.Windows.Forms.dll",
                //    "/rSystem.Xml.dll",
                //    "/rMetaphysicsIndustries.Build.dll",
                //    "/rMetaphysicsIndustries.Collections.dll",
                //    "/rMetaphysicsIndustries.Serialization.dll",
                //    "/rCrystalline.dll",
                //    "/mcsx.GenerateValueManagers",
                //    "../../Csx Files/GenerateValueManagers.cs",
                //};



                Console.WriteLine(DateTime.Now);
                Console.WriteLine(DateTime.Now.Ticks);
                Console.WriteLine("Beginning csx with options: ");
                foreach (string s in args)
                {
                    Console.WriteLine(s);
                }
                Console.WriteLine();




                string mainClass = "csx.Program";
                List<string> sources = new List<string>();
                List<string> references = new List<string>();
                string output = "output.dll";

                foreach (string s in args)
                {
                    if (s[0] == '/')
                    {
                        if (s[1] == 'm')
                        {
                            mainClass = s.Substring(2);
                        }
                        else if (s[1] == 'r')
                        {
                            references.Add(s.Substring(2));
                        }
                    }
                    else
                    {
                        sources.Add(s);
                    }
                }

                CSharpCodeProvider cscp = new CSharpCodeProvider();
                CompilerParameters options = new CompilerParameters(references.ToArray(), output, true);
                options.MainClass = mainClass;
                options.GenerateExecutable = false;
                options.GenerateInMemory = true;
                CompilerResults results = cscp.CompileAssemblyFromFile(options, sources.ToArray());

                if (results.Errors.Count > 0)
                {
                    foreach (CompilerError err in results.Errors)
                    {
                        Console.WriteLine(err);
                    }
                }
                else
                {
                    Assembly a = results.CompiledAssembly;
                    MethodInfo entry = a.EntryPoint;
                    if (entry == null)
                    {
                        Type t = a.GetType(mainClass);
                        entry = t.GetMethod("Main", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
                    }

                    if (entry == null)
                    {
                        Console.WriteLine("Could not find an entry point in the compiled assembly. Use the /m option to specify an entry point.");
                    }
                    else
                    {
                        entry.Invoke(null, null);
                    }
                }

                //Console.ReadKey();
            }
            catch (Exception e)
            {
                Console.WriteLine("Caught an exception: " + e.ToString());
            }

            Console.WriteLine();
            Console.WriteLine();
        }
    }
}
