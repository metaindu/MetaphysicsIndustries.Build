
/*****************************************************************************
 *                                                                           *
 *  IStatementContainer.cs                                                   *
 *  11 April 2007                                                            *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  Converted from C++ to C# on 4 August 2007                                *
 *                                                                           *
 *  An interface for classes that hold a list of statements, primarily       *
 *    Method and StatementList.                                              *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;

namespace MetaphysicsIndustries.Build
{
	public interface IStatementContainer //: IStatementContainerBase
	{
        IStatementContainerStatementOrderedChildrenCollection Statements
        {
            get;
        }
	}
}
