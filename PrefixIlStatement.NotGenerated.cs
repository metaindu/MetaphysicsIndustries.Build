
/*****************************************************************************
 *                                                                           *
 *  PrefixIlStatement.NotGenerated.cs                                        *
 *  10 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  Abstract base class for prefixes to IlStatements.                        *
 *                                                                           *
 *****************************************************************************/



using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;



namespace MetaphysicsIndustries.Build
{
    public abstract class PrefixIlStatement : IlStatement
    {
        protected PrefixIlStatement()
        {
        }

        //public override bool IsExtended
        //{
        //    get { return true; }
        //}

        private IlStatement _ilStatement;
        public IlStatement IlStatement
        {
            get { return _ilStatement; }
            set { _ilStatement = value; }
        }
    }
}


