
/*****************************************************************************
 *                                                                           *
 *  CSharpRenderer.cs                                                        *
 *  20 April 2007                                                            *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  Converted from C++ to C# on 4 August 2007                                *
 *                                                                           *
 *  A class that converts the project tree into C# source code.              *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;
using System.Text;

namespace MetaphysicsIndustries.Build
{
	public class CSharpRenderer : IRenderer
	{
		public CSharpRenderer()
		{
			
		}

        public virtual object RenderProject(Project project)
        {
            Dictionary<Type, string> files = new Dictionary<Type,string>();

            Set<Type> types = GatherTypes(project.GlobalNamespace);

            foreach (Type type in types)
            {
                object o;
                o = RenderType(type);
                files[type] = (string)(o);
            }

            return files;
        }

        public virtual string RenderType(Type type)
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine();
            string[] headerLines = type.ParentProject.GenerateHeader(type.Name + ".cs", type.Description);
            foreach (string headerLine in headerLines)
            {
                sb.AppendLine(headerLine);
            }
            sb.AppendLine();
            sb.Append("namespace ");
            sb.Append(type.NamespaceName);
            sb.AppendLine();
            sb.AppendLine("{");

            if (type is Class)
            {
                sb.AppendLine(RenderClass(type as Class).ToString());
            }
            //else if (type is Build.Enum)
            //{
            //}
            else if (type is ValueType)
            {
                sb.AppendLine(RenderValueType(type as ValueType).ToString());
            }
            else if (type is Interface)
            {
                sb.AppendLine(RenderInterface(type as Interface).ToString());
            }
            //else if (type is Build.Delegate)
            //{
            //}
            else
            {
                throw new InvalidOperationException("Unknown kind of object: " + type.ToString());
            }

            sb.AppendLine("}");

            return sb.ToString();
        }

        protected virtual string RenderTypeCommon(Type type, string kind, bool renderBaseClass, bool renderFields)
        {
            StringBuilder sb = new StringBuilder();

            sb.Append("\t");
            sb.Append(RenderVisibility(type.Visibility));
            sb.Append(kind);
            sb.Append(" ");
            sb.Append(type.Name);

            //if ((type.Base != null && renderBaseClass) || type.InterfaceInheritances.Count > 0)
            //{
            //    sb.Append(" : ");

            //    if (type.Base != null && renderBaseClass)
            //    {
            //        RenderTypeReference(cc.Base.InheritedClass, type.ParentNamespace, sb);

            //        //if (type.InterfaceInheritances.Count > 0)
            //        //{
            //        //    sb.Append(", ");
            //        //}
            //    }
            //    //if (type.InterfaceInheritances.Count > 0)
            //    //{
            //    //    Array.ConvertAll<InterfaceInheritance
            //    //    (new List<InterfaceInheritance>(type.InterfaceInheritances)).ToArray()
            //    //}
            //}

            sb.AppendLine();
            sb.AppendLine("    {");


            MemberAccessibility[] accesses =
                new MemberAccessibility[]{ MemberAccessibility.Public,
                                            MemberAccessibility.PublicProtected,
                                            MemberAccessibility.Protected,
                                            MemberAccessibility.Internal,
                                            MemberAccessibility.ProtectedPrivate,
                                            MemberAccessibility.Private};

            bool processed;
            processed = false;

            foreach (MemberAccessibility access in accesses)
            {
                if (processed) { sb.AppendLine(); processed = false; }
                foreach (Method method in type.Methods)
                {
                    if (method.Accessibility == access)
                    {
                        RenderMethod(method, sb);
                        processed = true;
                    }
                }
                if (processed) { sb.AppendLine(); processed = false; }
                foreach (Property prop in type.Properties)
                {
                    if (prop.Accessibility == access)
                    {
                        RenderProperty(prop, sb);
                        processed = true;
                    }
                }
                if (processed) { sb.AppendLine(); processed = false; }
                foreach (Event ev in type.Events)
                {
                    if (ev.Accessibility == access)
                    {
                        RenderEvent(ev, sb);
                        processed = true;
                    }
                }
                if (renderFields)
                {
                    if (processed) { sb.AppendLine(); processed = false; }
                    foreach (Field field in type.Fields)
                    {
                        if (field.Accessibility == access)
                        {
                            RenderField(field, sb);
                            processed = true;
                        }
                    }
                }
            }


            sb.AppendLine("    }");

            return sb.ToString();
        }

        public virtual object RenderInterface(Interface ii)
        {
            return RenderTypeCommon(ii, "interface", false, false);
        }

        public virtual string RenderVisibility(TypeVisibility typeVisibility)
        {
            if (typeVisibility == TypeVisibility.Public)
            {
                return "public ";
            }
            else
            {
                return string.Empty;
            }
        }

        public virtual object RenderValueType(ValueType valueType)
        {
            return RenderTypeCommon(valueType, "struct", true, true);
        }

        public virtual object RenderClass(Class cc)
        {
            return RenderTypeCommon(cc, "class", true, true);
        }

        public virtual void RenderField(Field field, StringBuilder sb)
        {
            sb.Append("\t\t");
            sb.Append(RenderAccessibility(field.Accessibility));
            sb.Append(" ");
            if (field.IsStatic)
            {
                sb.Append("static ");
            }

            RenderTypeReference(field.FieldType, field.ParentType.ParentNamespace, sb);
            sb.Append(" ");
            sb.Append(field.Name);
            sb.AppendLine(";");
        }

        public virtual string RenderAccessibility(MemberAccessibility memberAccessibility)
        {
            switch (memberAccessibility)
            {
                case MemberAccessibility.Public: return "public";
                case MemberAccessibility.PublicProtected: return "protected internal";
                case MemberAccessibility.Protected: return "protected";
                case MemberAccessibility.Internal: return "internal";
                case MemberAccessibility.ProtectedPrivate: return "private";
            }

            return "private";
        }

        public virtual void RenderEvent(Event ev, StringBuilder sb)
        {
            sb.Append("\t\t");
            sb.Append(RenderAccessibility(ev.Accessibility));
            sb.Append(" ");

            if (ev.IsStatic)
            {
                sb.Append("static ");
            }
            else if (ev.IsVirtual)
            {
                sb.Append("virtual ");
            }

            sb.Append("event ");

            RenderTypeReference(ev.EventType, ev.ParentType.ParentNamespace, sb);
            sb.Append(" ");
            sb.Append(ev.Name);

            if (ev.AddAccessor != null || ev.RemoveAccessor != null || ev.RaiseAccessor != null)
            {
                sb.AppendLine();
                sb.AppendLine("\t\t{");
                if (ev.AddAccessor != null)
                {
                    RenderEventAccessor(ev.AddAccessor, sb);
                }
                if (ev.RemoveAccessor != null)
                {
                    RenderEventAccessor(ev.RemoveAccessor, sb);
                }
                if (ev.RaiseAccessor != null)
                {
                    RenderEventAccessor(ev.RaiseAccessor, sb);
                }
                sb.AppendLine("\t\t}");
            }
            else
            {
                sb.AppendLine(";");
            }

        }

        public virtual void RenderEventAccessor(EventAccessor eventAccessor, StringBuilder sb)
        {
            sb.Append("\t\t\t");
            if (eventAccessor.AccessorType == EventAccessorType.Add)
            {
                sb.AppendLine("add");
            }
            else if (eventAccessor.AccessorType == EventAccessorType.Remove)
            {
                sb.AppendLine("remove");
            }
            else
            {
                sb.AppendLine("raise");
            }

            sb.Append("\t\t\t");
            sb.AppendLine("{");

            foreach (Statement statement in eventAccessor.Statements)
            {
                RenderStatement(eventAccessor, statement, sb, "\t\t\t\t");
            }

            sb.Append("\t\t\t");
            sb.AppendLine("}");
        }

        public virtual void RenderProperty(Property prop, StringBuilder sb)
        {
            sb.Append("\t\t");

            if (!(prop.ParentType is Interface))
            {
                sb.Append(RenderAccessibility(prop.Accessibility));
                sb.Append(" ");
            }

            if (prop.IsStatic)
            {
                sb.Append("static ");
            }
            else if (prop.IsVirtual)
            {
                sb.Append("virtual ");
            }

            RenderTypeReference(prop.PropertyType, prop.ParentType.ParentNamespace, sb);

            sb.Append(" ");
            sb.Append(prop.Name);

            if (prop.GetAccessor != null || prop.SetAccessor != null)
            {
                sb.AppendLine();
                sb.AppendLine("\t\t{");
                if (prop.GetAccessor != null)
                {
                    RenderPropertyAccessor(prop.GetAccessor, sb);
                }
                if (prop.SetAccessor != null)
                {
                    RenderPropertyAccessor(prop.SetAccessor, sb);
                }
                sb.AppendLine("\t\t}");
            }
            else
            {
                sb.AppendLine(";");
            }

        }

        public virtual void RenderPropertyAccessor(PropertyAccessor propertyAccessor, StringBuilder sb)
        {
            sb.Append("\t\t\t");
            if (propertyAccessor.AccessorType == PropertyAccessorType.Get)
            {
                sb.Append("get");
            }
            else
            {
                sb.Append("set");
            }

            if (propertyAccessor.ParentType is Interface)
            {
                sb.AppendLine(";");
            }
            else
            {
                sb.AppendLine();
                sb.Append("\t\t\t");
                sb.AppendLine("{");

                foreach (Statement statement in propertyAccessor.Statements)
                {
                    RenderStatement(propertyAccessor, statement, sb, "\t\t\t\t");
                }

                sb.Append("\t\t\t");
                sb.AppendLine("}");
            }
        }

        public void RenderMethod(Method method, StringBuilder sb)
        {
            RenderMethod(method, sb, "\t\t");
        }

        public virtual void RenderMethod(Method method, StringBuilder sb, string indent)
        {
            if (indent == null) { indent = string.Empty; }
            string indent2 = indent + "\t";

            sb.Append(indent);

            if (!(method.ParentType is Interface))
            {
                sb.Append(RenderAccessibility(method.Accessibility));
                sb.Append(" ");
            }

            if (method.IsStatic)
            {
                sb.Append("static ");
            }
            else if (method.IsOverridden)
            {
                sb.Append("override ");
            }
            else if (method.IsAbstract)
            {
                sb.Append("abstract ");
            }
            else if (method.IsVirtual)
            {
                sb.Append("virtual ");
            }
            if (method.IsSealed)
            {
                sb.Append("sealed ");
            }

            RenderTypeReference(method.ReturnType, method.ParentType.ParentNamespace, sb);
            sb.Append(" ");
            sb.Append(method.Name);
            sb.Append("(");
            List<string> paramlist = new List<string>();
            foreach (Parameter param in method.Parameters)
            {
                paramlist.Add(RenderParameter(param));
            }
            sb.Append(string.Join(", ", paramlist.ToArray()));
            sb.Append(")");
            if (method.IsAbstract || method.ParentType is Interface)
            {
                sb.AppendLine(";");
            }
            else
            {
                sb.AppendLine();
                sb.Append(indent);
                sb.AppendLine("{");

                foreach (LocalVar localVar in method.LocalVars)
                {
                    if (localVar.GenerateDeclaration)
                    {
                        sb.Append(indent2);
                        sb.Append(RenderLocalVar(localVar));
                        sb.AppendLine(";");
                    }
                }

                if (method.LocalVars.Count > 0)
                {
                    sb.AppendLine();
                }

                foreach (Statement statement in method.Statements)
                {
                    RenderStatement(method, statement, sb, indent2);
                }

                sb.Append(indent);
                sb.AppendLine("}");
            }
        }

        public virtual void RenderTypeReference(Type type, Namespace parentNamespace, StringBuilder sb)
        {
            bool keyword = false;

            if (type is SystemType)
            {
                System.Type internalType = (type as SystemType).InternalType;

                keyword = true;

                if (internalType == null)
                {
                    sb.Append("void");
                }
                else if (internalType == typeof(void))
                {
                    sb.Append("void");
                }
                else if (internalType == typeof(bool))
                {
                    sb.Append("bool");
                }
                else if (internalType == typeof(sbyte))
                {
                    sb.Append("sbyte");
                }
                else if (internalType == typeof(byte))
                {
                    sb.Append("byte");
                }
                else if (internalType == typeof(char))
                {
                    sb.Append("char");
                }
                else if (internalType == typeof(short))
                {
                    sb.Append("short");
                }
                else if (internalType == typeof(ushort))
                {
                    sb.Append("ushort");
                }
                else if (internalType == typeof(int))
                {
                    sb.Append("int");
                }
                else if (internalType == typeof(uint))
                {
                    sb.Append("uint");
                }
                else if (internalType == typeof(long))
                {
                    sb.Append("long");
                }
                else if (internalType == typeof(ulong))
                {
                    sb.Append("ulong");
                }
                else if (internalType == typeof(float))
                {
                    sb.Append("float");
                }
                else if (internalType == typeof(double))
                {
                    sb.Append("double");
                }
                else if (internalType == typeof(string))
                {
                    sb.Append("string");
                }
                else if (internalType == typeof(object))
                {
                    sb.Append("object");
                }
                else
                {
                    keyword = false;
                }
            }

            if (!keyword)
            {
                if (type.ParentNamespace != parentNamespace)
                {
                    sb.Append(type.NamespaceName);
                    sb.Append(".");
                }
                sb.Append(type.Name);
            }
        }

        public virtual void RenderStatement(Method method, Statement statement, StringBuilder sb, string indent)
        {
            if (statement is ExpressionStatement)
            {
                RenderExpressionStatement(statement as ExpressionStatement, sb, indent);
            }
            else if (statement is ForeachStatement)
            {
                RenderForeachStatement(method, statement as ForeachStatement, sb, indent);
            }
            else if (statement is ForStatement)
            {
                RenderForStatement(method, statement as ForStatement, sb, indent);
            }
            else if (statement is IfStatement)
            {
                RenderIfStatement(method, statement as IfStatement, sb, indent);
            }
            else if (statement is NopStatement)
            {
                RenderNopStatement(method, statement as NopStatement, sb, indent);
            }
            else if (statement is WhileStatement)
            {
                RenderWhileStatement(method, statement as WhileStatement, sb, indent);
            }
            else if (statement is StatementList)
            {
                RenderStatementList(method, statement as StatementList, sb, indent);
            }
            else if (statement is ReturnStatement)
            {
                RenderReturnStatement(method, statement as ReturnStatement, sb, indent);
            }
            else if (statement is BreakStatement)
            {
                RenderBreakStatement(method, statement as BreakStatement, sb, indent);
            }
            else if (statement is ContinueStatement)
            {
                RenderContinueStatement(method, statement as ContinueStatement, sb, indent);
            }
            else
            {
                throw new InvalidOperationException("Unknown kind of statement: " + statement.ToString());
            }
        }

        private void RenderContinueStatement(Method method, ContinueStatement continueStatement, StringBuilder sb, string indent)
        {
            sb.Append(indent);
            sb.Append("continue;");
            sb.AppendLine();
        }

        private void RenderBreakStatement(Method method, BreakStatement breakStatement, StringBuilder sb, string indent)
        {
            sb.Append(indent);
            sb.Append("break;");
            sb.AppendLine();
        }

        public virtual void RenderReturnStatement(Method method, ReturnStatement returnStatement, StringBuilder sb, string indent)
        {
            sb.Append(indent);
            sb.Append("return");
            if (returnStatement.Value != null)
            {
                sb.Append(" ");
                RenderExpression(returnStatement.Value, sb);
            }
            sb.AppendLine(";");
        }

        public virtual void RenderNopStatement(Method method, NopStatement nopStatement, StringBuilder sb, string indent)
        {
        }

        public virtual void RenderStatementList(Method method, StatementList statementList, StringBuilder sb, string indent)
        {
            //if (statementList.Statements.Count > 1)
            //{
            //    sb.Append(indent);
            //    sb.AppendLine("{");
            //}

            string indent2 = indent;// +"\t";
            foreach (Statement st in statementList.Statements)
            {
                RenderStatement(method, st, sb, indent2);
            }

            //if (statementList.Statements.Count > 1)
            //{
            //    sb.Append(indent);
            //    sb.AppendLine("}");
            //}
        }

        public virtual void RenderWhileStatement(Method method, WhileStatement whileStatement, StringBuilder sb, string indent)
        {
            if (whileStatement is DoWhileStatement)
            {
                RenderDoWhileStatement(method, whileStatement as DoWhileStatement, sb, indent);
            }
            else
            {
                sb.Append(indent);
                sb.Append("while (");
                RenderExpression(whileStatement.Condition, sb);
                sb.AppendLine(")");

                sb.Append(indent);
                sb.AppendLine("{");

                string indent2 = indent;
                if (!(whileStatement.Block is StatementList))
                {
                    indent2 += "\t";
                }

                RenderStatement(method, whileStatement.Block, sb, indent2);

                sb.Append(indent);
                sb.AppendLine("}");
            }
        }

        public virtual void RenderIfStatement(Method method, IfStatement ifStatement, StringBuilder sb, string indent)
        {
            RenderIfStatement(method, ifStatement, sb, indent, true);
        }

        public virtual void RenderIfStatement(Method method, IfStatement ifStatement, StringBuilder sb, string indent, bool initialIndent)
        {
            if (initialIndent)
            {
                sb.Append(indent);
            }

            sb.Append("if (");
            RenderExpression(ifStatement.Condition, sb);
            sb.AppendLine(")");

            sb.Append(indent);
            sb.AppendLine("{");

            RenderStatement(method, ifStatement.Block, sb, indent + "\t");

            sb.Append(indent);
            sb.AppendLine("}");

            if (ifStatement.ElseBlock != null && !(ifStatement.ElseBlock is NopStatement))
            {
                sb.Append(indent);
                sb.Append("else");

                if (ifStatement.ElseBlock is IfStatement)
                {
                    sb.Append(" ");
                    RenderIfStatement(method, ifStatement.ElseBlock as IfStatement, sb, indent, false);
                }
                else
                {
                    sb.AppendLine();

                    sb.Append(indent);
                    sb.AppendLine("{");

                    RenderStatement(method, ifStatement.ElseBlock, sb, indent + "\t");

                    sb.Append(indent);
                    sb.AppendLine("}");
                }
            }
        }

        public virtual void RenderForStatement(Method method, ForStatement forStatement, StringBuilder sb, string indent)
        {
            sb.Append(indent);
            sb.Append("for (");
            if (forStatement.Initialization != null)
            {
                RenderExpression(forStatement.Initialization, sb);
            }
            sb.Append("; ");
            if (forStatement.Condition != null)
            {
                RenderExpression(forStatement.Condition, sb);
            }
            sb.Append("; ");
            if (forStatement.Iteration != null)
            {
                RenderExpression(forStatement.Iteration, sb);
            }
            sb.AppendLine(")");

            sb.Append(indent);
            sb.AppendLine("{");

            RenderStatement(method, forStatement.Block, sb, indent + "\t");

            sb.Append(indent);
            sb.AppendLine("}");
        }

        public virtual void RenderForeachStatement(Method method, ForeachStatement foreachStatement, StringBuilder sb, string indent)
        {
            sb.Append(indent);
            sb.Append("foreach (");
            sb.Append(RenderVariable(foreachStatement.Variable));
            //sb.Append(" ");
            //sb.Append(foreachStatement.Variable.Name);
            sb.Append(" in ");
            RenderExpression(foreachStatement.Collection, sb);
            sb.AppendLine(")");

            sb.Append(indent);
            sb.AppendLine("{");

            RenderStatement(method, foreachStatement.Block, sb, indent + "\t");

            sb.Append(indent);
            sb.AppendLine("}");
        }

        public virtual string RenderVariable(Variable variable)
        {
            StringBuilder sb = new StringBuilder();

            RenderTypeReference(variable.Type, variable.ParentMethod.ParentType.ParentNamespace, sb);

            sb.Append(" ");
            sb.Append(variable.Name);

            return sb.ToString();
        }
        public virtual string RenderLocalVar(LocalVar localVar)
        {
            return RenderVariable(localVar);
        }

        public virtual void RenderExpressionStatement(ExpressionStatement expressionStatement, StringBuilder sb, string indent)
        {
            sb.Append(indent);
            RenderExpression(expressionStatement.Expression, sb);
            sb.AppendLine(";");
        }

        public virtual void RenderDoWhileStatement(Method method, DoWhileStatement doWhileStatement, StringBuilder sb, string indent)
        {
            sb.Append(indent);
            sb.AppendLine("do");

            sb.Append(indent);
            sb.AppendLine("{");

            //if (dws.Block != null)
            //{
                RenderStatement(method, doWhileStatement.Block, sb, indent + "\t");
            //}

            sb.Append(indent);
            sb.AppendLine("}");

            sb.Append(indent);
            sb.Append("while (");
            //if (dws.Condition != null)
            //{
                RenderExpression(doWhileStatement.Condition, sb);
            //}
            //else
            //{
            //    sb.Append("true");
            //}
            sb.AppendLine(");");
        }

        public virtual void RenderExpression(Expression expression, StringBuilder sb)
        {
            int prec = GetExpressionPrecedence(expression);
            int prec2;

            if (expression is ArrayElementAccessExpression)
            {
                ArrayElementAccessExpression aeae = expression as ArrayElementAccessExpression;

                prec2 = GetExpressionPrecedence(aeae.Value);
                if (prec > prec2)
                {
                    sb.Append("(");
                }
                RenderExpression(aeae.Value, sb);
                if (prec > prec2)
                {
                    sb.Append(")");
                }
                sb.Append("[");
                RenderExpression(aeae.Index, sb);
                sb.Append("]");
            }
            else if (expression is BooleanLiteralExpression)
            {
                BooleanLiteralExpression ble = expression as BooleanLiteralExpression;

                if (ble.Value)
                {
                    sb.Append("true");
                }
                else
                {
                    sb.Append("false");
                }
            }
            else if (expression is CharLiteralExpression)
            {
                CharLiteralExpression cle = expression as CharLiteralExpression;

                sb.Append("'");
                sb.Append(cle.Value);
                sb.Append("'");
            }
            else if (expression is DoubleLiteralExpression)
            {
                DoubleLiteralExpression dle = expression as DoubleLiteralExpression;

                sb.Append(dle.Value);
            }
            else if (expression is EventAccessExpression)
            {
                EventAccessExpression eae = expression as EventAccessExpression;

                prec2 = GetExpressionPrecedence(eae.Value);
                if (prec > prec2)
                {
                    sb.Append("(");
                }
                RenderExpression(eae.Value, sb);
                if (prec > prec2)
                {
                    sb.Append(")");
                }
                sb.Append(".");
                sb.Append(eae.MemberEvent.Name);
            }
            else if (expression is FieldAccessExpression)
            {
                FieldAccessExpression fae = expression as FieldAccessExpression;

                prec2 = GetExpressionPrecedence(fae.Value);
                if (prec > prec2)
                {
                    sb.Append("(");
                }
                RenderExpression(fae.Value, sb);
                if (prec > prec2)
                {
                    sb.Append(")");
                }
                sb.Append(".");
                sb.Append(fae.MemberField.Name);
            }
            else if (expression is IntegerLiteralExpression)
            {
                IntegerLiteralExpression ile = expression as IntegerLiteralExpression;

                sb.Append(ile.Value);
            }
            else if (expression is LocalVarAccessExpression)
            {
                LocalVarAccessExpression lvae = expression as LocalVarAccessExpression;

                sb.Append(lvae.Variable.Name);
            }
            else if (expression is MethodCallExpression)
            {
                MethodCallExpression mce = expression as MethodCallExpression;

                prec2 = GetExpressionPrecedence(mce.Value);
                if (prec > prec2)
                {
                    sb.Append("(");
                }
                RenderExpression(mce.Value, sb);
                if (prec > prec2)
                {
                    sb.Append(")");
                }

                sb.Append(".");
                sb.Append(mce.MemberMethod.Name);
                sb.Append("(");

                int i;
                for (i = 0; i < mce.Arguments.Count; i++)
                {
                    RenderExpression(mce.Arguments[i], sb);
                    if (i < mce.Arguments.Count - 1)
                    {
                        sb.Append(", ");
                    }
                }
                sb.Append(")");
            }
            else if (expression is ParameterAccessExpression)
            {
                ParameterAccessExpression pae = expression as ParameterAccessExpression;

                sb.Append(pae.Param.Name);
            }
            else if (expression is PropertyAccessExpression)
            {
                PropertyAccessExpression pae = expression as PropertyAccessExpression;

                prec2 = GetExpressionPrecedence(pae.Value);
                if (prec > prec2)
                {
                    sb.Append("(");
                }
                RenderExpression(pae.Value, sb);
                if (prec > prec2)
                {
                    sb.Append(")");
                }
                sb.Append(".");
                sb.Append(pae.MemberProperty.Name);
            }
            else if (expression is SingleLiteralExpression)
            {
                SingleLiteralExpression sle = expression as SingleLiteralExpression;

                sb.Append(sle.Value);
            }
            else if (expression is StringLiteralExpression)
            {
                StringLiteralExpression sle = expression as StringLiteralExpression;

                sb.Append("\"");
                sb.Append(RenderStringLiteral(sle));
                sb.Append("\"");
            }
            else if (expression is TernaryConditionalExpression)
            {
                TernaryConditionalExpression tce = expression as TernaryConditionalExpression;

                sb.Append("(");
                RenderExpression(tce.Conditional, sb);
                sb.Append(")?(");
                RenderExpression(tce.TrueExpression, sb);
                sb.Append("):(");
                RenderExpression(tce.FalseExpression, sb);
                sb.Append(")");
            }
            else if (expression is ThisExpression)
            {
                sb.Append("this");
            }
            else if (expression is TypeOfExpression)
            {
                TypeOfExpression toe = expression as TypeOfExpression;

                sb.Append("typeof(");
                RenderExpression(toe.Operand, sb);
                sb.Append(")");
            }
            else if (expression is BinaryOperationExpression)
            {
                BinaryOperationExpression boe = expression as BinaryOperationExpression;

                prec2 = GetExpressionPrecedence(boe.LeftOperand);
                if (prec > prec2)
                {
                    sb.Append("(");
                }
                RenderExpression(boe.LeftOperand, sb);
                if (prec > prec2)
                {
                    sb.Append(")");
                }

                sb.Append(" ");
                sb.Append(boe.Symbol);
                sb.Append(" ");

                prec2 = GetExpressionPrecedence(boe.RightOperand);
                if (prec > prec2)
                {
                    sb.Append("(");
                }
                RenderExpression(boe.RightOperand, sb);
                if (prec > prec2)
                {
                    sb.Append(")");
                }
            }
            else if (expression is UnaryOperationExpression)
            {
                UnaryOperationExpression uoe = expression as UnaryOperationExpression;

                if (uoe.IsPrefix)
                {
                    sb.Append(uoe.Symbol);
                }

                prec2 = GetExpressionPrecedence(uoe.Operand);
                if (prec > prec2)
                {
                    sb.Append("(");
                }
                RenderExpression(uoe.Operand, sb);
                if (prec > prec2)
                {
                    sb.Append(")");
                }

                if (!uoe.IsPrefix)
                {
                    sb.Append(uoe.Symbol);
                }
            }
            else if (expression is NullExpression)
            {
                sb.Append("null");
            }
            else
            {
                throw new InvalidOperationException("Unknown kind of expression: \r\n" + expression.ToString());
            }
        }

        public virtual string RenderStringLiteral(StringLiteralExpression stringLiteralExpression)
        {
            string ret = stringLiteralExpression.Value;
            ret = ret.Replace("\"", "\\\"");
            ret = ret.Replace("\\", "\\\\");
            ret = ret.Replace("\t", "\\t");
            ret = ret.Replace("\n", "\\n");
            ret = ret.Replace("\r", "\\r");
            return ret;
        }

        public virtual string RenderParameter(Parameter param)
        {
            return RenderVariable(param);
        }

        protected virtual Set<Type> GatherTypes(Namespace ns)
        {
            Set<Type> types = new Set<Type>();
            GatherTypes(ns, types);
            return types;
        }

        protected virtual void GatherTypes(Namespace ns, Set<Type> types)
        {
            foreach (Type type in ns.Types)
            {
                types.Add(type);
            }
            foreach (Namespace ns2 in ns.Namespaces)
            {
                GatherTypes(ns2, types);
            }
        }

        protected virtual int GetExpressionPrecedence(Expression expression)
        {
            if (expression == null) { throw new ArgumentNullException("expression"); }

            if (expression is BooleanLiteralExpression ||
                expression is CharLiteralExpression ||
                expression is DoubleLiteralExpression ||
                expression is IntegerLiteralExpression ||
                expression is SingleLiteralExpression ||
                expression is StringLiteralExpression ||
                expression is ThisExpression ||
                expression is NullExpression ||
                expression is ParameterAccessExpression ||
                expression is LocalVarAccessExpression ||
                false)
            {
                return 1600;
            }

            if (expression is MethodCallExpression ||
                expression is PropertyAccessExpression ||
                expression is EventAccessExpression ||
                expression is FieldAccessExpression ||
                expression is ArrayElementAccessExpression ||
                expression is TypeOfExpression ||
                expression is IncrementExpression ||
                expression is DecrementExpression)
            {
                return 1500;
            }

            if (expression is LogicalNotExpression ||
                expression is BitwiseNotExpression)
            {
                return 1400;
            }

            if (expression is MultiplicationExpression ||
                expression is ModExpression ||
                expression is DivisionExpression)
            {
                return 1300;
            }

            if (expression is AdditionExpression ||
                expression is SubtractionExpression)
            {
                return 1200;
            }

            if (expression is BitshiftLeftExpression ||
                expression is BitshiftRightExpression)
            {
                return 1100;
            }

            if (expression is LessThanExpression ||
                expression is LessOrEqualExpression ||
                expression is GreaterThanExpression ||
                expression is GreaterOrEqualExpression
                //is
                //as
                )
            {
                return 1000;
            }

            if (expression is EqualExpression ||
                expression is NotEqualExpression)
            {
                return 900;
            }

            if (expression is BitwiseAndExpression)
            {
                return 800;
            }

            if (expression is BitwiseXorExpression)
            {
                return 700;
            }

            if (expression is BitwiseOrExpression)
            {
                return 600;
            }

            if (expression is LogicalAndExpression)
            {
                return 500;
            }

            if (expression is LogicalOrExpression)
            {
                return 400;
            }

            //null coalescing

            if (expression is TernaryConditionalExpression)
            {
                return 200;
            }

            if (expression is AssignmentExpression ||
                expression is MultiplicationAssignmentExpression ||
                expression is DivisionAssignmentExpression ||
                expression is ModAssignmentExpression ||
                expression is AdditionAssignmentExpression ||
                expression is SubtractionAssignmentExpression ||
                expression is BitshiftLeftAssignmentExpression ||
                expression is BitshiftRightAssignmentExpression ||
                expression is BitwiseAndAssignmentExpression ||
                expression is BitwiseXorAssignmentExpression ||
                expression is BitwiseOrAssignmentExpression)
            {
                return 100;
            }

            throw new InvalidOperationException("Unknown kind of expression: " + expression.ToString());
        }
	}
}
