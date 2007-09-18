
/*****************************************************************************
 *                                                                           *
 *  Deserializer.cs                                                          *
 *  24 March 2007                                                            *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  Converted from C++ to C# on 4 August 2007                                *
 *                                                                           *
 *  A class that coordinates the deserialization of a project's elements     *
 *    from the project file.                                                 *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;
using System.IO;

namespace MetaphysicsIndustries.Build
{
	public class Deserializer
	{
		public Deserializer(Stream stream)
		{
            LinkedList<string> contents;

            contents = GetContents(stream);

            ProcessContents(contents);
		}

		public Deserializer(TextReader reader)
		{
            LinkedList<string> contents;

            contents = GetContents(reader);

            ProcessContents(contents);
        }

		public Deserializer(string filename)
		{
            LinkedList<string> contents;

            contents = GetContents(filename);

            ProcessContents(contents);
        }

        private static LinkedList<string> GetContents(string filename)
        {
            LinkedList<string> contents = null;

            using (FileStream stream = new FileStream(filename, FileMode.Open, FileAccess.Read))
            {
                contents = GetContents(stream);
            }

            return contents;
        }

        private static LinkedList<string> GetContents(Stream stream)
        {
            LinkedList<string> contents = null;

            using (StreamReader reader = new StreamReader(stream))
            {
                contents = GetContents(reader);
            }

            return contents;
        }

        private static LinkedList<string> GetContents(TextReader reader)
        {
            LinkedList<string> contents = new LinkedList<string>();
            string line;

            line = reader.ReadLine();
            while (line != null)
            {
                contents.AddLast(Serializer.UnMakeHex(line));
                line = reader.ReadLine();
            }

            return contents;
        }

        private void ProcessContents(LinkedList<string> lines)
        {
            string line;

            StringEnumerator enu = new StringEnumerator(lines.GetEnumerator());

            List<LinkedList<string>> tempLineSets = new List<LinkedList<string>>();
            List<System.Type> tempTypes = new List<System.Type>();

            int i;
            int count;

            if (lines.Count > 0)
            {
                count = int.Parse(enu.GetNext());
            }
            else
            {
                count = 0;
            }

            int[] counts = new int[count];
            for (i = 0; i < count; i++)
            {
                System.Type type;

                line = enu.GetNext();
                type = Serializer.ParseTypeName(line);
                if (!typeof(ISerializable).IsAssignableFrom(type))
                {
                    throw new InvalidOperationException(
                        "The type of object #" + i.ToString() + ", \"" + line +
                        "\", does not implement the MetaphysicsIndustries.Build.ISerializable interface");
                }
                tempTypes.Add(type);

                int len;
                if (!int.TryParse(enu.GetNext(), out len))
                {
                    throw new InvalidOperationException("The number of lines of text for object #" + i.ToString() + " is not correctly formatted");
                }
                counts[i] = len;
            }
            for (i = 0; i < count; i++)
            {
                int j;
                string[] r = new string[counts[i]];
                for (j = 0; j < counts[i]; j++)
                {
                    r[j] = enu.GetNext();
                }
                tempLineSets.Add(new LinkedList<string>(Array.AsReadOnly(r)));
            }

            _lineSets = tempLineSets;
            _types = tempTypes;
        }

		public virtual ISerializable Deserialize()
		{
			DeserializationManager	manager;
			int						i;
			manager = new DeserializationManager(_types.Count);
			for (i = 0; i < _types.Count; i++)
			{
				manager.AddObject(_types[i], _lineSets[i]);
			}
			return manager.Deserialize();
		}

		protected  List<System.Type>        _types;
		protected  List<LinkedList<string>> _lineSets;
	}
}
