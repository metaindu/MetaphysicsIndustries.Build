
/*****************************************************************************
 *                                                                           *
 *  IfStatement.NotGenerated.cs                                              *
 *  14 January 2008                                                          *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *   A class that represents an "if".                                        *
 *                                                                           *
 *   This file is not auto-generated.                                        *
 *                                                                           *
 *****************************************************************************/



using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;
using MetaphysicsIndustries.Serialization;



namespace MetaphysicsIndustries.Build
{
    public partial class IfStatement : StatementContainerStatement, IExpressionContainer
    {
        public IfStatement(Expression condition, params Statement[] statements)
            : this(condition)
        {
            Statements.AddRange(statements);
        }

        public class ElseBlock : ProjectElement, IStatementContainer
        {
            public ElseBlock(IfStatement parent)
            {
                _parent = parent;
                _statements = new IStatementContainerStatementOrderedChildrenCollection(this);
                Controller = parent;
            }

            private IStatementContainerStatementOrderedChildrenCollection _statements;
            public IStatementContainerStatementOrderedChildrenCollection Statements
            {
                get { return _statements; }
            }

            private IfStatement _parent;
            public IfStatement Parent
            {
                get { return _parent; }
            }

            public override Project ParentProject
            {
                get { return Parent.ParentProject; }
            }
        }
    }
}


