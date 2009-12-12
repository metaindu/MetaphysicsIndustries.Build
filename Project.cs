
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
            string dateString = GenerateDate(date);
            return GenerateHeader(filename, project, author, company, description, dateString, date.Year.ToString(), additionalItems);
        }

        public static string[] GenerateHeader(string filename, string project, string author, string company, string description, string dateString, string dateYear, string[] additionalItems)
        {

            List<string> items = new List<string>();

            items.Add(string.Empty);
            items.Add(filename);
            items.Add(dateString);
            items.Add(string.Format("Project: {0}", project));
            items.Add(string.Format("Written by: {0}", author));
            items.Add(string.Format("Copyright © {0} {1}", dateYear, company));

            if (additionalItems != null)
            {
                items.AddRange(additionalItems);
            }

            return GenerateHeader(description, items);
        }

        private static string[] GenerateHeader(string description, List<string> items)
        {
            string prefix = " *  ";
            string suffix = "*";


            string[] w;
            string s;
            string pad = new string(' ', 73);
            List<string> ret = new List<string>();


            ret.Add(string.Format("/{0}{1}", new string('*', 76), suffix));

            foreach (string item in items)
            {

                ret.Add(string.Format("{0}{1}{2}{3}", prefix, item, pad.Substring(item.Length), suffix));
            }

            if (!string.IsNullOrEmpty(description))
            {
                Char[] chars = { ' ', '\t', '\n', '\r' };
                Queue<string> words;
                ret.Add(string.Format("{0}{1}{2}", prefix, pad, suffix));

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
                //sb.Append(' ', 77 - s.Length);
                string pad2 = new string(' ', 77);
                ret.Add(string.Format("{0}{1}{2}", s, pad2.Substring(s.Length), suffix));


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

                    //sb.Append(' ', 77 - s.Length);
                    ret.Add(string.Format("{0}{1}{2}", s, pad2.Substring(s.Length), suffix));

                }
            }

            ret.Add(string.Format("{0}{1}{2}", prefix, pad, suffix));
            ret.Add(string.Format(" {0}/", new string('*', 77)));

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
