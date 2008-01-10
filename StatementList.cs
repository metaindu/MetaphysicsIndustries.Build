
/*****************************************************************************
 *                                                                           *
 *  StatementList.cs                                                         *
 *  11 April 2007                                                            *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  Converted from C++ to C# on 4 August 2007                                *
 *                                                                           *
 *  A list of statements.                                                    *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;
using MetaphysicsIndustries.Serialization;

namespace MetaphysicsIndustries.Build
{
	public class StatementList : Statement, IStatementContainer
	{
		public StatementList()
		{
			_statements = new IStatementContainerStatementOrderedChildrenCollection(this);
		}

        public StatementList(IEnumerable<Statement> initialContents)
            : this()
        {
            if (initialContents != null)
            {
                _statements.AddRange(initialContents);
            }
        }

        public StatementList(params Statement[] initialContents)
            : this()
        {
            if (initialContents != null)
            {
                _statements.AddRange(initialContents);
            }
        }

		public override void Dispose()
		{
			_statements.Clear();
			_statements.Dispose();
			_statements = null;
		}

        public override ProjectElement Clone()
        {
            StatementList dest = (StatementList)base.Clone();

            CloneStatementList(dest, this);

            return dest;
        }
        protected static void CloneStatementList(StatementList dest, StatementList source)
        {
            foreach (Statement statement in source.Statements)
            {
                dest.Statements.Add((Statement)statement.Clone());
            }
        }

		public virtual IStatementContainerStatementOrderedChildrenCollection Statements
		{
			get
			{
				return _statements;
			}
		}

		protected override void InternalDeserialize(DeserializationContext des)
		{
            StringEnumerator lines = des.GetLines();

            int i;
            int j;

            Statements.Clear();

            j = int.Parse(lines.GetNext());
            for (i = 0; i < j; i++)
            {
                Statements.Add((Statement)des.GetObjectFromId(int.Parse(lines.GetNext())));
            }
		}

        protected override void InternalSerialize(SerializationContext ser)
		{
            ser.WriteLine(Statements.Count);
            foreach (Statement st in Statements)
            {
                ser.WriteLineId(st);
            }
		}

		private  IStatementContainerStatementOrderedChildrenCollection _statements;
	}
}
