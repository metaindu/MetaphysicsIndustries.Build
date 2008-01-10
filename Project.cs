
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
	public class Project : ISerializable
	{
		public Project()
		{
			_name = "Unnamed Project";
			_author = "Richard Sartor";
			_company = "Metaphysics Industries, Inc.";
			_globalNamespace = new Namespace();
			_globalNamespace.SetParentProject(this);

            _interlinkings = new ProjectInterlinkingParentChildrenCollection(this);
		}

		public virtual void Dispose()
		{
			_globalNamespace.Dispose();
			_globalNamespace = null;

            _interlinkings.Dispose();
            _interlinkings = null;
		}

		public virtual void Serialize(SerializationContext tw)
		{
			tw.WriteLine(Name);
			tw.WriteLine(Author);
			tw.WriteLine(Company);
			tw.WriteLineId(GlobalNamespace);
		}

		public  string[] GenerateHeader(string filename, string description)
		{
         	return Project.GenerateHeader(filename, Name, Author, Company, description);
		}

		public static string[] GenerateHeader(string filename, string project, string author, string company, string description)
		{

            List<string> ret = new List<string>();
			StringBuilder	sb;
			string[]			months = {	"January", "February", "March", "April",
												"May", "June", "July", "August",
												"September", "October", "November", "December" };
			
			string[]			w;
			string					s;
			DateTime				d = DateTime.Now;
			string					prefix = " *  ";
			string					suffix = "*";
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
			s = d.Day.ToString() + " " + months[d.Month - 1] + " " + d.Year.ToString();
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
			s = "Copyright © " + d.Year.ToString() + " " + company;
			sb.Append(s);
			sb.Append(' ', 73 - s.Length);
			sb.Append(suffix);
            ret.Add(sb.ToString());
            sb.Length = 0;

            if (!string.IsNullOrEmpty(description))
			{
				Char[]	chars = { ' ', '\t', '\n', '\r' };
				Queue<string>	words;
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

		public virtual void Deserialize(DeserializationContext des)
		{
			StringEnumerator	lines = des.GetLines();
			Name = lines.GetNext();
			Author = lines.GetNext();
			Company = lines.GetNext();
			if (GlobalNamespace != null)
			{
				Namespace	n;
				n = GlobalNamespace;
				GlobalNamespace = null;
				n.Dispose();
			}
			GlobalNamespace = (Namespace)des.GetObjectFromId(int.Parse(lines.GetNext()));
            GlobalNamespace.SetParentProject(this);
		}

		public virtual Namespace GlobalNamespace
		{
			get
			{
				return _globalNamespace;
			}
			set
			{
				if (GlobalNamespace != value)
				{
					_globalNamespace = value;
				}
			}
		}

		public virtual string Name
		{
			get
			{
				return _name;
			}
			set
			{
                if (_name != value)
				{
                    _name = value;
				}
			}
		}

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

        private ProjectInterlinkingParentChildrenCollection _interlinkings;
        public virtual ProjectInterlinkingParentChildrenCollection Interlinkings
        {
            get
            {
                return _interlinkings;
            }
        }

        public void GatherTypes(ICollection<Type> types)
        {
            if (types == null) { throw new ArgumentNullException("types"); }

            GlobalNamespace.GatherTypes(types);
        }

        private string _name;
        private string _author;
        private Namespace _globalNamespace;
        private string _company;
	}
}
