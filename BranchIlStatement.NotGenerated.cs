
/*****************************************************************************
 *                                                                           *
 *  BranchIlStatement.NotGenerated.cs                                        *
 *  8 December 2009                                                          *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  The abstract base class for all branch instructions. Provides the Target *
 *    property. This class is further divided into the 32-bit and 8-bit      *
 *    variations, which each process the extra bytes in the correct way.     *
 *                                                                           *
 *****************************************************************************/



using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Serialization;



namespace MetaphysicsIndustries.Build
{
    public abstract partial class BranchIlStatement : IlStatement
    {
        private IlStatement _target;
        public IlStatement Target
        {
            get { return _target; }
            set { _target = value; }
        }
    }
}
