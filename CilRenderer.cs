
/*****************************************************************************
 *                                                                           *
 *  CilRenderer.cs                                                           *
 *  24 August 2007                                                           *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A class that converts the project tree into compiled assemblies.         *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using System.Text;
using MetaphysicsIndustries.Collections;

namespace MetaphysicsIndustries.Build
{
    public class CilRenderer : IRenderer
    {
        public object RenderProject(Project project)
        {
            CilRenderingManager man = new CilRenderingManager(project);

            Set<Type> types = GatherTypes(project.GlobalNamespace);
            Set<String> strings = GatherStrings(project);

            ConstructTokens(types, strings, man);

            foreach (Type type in types)
            {

            }

            return null;
        }

        private Set<string> GatherStrings(Project project)
        {
            throw new Exception("The method or operation is not implemented.");
        }

        private void ConstructTokens(Set<Type> types, Set<string> strings, CilRenderingManager man)
        {
            throw new Exception("The method or operation is not implemented.");
        }

        private static Set<Type> GatherTypes(Namespace n)
        {
            Set<Type> types = new Set<Type>();
            GatherTypes(n, types);
            return types;
        }

        private static void GatherTypes(Namespace n, Set<Type> types)
        {
            foreach (Type t in n.Types)
            {
                types.Add(t);
            }
            foreach (Namespace n2 in n.Namespaces)
            {
                GatherTypes(n2, types);
            }
        }
    }
}


