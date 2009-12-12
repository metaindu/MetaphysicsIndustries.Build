
/*****************************************************************************
 *                                                                           *
 *  LoadLocalVarAddressSIlStatement.NotGenerated.cs                          *
 *  8 December 2009                                                          *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *   A class that represents a "load local var address s".                   *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class LoadLocalVarAddressSIlStatement : IlStatement, ILocalVarContainerIlStatement
    {
        private byte _localVarNumber;
        public byte LocalVarNumber
        {
            get { return _localVarNumber; }
            set { _localVarNumber = value; }
        }

        public override void ProcessExtraBytes(byte[] extraBytes, DisassemblyManager disassemblyManager)
        {
            LocalVarNumber = extraBytes[0];
        }



        #region ILocalVarContainerIlStatement Members

        ushort ILocalVarContainerIlStatement.LocalVarNumber
        {
            get { return LocalVarNumber; }
        }

        #endregion

    }
}

