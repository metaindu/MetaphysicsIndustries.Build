
/*****************************************************************************
 *                                                                           *
 *  Decompiler.cs                                                            *
 *  10 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  This class decompiles an array of IlStatements into higher-level         *
 *    Statement graph                                                      *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using System.Text;
using MetaphysicsIndustries.Collections;
using MetaphysicsIndustries.Algorithms;

namespace MetaphysicsIndustries.Build
{
    public partial class Decompiler
    {

        //try decompiling the following methods. They have complex structure.
        //
        //System.Runtime.Serialization.Formatters.Binary.__BinaryParser.Run()
        //System.Runtime.Serialization.Formatters.Binary.ObjectReader.Deserialize(System.Runtime.Remoting.Messaging.HeaderHandler handler, __BinaryParser serParser, bool fCheck, bool isCrossAppDomain, System.Runtime.Remoting.Messaging.IMethodCallMessage methodCallMessage)
        //System.Runtime.Serialization.Formatters.Binary.BinaryFormatter.Deserialize(System.IO.Stream serializationStream, System.Runtime.Remoting.Messaging.HeaderHandler handler, bool fCheck, bool isCrossAppDomain, System.Runtime.Remoting.Messaging.IMethodCallMessage methodCallMessage)
        //! System.DelegateSerializationHolder.GetDelegateSerializationInfo(SerializationInfo info, Type delegateType, object target, MethodInfo method, int targetIndex)


        public delegate void DecompileDebugCallback(IlStatement[] statements, Set<IlStatement> nodesOfIntereset, Set<List<IlStatement>> bags, Dictionary<IlStatement, List<IlStatement>> bagFromIlStatement, object param);
        public delegate void DecompileDebugCallback2(IlStatement[] statements, DecompilerFlow[] flows, object param);

        public Statement[] Decompile(IlStatement[] ilStatements, DecompileDebugCallback2 callback, object param)
        {
            DecompilerFlow[] flows = new DecompilerFlow[ilStatements.Length];

            Dictionary<IlStatement, DecompilerFlow> matchup = new Dictionary<IlStatement, DecompilerFlow>();

            int i;
            for (i = 0; i < ilStatements.Length; i++)
            {
                flows[i] = new DecompilerFlow();
                flows[i].IlStatement = ilStatements[i];
                matchup[ilStatements[i]] = flows[i];
            }
            for (i = 0; i < ilStatements.Length; i++)
            {
                IlStatement ilst = ilStatements[i];
                if (i < ilStatements.Length - 1 &&
                    !(ilst is BranchUnconditionalIlStatement ||
                      ilst is ReturnIlStatement ||
                      ilst is ThrowIlStatement))
                {
                    flows[i].Next = flows[i + 1];
                    flows[i].Targets.Add(flows[i + 1]);
                }

                if (ilst is BranchIlStatement)
                {
                    flows[i].Targets.Add(matchup[(ilst as BranchIlStatement).Target]);
                }
                else if (ilst is SwitchIlStatement)
                {
                    foreach (IlStatement target in (ilst as SwitchIlStatement).Targets)
                    {
                        flows[i].Targets.Add(matchup[target]);
                    }
                }
            }

            callback(ilStatements, flows, param);

            throw new NotImplementedException();
        }

        //public Statement[] Decompile(IlStatement[] ilStatements, DecompileDebugCallback callback, object param)
        //{
        //    Set<IlStatement> nodesOfInterest = new Set<IlStatement>();

        //    foreach (IlStatement il in ilStatements)
        //    {
        //        if (il is BranchIlStatement)
        //        {
        //            nodesOfInterest.Add(il);
        //            nodesOfInterest.Add(((BranchIlStatement)il).Target);
        //        }
        //    }

        //    Set<List<IlStatement>> bags = new Set<List<IlStatement>>();
        //    List<IlStatement> currentBag = new List<IlStatement>();

        //    foreach (IlStatement il in ilStatements)
        //    {
        //        if (nodesOfInterest.Contains(il))
        //        {
        //            bags.Add(new List<IlStatement>(new IlStatement[] { il }));

        //            if (currentBag.Count > 0)
        //            {
        //                bags.Add(currentBag);
        //                currentBag = new List<IlStatement>();
        //            }
        //        }
        //        else
        //        {
        //            currentBag.Add(il);
        //        }
        //    }

        //    if (currentBag.Count > 0)
        //    {
        //        bags.Add(currentBag);
        //    }

        //    Dictionary<IlStatement, List<IlStatement>> bagFromStatement = new Dictionary<IlStatement, List<IlStatement>>();

        //    foreach (List<IlStatement> bag in bags)
        //    {
        //        foreach (IlStatement il in bag)
        //        {
        //            bagFromStatement[il] = bag;
        //        }
        //    }

        //    callback(ilStatements, nodesOfInterest, bags, bagFromStatement, param);

        //    //identify cycles --> loops
        //    //identify branching patterns --> if/else
        //    //start converting bags into Statements

        //    //foreach (List<IlStatement> bag in bags)
        //    //{
        //    //    if (bag[0] is BranchIlStatement) { continue; }

        //    //    Statement[] stmnts = DecompileStatements(bag.ToArray());
        //    //}
            
        //    throw new NotImplementedException();
        //}

        //public Statement[] DecompileStatements(IlStatement[] ilStatements)//, DisassemblyManager man)
        //{
        //    List<Statement> list = new List<Statement>();
        //    Stack<Expression> stack = new Stack<Expression>();
        //    int i;
        //    int k = -1;

        //    foreach (IlStatement ilst in ilStatements)
        //    {
        //        k++;
        //        if (ilst is BranchIlStatement)
        //        {
        //            throw new InvalidOperationException("Invalid IlStatement");
        //        }
        //        else if (ilst is NopIlStatement)
        //        {
        //            list.Add(new NopStatement());
        //            //continue;
        //        }
        //        else if (ilst is ThrowIlStatement)
        //        {
        //            throw new NotImplementedException();
        //            //list.Add(new ThrowStatement());
        //        }
        //        else if (ilst is ReturnIlStatement)
        //        {
        //            ReturnStatement rs = new ReturnStatement();
        //            if (stack.Count > 1)
        //            {
        //                throw new InvalidOperationException("Too many items on the stack when returning");
        //            }
        //            if (stack.Count == 1)
        //            {
        //                rs.Value = stack.Pop();
        //            }
        //            list.Add(rs);
        //        }
        //        else if (ilst is DupIlStatement)
        //        {
        //            stack.Push(stack.Peek());
        //        }
        //        else if (ilst is PopIlStatement)
        //        {
        //            stack.Pop();
        //        }
        //        else if (ilst is BoxIlStatement ||
        //                 ilst is UnboxIlStatement ||
        //                 ilst is UnboxAnyIlStatement)
        //        {
        //            //do nothing, I guess
        //            //boxing concerns in-memory representations of value 
        //            //types, and doesn't have any direct impact on 
        //            //decompiled code (at this stage? I think?)
        //        }
        //        else
        //        {
        //            Expression[] stackItems = new Expression[ilst.StackItemsPopped];
        //            int j = ilst.StackItemsPopped;
        //            for (i = 0; i < j; i++)
        //            {
        //                stackItems[j-i-1] = stack.Pop();
        //            }
        //            Expression expr = ExpressionFromIlStatement(ilst, stackItems);

        //            for (i = 0; i < ilst.StackItemsPushed; i++)
        //            {
        //                stack.Push(expr);
        //            }

        //            if (ilst.StackItemsPushed < 1)
        //            {
        //                list.Add(new ExpressionStatement(expr));
        //            }
        //        }
        //    }

        //    CSharpRenderer renderer = new CSharpRenderer();
        //    CSharpRenderContext context = new CSharpRenderContext();
        //    StringBuilder sb = new StringBuilder();
        //    Method m = new Method();
        //    m.Name = "TestMethod";
        //    Class c = new Class();
        //    c.Name = "TestClass";
        //    c.Methods.Add(m);
        //    context.CurrentMethod = m;
        //    context.CurrentType = c;
        //    //context.Usings.Add(SystemTypes.String.ParentNamespace);
        //    foreach (Statement st in list)
        //    {
        //        renderer.RenderStatement(m, st, sb, string.Empty, context);
        //    }

        //    return list.ToArray();
        //}

        //private void ApplyArgs(Expression expr, Expression[] args)
        //{
        //    throw new Exception("The method or operation is not implemented.");
        //}

        //private Expression ExpressionFromIlStatement(IlStatement ilst, Expression[] stackItems)
        //{
        //    int i;
        //    if (ilst is LoadArgumentIlStatement)
        //    {
        //        Parameter p = ((IParameterContainerIlStatement)ilst).Parameter;
        //        if (p == LoadArgumentIlStatement.ThisParameter)
        //        {
        //            return new ThisExpression();
        //        }
        //        else
        //        {
        //            return new ParameterAccessExpression(p);//LoadArgumentIlStatement
        //        }
        //    }
        //    else if (ilst is CallMethodIlStatement || ilst is CallVirtualIlStatement)
        //    {
        //        MethodCallExpression mce = new MethodCallExpression();
        //        mce.MemberMethod = ((IMethodTokenContainerIlStatement)ilst).Method;
        //        mce.Arguments.Clear();
        //        mce.Arguments.AddRange(stackItems);
        //        if (mce.MemberMethod.IsValueTypeConstructor)
        //        {
        //            mce.Value = stackItems[0];
        //            mce.Arguments.RemoveAt(0);
        //        }
        //        //for (i = 0; i < mce.MemberMethod.Parameters.Count; i++)
        //        //{
        //        //    mce.Arguments.Add(stackItems[i]);
        //        //}

        //        return mce;
        //    }
        //    else if (ilst is NewObjectIlStatement)
        //    {
        //        NewExpression ne = new NewExpression();
        //        ne.Type = ((IMethodTokenContainerIlStatement)ilst).Method.ParentType;
        //        ne.ConstructorArguments.Clear();
        //        ne.ConstructorArguments.AddRange(stackItems);
        //        //for (i = 0; i < ilst.StackItemsPopped; i++)
        //        //{
        //        //    ne.ConstructorArguments.Add(stackItems[i]);
        //        //}

        //        return ne;
        //    }
        //    else if (ilst is CallMethodIndirectIlStatement)
        //    {
        //        throw new NotImplementedException();
        //    }
        //    else if (ilst is LoadLocalVarAddressIlStatement)
        //    {
        //        if (((LoadLocalVarAddressIlStatement)ilst).LocalVar.Type is Struct)
        //        {
        //            //we're doing something with boxing?
        //            return new LocalVarAccessExpression(((LoadLocalVarAddressIlStatement)ilst).LocalVar);
        //        }

        //        throw new InvalidOperationException("ldloca on a non-value-type");
        //    }
        //    else if (ilst is LoadArgumentAddressIlStatement)
        //    {
        //        if (((LoadArgumentAddressIlStatement)ilst).Parameter.Type is Struct)
        //        {
        //            //we're doing something with boxing?
        //            return new ParameterAccessExpression(((LoadArgumentAddressIlStatement)ilst).Parameter);
        //        }

        //        throw new InvalidOperationException("ldarga on a non-value-type");
        //    }


        //    return ExpressionFromIlStatementEx(ilst, stackItems);
        //}

    }
}
