

/*****************************************************************************
 *                                                                           *
 *  ParameterInfoManager.ValueManagers.Generated.cs                          *
 *  16 February 2008                                                         *
 *  Project: MetaphysicsIndustries.Build.Zirconia                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *  Date Generated: 25 February 2008                                         *
 *                                                                           *
 *   Sections, SubElements, and ValueManagers for ParameterInfoManager.      *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class ParameterInfoManager : VariableInfoManager<Parameter>
    {
        public override string ElementName
        {
            get { return "Parameter"; }
        }
        public override void InitSections(ZirconiaElement<Parameter> elem)
        {
            base.InitSections(elem);

        }

        public override void InitSubElements(ZirconiaElement<Parameter> elem)
        {
            base.InitSubElements(elem);

        }


    }
}


