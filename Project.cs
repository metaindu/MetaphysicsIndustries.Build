
/*****************************************************************************
 *                                                                           *
 *  Project.cs                                                               *
 *  23 October 2006                                                          *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2006 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  Converted from C++ to C# on 4 August 2007                                *
 *                                                                           *
 *  A class that contains all the information about a group of               *
 *    automatically-created types and interconnections.                      *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;
using System.Text;
using MetaphysicsIndustries.Serialization;

namespace MetaphysicsIndustries.Build
{
    public class Project : Namespace//ProjectElement//, ISerializable
    {
        public Project()
        {
            //_name = "Unnamed Project";
            //_author = "Richard Sartor";
            //_company = "Metaphysics Industries, Inc.";
            //_description = "Unnamed Project";

            _interlinkings = new ProjectInterlinkingParentChildrenCollection(this);
        }

        public override void Dispose()
        {
            //_globalNamespace.Dispose();
            _interlinkings.Dispose();

            base.Dispose();
        }

        //public virtual void Serialize(SerializationContext tw)
        //{
        //    tw.WriteLine(Name);
        //    tw.WriteLine(Author);
        //    tw.WriteLine(Company);
        //    tw.WriteLineId(GlobalNamespace);
        //}

        public string[] GenerateHeader(string filename, string description)
        {
            return Project.GenerateHeader(filename, Name, Author, Company, description);
        }

        public static string[] GenerateHeader(string filename, string project, string author, string company, string description)
        {
            return GenerateHeader(filename, project, author, company, description, DateTime.Now);
        }

        public static string[] GenerateHeader(string filename, string project, string author, string company, string description, DateTime date, params string[] additionalItems)
        {

            List<string> ret = new List<string>();
            StringBuilder sb;

            string[] w;
            string s;

            string prefix = " *  ";
            string suffix = "*";
            sb = new StringBuilder();
            ret.Add(string.Empty);

            sb.Append("/");
            sb.Append('*', 76);
            sb.Append(suffix);
            ret.Add(sb.ToString());
            sb.Length = 0;

            sb.Append(prefix);
            sb.Append(' ', 73);
            sb.Append(suffix);
            ret.Add(sb.ToString());
            sb.Length = 0;

            sb.Append(prefix);
            sb.Append(filename);
            sb.Append(' ', 73 - filename.Length);
            sb.Append(suffix);
            ret.Add(sb.ToString());
            sb.Length = 0;

            sb.Append(prefix);
            s = GenerateDate(date);
            sb.Append(s);
            sb.Append(' ', 73 - s.Length);
            sb.Append(suffix);
            ret.Add(sb.ToString());
            sb.Length = 0;

            sb.Append(prefix);
            sb.Append("Project: ");
            sb.Append(project);
            sb.Append(' ', 64 - project.Length);
            sb.Append(suffix);
            ret.Add(sb.ToString());
            sb.Length = 0;

            sb.Append(prefix);
            sb.Append("Written by: ");
            sb.Append(author);
            sb.Append(' ', 61 - author.Length);
            sb.Append(suffix);
            ret.Add(sb.ToString());
            sb.Length = 0;

            sb.Append(prefix);
            s = "Copyright © " + date.Year.ToString() + " " + company;
            sb.Append(s);
            sb.Append(' ', 73 - s.Length);
            sb.Append(suffix);
            ret.Add(sb.ToString());
            sb.Length = 0;

            if (additionalItems != null)
            {
                foreach (string item in additionalItems)
                {
                    sb.Append(prefix);
                    sb.Append(item);
                    sb.Append(' ', 73 - item.Length);
                    sb.Append(suffix);
                    ret.Add(sb.ToString());
                    sb.Length = 0;
                }
            }

            if (!string.IsNullOrEmpty(description))
            {
                Char[] chars = { ' ', '\t', '\n', '\r' };
                Queue<string> words;
                sb.Append(prefix);
                sb.Append(' ', 73);
                sb.Append(suffix);
                ret.Add(sb.ToString());
                sb.Length = 0;

                w = description.Split(chars, StringSplitOptions.RemoveEmptyEntries);
                words = new Queue<string>(w.Length);
                foreach (string ss in w)
                {
                    words.Enqueue(ss);
                }
                s = prefix;
                while (words.Count > 0)
                {
                    if (s.Length + words.Peek().Length + 1 < 76)
                    {
                        s += " " + words.Dequeue();
                    }
                    else
                    {
                        break;
                    }
                }
                if (words.Count > 0 && s == prefix && (s.Length + words.Peek().Length + 1) >= 76)
                {
                    s += " " + words.Dequeue();
                }
                sb.Append(s);
                sb.Append(' ', 77 - s.Length);
                sb.Append(suffix);
                ret.Add(sb.ToString());
                sb.Length = 0;


                while (words.Count > 0)
                {
                    s = prefix;

                    while (words.Count > 0)
                    {
                        if (s.Length + words.Peek().Length + 1 < 74)
                        {
                            s += " " + words.Dequeue();
                        }
                        else
                        {
                            break;
                        }
                    }

                    if (words.Count > 0 && s == prefix && s.Length + words.Peek().Length + 1 >= 74)
                    {
                        s += " " + words.Dequeue();
                    }

                    sb.Append(s);
                    sb.Append(' ', 77 - s.Length);
                    sb.Append(suffix);
                    ret.Add(sb.ToString());
                    sb.Length = 0;

                }
            }

            sb.Append(prefix);
            sb.Append(' ', 73);
            sb.Append(suffix);
            ret.Add(sb.ToString());
            sb.Length = 0;

            sb.Append(" ");
            sb.Append('*', 77);
            sb.Append("/");
            ret.Add(sb.ToString());
            sb.Length = 0;

            return ret.ToArray();
        }

        public static string GenerateDate(DateTime date)
        {
            string[] months = {	"January", "February", "March", "April",
                                "May", "June", "July", "August",
                                "September", "October", "November", "December" };
            return date.Day.ToString() + " " + months[date.Month - 1] + " " + date.Year.ToString();
        }

        //public virtual void Deserialize(DeserializationContext des)
        //{
        //    StringEnumerator	lines = des.GetLines();
        //    Name = lines.GetNext();
        //    Author = lines.GetNext();
        //    Company = lines.GetNext();
        //    if (GlobalNamespace != null)
        //    {
        //        Namespace	n;
        //        n = GlobalNamespace;
        //        GlobalNamespace = null;
        //        n.Dispose();
        //    }
        //    GlobalNamespace = (Namespace)des.GetObjectFromId(int.Parse(lines.GetNext()));
        //    GlobalNamespace.SetParentProject(this);
        //}

        //public virtual Namespace GlobalNamespace
        //{
        //    get
        //    {
        //        return _globalNamespace;
        //    }
        //    protected set
        //    {
        //        if (GlobalNamespace != value)
        //        {
        //            _globalNamespace = value;
        //        }
        //    }
        //}

        //public virtual string Name
        //{
        //    get
        //    {
        //        return _name;
        //    }
        //    set
        //    {
        //        if (_name != value)
        //        {
        //            _name = value;
        //        }
        //    }
        //}

        public virtual string Company
        {
            get
            {
                return _company;
            }
            set
            {
                if (_company != value)
                {
                    _company = value;
                }
            }
        }

        public virtual string Author
        {
            get
            {
                return _author;
            }
            set
            {
                if (_author != value)
                {
                    _author = value;
                }
            }
        }

        private string _description;
        public virtual string Description
        {
            get { return _description; }
            set { _description = value; }
        }


        private ProjectInterlinkingParentChildrenCollection _interlinkings;
        public virtual ProjectInterlinkingParentChildrenCollection Interlinkings
        {
            get
            {
                return _interlinkings;
            }
        }

        //public void GatherTypes(ICollection<Type> types)
        //{
        //    if (types == null) { throw new ArgumentNullException("types"); }

        //    GlobalNamespace.GatherTypes(types);
        //}

        private string _name = string.Empty;
        private string _author = string.Empty;
        //private Namespace _globalNamespace;
        private string _company = string.Empty;

        public override Project ParentProject
        {
            get { return this; }
        }
    }
}
