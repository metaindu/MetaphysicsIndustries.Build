using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build
{
    public class HeaderServices
    {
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


    }
}
