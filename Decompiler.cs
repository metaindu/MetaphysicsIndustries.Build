
/*****************************************************************************
 *                                                                           *
 *  Decompiler.cs                                                            *
 *  10 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  This class decompiles an array of IlStatements into higher-level         *
 *    Statement objects                                                      *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using System.Text;
using MetaphysicsIndustries.Collections;

namespace MetaphysicsIndustries.Build
{
    public class Decompiler
    {
        public delegate void DecompileDebugCallback(IlStatement[] statements, Set<IlStatement> nodesOfIntereset, Set<Set<IlStatement>> bags, Dictionary<IlStatement, Set<IlStatement>> bagFromIlStatement);

        public Statement[] Decompile(IlStatement[] ilStatements, DecompileDebugCallback callback)
        {
            Set<IlStatement> nodesOfInterest = new Set<IlStatement>();

            foreach (IlStatement il in ilStatements)
            {
                if (il is BranchIlStatement)
                {
                    nodesOfInterest.Add(il);
                    nodesOfInterest.Add((il as BranchIlStatement).Target);
                }
            }

            Set<Set<IlStatement>> bags = new Set<Set<IlStatement>>();
            Set<IlStatement> currentBag = new Set<IlStatement>();

            foreach (IlStatement il in ilStatements)
            {
                if (nodesOfInterest.Contains(il))
                {
                    bags.Add(new Set<IlStatement>(il));

                    if (currentBag.Count > 0)
                    {
                        bags.Add(currentBag);
                        currentBag = new Set<IlStatement>();
                    }
                }
                else
                {
                    currentBag.Add(il);
                }
            }

            if (currentBag.Count > 0)
            {
                bags.Add(currentBag);
            }

            Dictionary<IlStatement, Set<IlStatement>> bagFromStatement = new Dictionary<IlStatement, Set<IlStatement>>();

            foreach (Set<IlStatement> bag in bags)
            {
                foreach (IlStatement il in bag)
                {
                    bagFromStatement[il] = bag;
                }
            }

            callback(ilStatements, nodesOfInterest, bags, bagFromStatement);

            //identify cycles --> loops
            //identify branching patterns --> if/else
            //start converting bags into Statements

            throw new NotImplementedException();
        }
    }
}
