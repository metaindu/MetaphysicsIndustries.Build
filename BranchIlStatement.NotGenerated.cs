
/*****************************************************************************
 *                                                                           *
 *  BranchIlStatement.NotGenerated.cs                                        *
 *  18 September 2007                                                        *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *****************************************************************************/



using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Serialization;



namespace MetaphysicsIndustries.Build
{
    public partial class BranchIlStatement : IlStatement
    {
        public virtual bool GetIsShort(CilRenderingManager man)
        {
            if (Target == null)
            {
                return false;
            }
            
            int dist;
            dist = man.GetStatementLocation(Target) - man.GetStatementLocation(this);
            return (dist <= 127 && dist >= -128);
        }

        public override byte[] GetExtraBytes(CilRenderingManager man)
        {
            int dist;
            dist = man.GetStatementLocation(Target) - man.GetStatementLocation(this);
            if (GetIsShort(man))
            {
                return man.RenderInt8(dist);
            }
            else
            {
                return man.RenderInt32(dist);
            }
        }
    }
}
