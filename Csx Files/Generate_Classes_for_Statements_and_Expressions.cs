using System;
using System.Collections.Generic;
using System.Text;
using System.IO;

namespace csx
{
    class GenerateClassesforStatementsandExpressions
    {
        public static void Main()
        {
            Console.WriteLine("Beginning csx.GenerateClassesforStatementsandExpressions.Main()");

            Environment.CurrentDirectory = "C:\\Metaphysics Industries\\Projects\\MetaphysicsIndustries.Build\\";

            string inputfile = "Csx Files\\Statements_and_Expressions.txt";
            string scriptfile = "Csx Files\\Generate_Classes_for_Statements_and_Expressions.cs";
            string lastgen = "Csx Files\\lastgen.txt";

            Console.WriteLine("    Current directory is {0}", Environment.CurrentDirectory);
            Console.WriteLine("    Input file is {0}", inputfile);
            Console.WriteLine("    Script file is {0}", scriptfile);

            bool go = true;

            if (File.Exists(lastgen))
            {
                DateTime inputtime = File.GetLastWriteTime(inputfile);
                DateTime scripttime = File.GetLastWriteTime(scriptfile);
                DateTime lastgentime = File.GetLastWriteTime(lastgen);

                Console.WriteLine("    Input time is {0}", inputtime);
                Console.WriteLine("    Script time is {0}", scripttime);
                Console.WriteLine("    Lastgen time is {0}", lastgentime);

                if (inputtime < lastgentime && scripttime < lastgentime)
                {
                    go = false;
                }
            }

            if (go)
            {
                Go(inputfile);
            }
            else
            {
                Console.WriteLine("    No changes since last build; skipping execution");
            }

            Console.WriteLine("Ending csx.GenerateClassesforStatementsandExpressions.Main()");

        }

        private static void Go(string inputfile)
        {
            string[] lines = GetInput(inputfile);

            foreach (string line in lines)
            {
                ProcessLine(line);
            }
        }

        private static string[] GetInput(string inputfile)
        {
            List<string> lines = new List<string>(File.ReadAllLines(inputfile));
            int i;
            for (i = 0; i < lines.Count; i++)
            {
                string line = lines[i].Trim();
                if (line.Length<1||line.StartsWith("#"))
                {
                    lines.RemoveAt(i);
                    i--;
                    continue;
                }
                lines[i] = line;
            }

            return lines.ToArray();
        }

        private static void ProcessLine(string line)
        {
            string[] parts = line.Split('`');

            string ns = string.Empty;
            string classinfo = string.Empty;
            string methods = string.Empty;
            string properties = string.Empty;
            string events = string.Empty;
            string fields = string.Empty;

            int i;
            for (i = 0; i < parts.Length; i++)
            {
                string part = parts[i].Trim();
                switch (i)
                {
                    case 0: ns = part; break;
                    case 1: classinfo = part; break;
                    case 2: methods = part; break;
                    case 3: properties = part; break;
                    case 4: events = part; break;
                    case 5: fields = part; break;
                }
            }


        }
    }
}


//
// Namespace(s)`
//  [flags?]class name[:base class|interface|interface|...]`
//  [flags?]method type:method name([?flags]param type:param name![flags?]param type:param name!...){ statements? }|[flags?]method type...`
//  [flags?]property type:property name[{[get{ statements? }][!][set{ statements? }]}]|[flags?]property type:property name...`
//  [flags?]event type:event name|[flags?]event type:event name|...`
//  [flags?]field type:field name|[flags?]field type:field name|...`
//
//flags:
// v - virtual
// s - static
// a - abstract
// o - override
// n - new
// G - get
// S - set
// p - protected
// r - private
// Q - populate property
// C - property has 'Changing' event
// D - property has 'Changed' event
// h - hidden
// i - initialize in constructor
// l - delete in destructor
// L - is a collection (Clear() in the destructor)
// u - #include type's header
// z - suppress default constructor
// x - suppress default destructor
// P - partial class
// t - initialize in constructor with "this" as argument
//
//proposed new flags:
//
// g(ABC...) - generic
//
