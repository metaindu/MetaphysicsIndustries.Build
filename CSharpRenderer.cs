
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

        public static readonly string DefaultIndent = "    ";

        public static string Pluralize(string noun)
        {
            string end = string.Empty;
            int len = noun.Length;

            if (len < 3)
            {
                return noun + "s";
            }

            char ch1 = noun[len - 1];
            char ch2 = noun[len - 2];

            if (string.Compare(noun, "child", true) == 0)
            {
                end = "ren";
            }
            else if (ch1 == 's' || ch1 == 'x' || ch1 == 'z')
            {
                end = "es";
            }
            else if (ch2 != 'a' && ch2 != 'e' && ch2 != 'i' &&
                      ch2 != 'o' && ch2 != 'u' && ch2 != 'd' &&
                      ch2 != 'g' && ch2 != 'k' && ch2 != 'p' &&
                      ch2 != 'r' && ch2 != 't' && ch1 == 'h')
            {
                end = "es";
            }
            else if (ch2 != 'a' && ch2 != 'e' && ch2 != 'i' &&
                      ch2 != 'o' && ch2 != 'u' && ch1 == 'y')
            {
                noun = noun.Substring(0, len - 1);
                end = "ies";
            }
            else if (ch2 != 'a' && ch2 != 'e' && ch2 != 'i' &&
                      ch2 != 'o' && ch2 != 'u' && ch1 == 'o')
            {
                end = "es";
            }
            else
            {
                end = "s";
            }

            if (noun.CompareTo(noun.ToUpper()) == 0)
            {
                end = end.ToUpper();
            }

            return noun + end;
        }

        public virtual object RenderProject(Project project)
        {
            Dictionary<Type, string> files = new Dictionary<Type, string>();

            Set<Type> types = GatherTypes(project);

            foreach (Type type in types)
            {
                string codeFile;
                codeFile = RenderType(type);
                files[type] = (string)(codeFile);
            }

            return files;
        }

        public virtual string RenderType(Type type)
        {
            StringBuilder sb = new StringBuilder();

            Project proj = type.ParentProject;

            sb.AppendLine();

            if (proj != null)
            {
                string[] headerLines = proj.GenerateHeader(type.Name + ".cs", type.Description);
                foreach (string headerLine in headerLines)
                {
                    sb.AppendLine(headerLine);
                }
                sb.AppendLine();
            }

            sb.AppendLine("using System;");
            sb.AppendLine("using System.Collections.Generic;");
            sb.AppendLine("using MetaphysicsIndustries.Collections;");

            sb.AppendLine();

            string indent = string.Empty;

            if (type.ParentNamespace != null && !string.IsNullOrEmpty(type.NamespaceName))
            {
                sb.Append("namespace ");
                sb.Append(type.NamespaceName);
                sb.AppendLine();
                sb.AppendLine("{");
                indent = DefaultIndent;
            }

            if (type is Class)
            {
                sb.Append(RenderTypeCommon(type, "class", indent));
            }
            //else if (type is Build.Enum)
            //{
            //}
            else if (type is Struct)
            {
                sb.Append(RenderTypeCommon(type, "struct", indent));
            }
            else if (type is Interface)
            {
                sb.Append(RenderTypeCommon(type, "interface", indent));
            }
            //else if (type is Build.Delegate)
            //{
            //}
            else
            {
                throw new InvalidOperationException("Unknown kind of object: " + type.ToString());
            }

            if (type.ParentNamespace != null && !string.IsNullOrEmpty(type.NamespaceName))
            {
                sb.AppendLine("}");
            }

            sb.AppendLine();
            sb.AppendLine();

            return sb.ToString();
        }

        protected virtual string RenderTypeCommon(Type type, string kind, string indent)
        {
            StringBuilder sb = new StringBuilder();
            bool renderBaseClass = !(type is Struct || type is EnumType);



            sb.Append(indent);
            sb.Append(RenderVisibility(type.Visibility));
            sb.Append(kind);
            sb.Append(" ");
            sb.Append(type.Name);

            bool first = true;

            if ((type.BaseClass != null && renderBaseClass) || type.InheritedInterfaces.Count > 0)
            {
                sb.Append(" : ");

                if (type.BaseClass != null && renderBaseClass)
                {
                    RenderTypeReference(type.BaseClass, type.ParentNamespace, sb);

                    if (type.InheritedInterfaces.Count > 0)
                    {
                        sb.Append(", ");
                    }

                    first = false;
                }
                if (type.InheritedInterfaces.Count > 0)
                {
                    foreach (Interface ii in type.InheritedInterfaces)
                    {
                        if (first)
                        {
                            first = false;
                        }
                        else
                        {
                            sb.Append(", ");
                        }

                        RenderTypeReference(ii, type.ParentNamespace, sb);
                    }
                }
            }

            sb.AppendLine();
            sb.Append(indent);
            sb.AppendLine("{");


            MemberAccessibility[] accesses =
                new MemberAccessibility[]{ MemberAccessibility.Public,
                                            MemberAccessibility.PublicProtected,
                                            MemberAccessibility.Protected,
                                            MemberAccessibility.Internal,
                                            MemberAccessibility.ProtectedPrivate,
                                            MemberAccessibility.Private};

            //bool processed;
            //processed = false;

            first = true;

            foreach (MemberAccessibility access in accesses)
            {
                //if (processed) { sb.AppendLine(); processed = false; }
                foreach (Constructor constructor in type.Constructors)
                {
                    if (constructor.Accessibility == access)
                    {
                        if (first) { first = false; } else { sb.AppendLine(); }
                        RenderMethod(constructor, sb, indent + DefaultIndent);
                        //processed = true;
                    }
                }

                //if (processed) { sb.AppendLine(); processed = false; }
                foreach (Method method in type.Methods)
                {
                    if (method.Accessibility == access)
                    {
                        if (first) { first = false; } else { sb.AppendLine(); }
                        RenderMethod(method, sb, indent + DefaultIndent);
                        //processed = true;
                    }
                }

                //if (processed) { sb.AppendLine(); processed = false; }
                foreach (Property prop in type.Properties)
                {
                    if (prop.Accessibility == access)
                    {
                        if (first) { first = false; } else { sb.AppendLine(); }
                        RenderProperty(prop, sb, indent + DefaultIndent);
                        //processed = true;
                    }
                }

                //if (processed) { sb.AppendLine(); processed = false; }
                foreach (Event ev in type.Events)
                {
                    if (ev.Accessibility == access)
                    {
                        if (first) { first = false; } else { sb.AppendLine(); }
                        RenderEvent(ev, sb);
                        //processed = true;
                    }
                }



                //if (processed) { sb.AppendLine(); processed = false; }
                Field accessField = null;
                foreach (Field field in type.Fields)
                {
                    if (field.Accessibility == access)
                    {
                        accessField = field;
                        break;
                    }
                }
                if (accessField != null)
                {
                    if (first) { first = false; } else { sb.AppendLine(); }

                    foreach (Field field in type.Fields)
                    {
                        if (field.Accessibility == access)
                        {
                            RenderField(field, sb);
                            //processed = true;
                        }
                    }
                }

            }


            sb.AppendLine(indent + "}");

            return sb.ToString();
        }

        //public virtual string RenderInterface(Interface ii, string indent)
        //{
        //    return RenderTypeCommon(ii, "interface", indent);
        //}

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

        //public virtual string RenderValueType(ValueType valueType, string indent)
        //{
        //    return RenderTypeCommon(valueType, "struct", indent);
        //}

        //public virtual string RenderClass(Class cc, string indent)
        //{
        //    return RenderTypeCommon(cc, "class", indent);
        //}

        public virtual void RenderField(Field field, StringBuilder sb)
        {
            sb.Append(DefaultIndent + DefaultIndent);
            sb.Append(RenderAccessibility(field.Accessibility));
            sb.Append(" ");
            if (field.IsStatic)
            {
                sb.Append("static ");
            }

            RenderTypeReference(field.FieldType, field.ParentType.ParentNamespace, sb);
            sb.Append(" ");
            sb.Append(field.Name);
            if (field.Initialization != null)
            {
                sb.Append(" = ");
                RenderExpression(field.Initialization, sb);
            }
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
            sb.Append(DefaultIndent + DefaultIndent);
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
                sb.Append(DefaultIndent);
                sb.Append(DefaultIndent);
                sb.AppendLine("{");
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
                sb.Append(DefaultIndent);
                sb.Append(DefaultIndent);
                sb.AppendLine("}");
            }
            else
            {
                sb.AppendLine(";");
            }

        }

        public virtual void RenderEventAccessor(EventAccessor eventAccessor, StringBuilder sb)
        {
            string indent = DefaultIndent + DefaultIndent + DefaultIndent;
            sb.Append(indent);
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

            sb.Append(indent);
            sb.AppendLine("{");

            foreach (Statement statement in eventAccessor.Statements)
            {
                RenderStatement(eventAccessor, statement, sb, indent + DefaultIndent);
            }

            sb.Append(indent);
            sb.AppendLine("}");
        }

        public virtual void RenderProperty(Property prop, StringBuilder sb, string indent)
        {

            sb.Append(indent);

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
                sb.AppendLine(indent + "{");
                if (prop.GetAccessor != null)
                {
                    RenderPropertyAccessor(prop.GetAccessor, sb);
                }
                if (prop.SetAccessor != null)
                {
                    RenderPropertyAccessor(prop.SetAccessor, sb);
                }
                sb.AppendLine(indent + "}");
            }
            else
            {
                sb.AppendLine(";");
            }

        }

        public virtual void RenderPropertyAccessor(PropertyAccessor propertyAccessor, StringBuilder sb)
        {
            string indent = DefaultIndent + DefaultIndent + DefaultIndent;
            sb.Append(indent);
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
                sb.Append(indent);
                sb.AppendLine("{");

                foreach (Statement statement in propertyAccessor.Statements)
                {
                    RenderStatement(propertyAccessor, statement, sb, indent+DefaultIndent);
                }

                sb.Append(indent);
                sb.AppendLine("}");
            }
        }

        //public void RenderMethod(Method method, StringBuilder sb, string indent)
        //{
        //    RenderMethod(method, sb, indent + DefaultIndent);
        //}

        public virtual void RenderMethod(Method method, StringBuilder sb, string indent)
        {
            if (indent == null) { indent = string.Empty; }
            string indent2 = indent + DefaultIndent;

            sb.Append(indent);

            if (!(method.ParentType is Interface) && !method.IsExplicitInterfaceImplementation)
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

            if (!(method is Constructor))
            {
                RenderTypeReference(method.ReturnType, method.ParentType.ParentNamespace, sb);
                sb.Append(" ");
            }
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

                RenderStatementsInStatementContainer(method, method, sb, indent2);

                sb.Append(indent);
                sb.AppendLine("}");
            }
        }

        public virtual void RenderStatementsInStatementContainer(Method method, IStatementContainer statementContainer, StringBuilder sb, string indent)
        {
            foreach (Statement statement in statementContainer.Statements)
            {
                RenderStatement(method, statement, sb, indent);
            }
        }

        public virtual string RenderTypeReference(Type type)
        {
            StringBuilder sb = new StringBuilder();

            RenderTypeReference(type, null, sb);

            return sb.ToString();
        }

        public virtual void RenderTypeReference(Type type, StringBuilder sb)
        {
            RenderTypeReference(type, null, sb);
        }

        public virtual string RenderTypeReference(Type type, Namespace currentNamespace)
        {
            StringBuilder sb = new StringBuilder();

            RenderTypeReference(type, currentNamespace, sb);

            return sb.ToString();
        }

        public virtual void RenderTypeReference(Type type, Namespace currentNamespace, StringBuilder sb)
        {
            bool keyword = false;

            if (type is ISystemType)
            {
                System.Type internalType = (type as ISystemType).InternalType;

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
                if ((type.ParentNamespace != currentNamespace || currentNamespace == null) &&
                    !string.IsNullOrEmpty(type.NamespaceName))
                {
                    sb.Append(type.NamespaceName);
                    sb.Append(".");
                }
                sb.Append(type.Name);

                if (type.GenericTypeArguments.Count > 0)
                {
                    sb.Append("<");
                    bool first = true;
                    foreach (Type arg in type.GenericTypeArguments)
                    {
                        if (first)
                        {
                            first = false;
                        }
                        else
                        {
                            sb.Append(", ");
                        }
                        RenderTypeReference(arg, currentNamespace, sb);
                    }
                    sb.Append(">");
                }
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
            else if (statement is NopStatement)
            {
                RenderNopStatement(method, statement as NopStatement, sb, indent);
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
            sb.AppendLine();
        }

        public virtual void RenderStatementList(Method method, StatementList statementList, StringBuilder sb, string indent)
        {
            //if (statementList.Statements.Count > 1)
            //{
            //    sb.Append(indent);
            //    sb.AppendLine("{");
            //}

            string indent2 = indent;// +DefaultIndent;
            //foreach (Statement st in statementList.Statements)
            //{
            //    RenderStatement(method, st, sb, indent2);
            //}
            RenderStatementsInStatementContainer(method, statementList, sb, indent2);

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

                string indent2 = indent + DefaultIndent;
                //if (!(whileStatement.Block is StatementList))
                //{
                //    indent2 += DefaultIndent;
                //}

                RenderStatementsInStatementContainer(method, whileStatement, sb, indent2);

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

            RenderStatementsInStatementContainer(method, ifStatement, sb, indent + DefaultIndent);

            sb.Append(indent);
            sb.AppendLine("}");

            if (ifStatement.Else.Statements.Count > 0 &&
                !((ifStatement.Else.Statements.Count == 1 && ifStatement.Else.Statements[0] is NopStatement))
                )
            {
                sb.Append(indent);
                sb.Append("else");

                if (ifStatement.Else.Statements.Count == 1 && ifStatement.Else.Statements[0] is IfStatement)
                {
                    sb.Append(" ");
                    RenderIfStatement(method, (IfStatement)(ifStatement.Else.Statements[0]), sb, indent, false);
                }
                else
                {
                    sb.AppendLine();

                    sb.Append(indent);
                    sb.AppendLine("{");

                    RenderStatementsInStatementContainer(method, ifStatement.Else, sb, indent + DefaultIndent);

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

            RenderStatementsInStatementContainer(method, forStatement, sb, indent + DefaultIndent);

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

            RenderStatementsInStatementContainer(method, foreachStatement, sb, indent + DefaultIndent);

            sb.Append(indent);
            sb.AppendLine("}");
        }

        public virtual string RenderVariable(Variable variable)
        {
            StringBuilder sb = new StringBuilder();

            Namespace ns = null;

            if (variable != null &&
                variable.ParentMethod != null &&
                variable.ParentMethod.ParentType != null)
            {
                ns = variable.ParentMethod.ParentType.ParentNamespace;
            }

            RenderTypeReference(variable.Type, ns, sb);

            sb.Append(" ");
            sb.Append(variable.Name);

            return sb.ToString();
        }
        public virtual string RenderLocalVar(LocalVar localVar)
        {
            string var = RenderVariable(localVar);
            if (localVar.Initialization != null)
            {
                StringBuilder sb = new StringBuilder(var + " = ");
                RenderExpression(localVar.Initialization, sb);
                var = sb.ToString();
            }
            return var;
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
            RenderStatementsInStatementContainer(method, doWhileStatement, sb, indent + DefaultIndent);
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
            //int prec2;

            if (expression is ArrayElementAccessExpression)
            {
                RenderArrayElementAccessExpression(expression as ArrayElementAccessExpression, sb, prec);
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
                sb.Append(EscapeCharLiteral(cle.Value));
                sb.Append("'");
            }
            else if (expression is DoubleLiteralExpression)
            {
                DoubleLiteralExpression dle = expression as DoubleLiteralExpression;

                sb.Append(dle.Value);
            }
            else if (expression is EventAccessExpression)
            {
                RenderEventAccessExpression(expression as EventAccessExpression, sb, prec);
            }
            else if (expression is FieldAccessExpression)
            {
                RenderFieldAccessExpression(expression as FieldAccessExpression, sb, prec);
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
                RenderMethodCallExpression(expression as MethodCallExpression, sb, prec);
            }
            else if (expression is ParameterAccessExpression)
            {
                ParameterAccessExpression pae = expression as ParameterAccessExpression;

                sb.Append(pae.Param.Name);
            }
            else if (expression is PropertyAccessExpression)
            {
                RenderPropertyAccessExpression(expression as PropertyAccessExpression, sb, prec);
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
                sb.Append(EscapeStringLiteral(sle.Value));
                sb.Append("\"");
            }
            else if (expression is TernaryConditionalExpression)
            {
                RenderTernaryConditionalExpression(expression as TernaryConditionalExpression, sb);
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
                RenderBinaryOperationExpression(expression as BinaryOperationExpression, sb, prec);
            }
            else if (expression is UnaryOperationExpression)
            {
                RenderUnaryOperationExpression(expression as UnaryOperationExpression, sb, prec);
            }
            else if (expression is NullExpression)
            {
                sb.Append("null");
            }
            else if (expression is ValueExpression)
            {
                sb.Append("value");
            }
            else if (expression is NewExpression)
            {
                RenderNewExpression(expression as NewExpression, sb);
            }
            else if (expression is NewArrayExpression)
            {
                RenderNewArrayExpression(expression as NewArrayExpression, sb);
            }
            else
            {
                throw new InvalidOperationException("Unknown kind of expression: \r\n" + expression.ToString());
            }
        }

        public string EscapeCharLiteral(char ch)
        {
            string ret = ch.ToString();
            ret = ret.Replace("\\", "\\\\");
            ret = ret.Replace("\'", "\\\'");
            ret = ret.Replace("\t", "\\t");
            ret = ret.Replace("\n", "\\n");
            ret = ret.Replace("\r", "\\r");
            return ret;
        }

        public string EscapeStringLiteral(string str)
        {
            if (string.IsNullOrEmpty(str)) { return str; }

            string ret = str;
            ret = ret.Replace("\\", "\\\\");
            ret = ret.Replace("\"", "\\\"");
            ret = ret.Replace("\t", "\\t");
            ret = ret.Replace("\n", "\\n");
            ret = ret.Replace("\r", "\\r");
            return ret;
        }

        public virtual void RenderEventAccessExpression(EventAccessExpression eae, StringBuilder sb, int prec)
        {
            if (!(eae.Value is ThisExpression))
            {
                int prec2;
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
            }
            sb.Append(eae.MemberEvent.Name);
        }

        public virtual void RenderFieldAccessExpression(FieldAccessExpression fae, StringBuilder sb, int prec)
        {
            if (!(fae.Value is ThisExpression))
            {
                int prec2;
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
            }
            sb.Append(fae.MemberField.Name);
        }

        public virtual void RenderMethodCallExpression(MethodCallExpression mce, StringBuilder sb, int prec)
        {
            if (!(mce.Value is ThisExpression))
            {
                int prec2;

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
            }
            sb.Append(mce.MemberMethod.Name);
            sb.Append("(");

            List<Expression> args = new List<Expression>();

            //if (mce.Arg0 != null)
            //{
            //    args.Add(mce.Arg0);
            //}
            //if (mce.Arg1 != null)
            //{
            //    args.Add(mce.Arg1);
            //}
            args.AddRange(mce.Arguments);

            int i;
            for (i = 0; i < args.Count; i++)
            {
                RenderExpression(args[i], sb);
                if (i < args.Count - 1)
                {
                    sb.Append(", ");
                }
            }
            sb.Append(")");
        }

        public virtual void RenderPropertyAccessExpression(PropertyAccessExpression pae, StringBuilder sb, int prec)
        {
            if (!(pae.Value is ThisExpression))
            {
                int prec2;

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
            }

            sb.Append(pae.MemberProperty.Name);
        }

        public virtual void RenderTernaryConditionalExpression(TernaryConditionalExpression tce, StringBuilder sb)
        {
            sb.Append("(");
            RenderExpression(tce.Conditional, sb);
            sb.Append(")?(");
            RenderExpression(tce.TrueExpression, sb);
            sb.Append("):(");
            RenderExpression(tce.FalseExpression, sb);
            sb.Append(")");
        }

        public virtual void RenderBinaryOperationExpression(BinaryOperationExpression boe, StringBuilder sb, int prec)
        {
            int prec2;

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

        public virtual void RenderUnaryOperationExpression(UnaryOperationExpression uoe, StringBuilder sb, int prec)
        {
            int prec2;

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

        public virtual void RenderNewExpression(NewExpression newExpression, StringBuilder sb)
        {
            sb.Append("new ");

            Namespace ns = newExpression == null ? null :
                            newExpression.ParentStatement == null ? null :
                            newExpression.ParentStatement.ParentMethod == null ? null :
                            newExpression.ParentStatement.ParentMethod.ParentType == null ? null :
                            newExpression.ParentStatement.ParentMethod.ParentType.ParentNamespace;

            RenderTypeReference(newExpression.Type, ns, sb);
            sb.Append("(");
            bool first = true;
            foreach (Expression arg in newExpression.ConstructorArguments)
            {
                if (first)
                {
                    first = false;
                }
                else
                {
                    sb.Append(", ");
                }

                RenderExpression(arg, sb);
            }
            sb.Append(")");
        }

        public virtual void RenderNewArrayExpression(NewArrayExpression newArrayExpression, StringBuilder sb)
        {
            sb.Append("new ");
            RenderTypeReference(newArrayExpression.ElementType, newArrayExpression.ParentStatement.ParentMethod.ParentType.ParentNamespace, sb);
            sb.Append("[");
            RenderExpression(newArrayExpression.Length, sb);
            sb.Append("]");
        }

        public virtual void RenderArrayElementAccessExpression(ArrayElementAccessExpression arrayElementAccessExpression, StringBuilder sb, int prec)
        {
            int prec2;

            prec2 = GetExpressionPrecedence(arrayElementAccessExpression.Value);
            if (prec > prec2)
            {
                sb.Append("(");
            }
            RenderExpression(arrayElementAccessExpression.Value, sb);
            if (prec > prec2)
            {
                sb.Append(")");
            }
            sb.Append("[");
            RenderExpression(arrayElementAccessExpression.Index, sb);
            sb.Append("]");
        }

        public virtual string RenderStringLiteral(StringLiteralExpression stringLiteralExpression)
        {
            string ret = stringLiteralExpression.Value;
            ret = ret.Replace("\"", "\\\"");
            ret = ret.Replace("\\", "\\\\");
            ret = ret.Replace("\t", "\\t");
            ret = ret.Replace("\n", "\\n");
            ret = ret.Replace("\r", "\\r");
            throw new NotImplementedException();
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
                expression is ValueExpression ||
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
                expression is DecrementExpression ||
                expression is NewExpression ||
                expression is NewArrayExpression ||
                false)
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
