using System;
using System.Collections.Generic;
using System.Text;
using System.CodeDom;

namespace MetaphysicsIndustries.Build
{
    public static class CodeDomConverter
    {
        public static Project ConvertCodeCompileUnit(CodeCompileUnit compileUnit)
        {
            Project proj = new Project();

            foreach (CodeNamespace ns in compileUnit.Namespaces)
            {
                proj.GlobalNamespace.Namespaces.Add(ConvertNamespace(ns));
            }

            return proj;
        }

        public static Namespace ConvertNamespace(CodeNamespace codeNamespace)
        {
            Namespace ns = new Namespace();

            ns.Name = codeNamespace.Name;

            foreach (CodeTypeDeclaration type in codeNamespace.Types)
            {
                ns.Types.Add(ConvertCodeTypeDeclaration(type));
            }

            return ns;
        }

        public static Type ConvertCodeTypeDeclaration(CodeTypeDeclaration codeType)
        {
            Type type;

            if (codeType.IsClass)
            {
                type = new Class();
            }
            else if (codeType.IsInterface)
            {
                type = new Interface();
            }
            else if (codeType.IsStruct)
            {
                type = new ValueType();
            }
            else if (codeType.IsEnum)
            {
                type = new EnumType();
            }
            else
            {
                throw new InvalidOperationException();
            }

            type.Name = codeType.Name;

            foreach (CodeTypeReference typeRef in codeType.BaseTypes)
            {
                //if (typeRef.
            }
            foreach (CodeTypeMember member in codeType.Members)
            {
                if (member is CodeMemberMethod)
                {
                    if (member is CodeConstructor)
                    {
                        type.Constructors.Add(ConvertCodeConstructor((CodeConstructor)member));
                    }
                    else if (member is CodeTypeConstructor)
                    {
                        type.StaticConstructor = ConvertCodeTypeConstructor((CodeTypeConstructor)member);
                    }
                    else
                    {
                        type.Methods.Add(ConvertCodeMemberMethod((CodeMemberMethod)member));
                    }
                }
                else if (member is CodeMemberProperty)
                {
                    type.Properties.Add(ConvertCodeMemberProperty((CodeMemberProperty)member));
                }
                else if (member is CodeMemberEvent)
                {
                    type.Events.Add(ConvertCodeMemberEvent((CodeMemberEvent)member));
                }
                else if (member is CodeMemberField)
                {
                    type.Fields.Add(ConvertCodeMemberField((CodeMemberField)member));
                }
                else
                {
                    throw new InvalidOperationException();
                }
            }
            //type parameters

            return type;
        }

        public static Event ConvertCodeMemberEvent(CodeMemberEvent codeMemberEvent)
        {
            Event ev = new Event();
            ev.Name = codeMemberEvent.Name;
            //implementation types?
            //private implementation type?
            //codeMemberEvent.Type
            throw new NotImplementedException();
            return ev;
        }

        public static Property ConvertCodeMemberProperty(CodeMemberProperty codeMemberProperty)
        {
            Property prop = new Property();

            prop.Name = codeMemberProperty.Name;

            if (codeMemberProperty.HasGet)
            {
                PropertyAccessor acc = new PropertyAccessor();
                prop.GetAccessor = acc;
                foreach (CodeStatement stmt in codeMemberProperty.GetStatements)
                {
                    acc.Statements.Add(ConvertStatement(stmt));
                }
            }
            if (codeMemberProperty.HasSet)
            {
                PropertyAccessor acc = new PropertyAccessor();
                prop.SetAccessor = acc;
                foreach (CodeStatement stmt in codeMemberProperty.SetStatements)
                {
                    acc.Statements.Add(ConvertStatement(stmt));
                }
            }
            //implementation types?
            //parameters
            //private implementation type?
            //type
            throw new NotImplementedException();
        }

        public static Method ConvertCodeMemberMethod(CodeMemberMethod codeMemberMethod)
        {
            Method method = new Method();
            ConvertCodeMemberMethodBase(codeMemberMethod, method);
            return method;
        }

        private static void ConvertCodeMemberMethodBase(CodeMemberMethod codeMemberMethod, Method method)
        {
            method.Name = codeMemberMethod.Name;
            //parameters
            foreach (CodeParameterDeclarationExpression param in codeMemberMethod.Parameters)
            {
                method.Parameters.Add(ConvertCodeParameter(param));
            }
            //return type
            //statements
            foreach (CodeStatement stmt in codeMemberMethod.Statements)
            {
                method.Statements.Add(ConvertStatement(stmt));
            }
            //type parameters
            throw new NotImplementedException();
        }

        private static Parameter ConvertCodeParameter(CodeParameterDeclarationExpression codeParam)
        {
            Parameter param = new Parameter();
            //direction
            //name
            param.Name = codeParam.Name;
            //type
            throw new NotImplementedException();
            return param;
        }

        public static StaticConstructor ConvertCodeTypeConstructor(CodeTypeConstructor codeTypeConstructor)
        {
            StaticConstructor sc = new StaticConstructor();
            ConvertCodeMemberMethodBase(codeTypeConstructor, sc);
            return sc;
        }

        public static Constructor ConvertCodeConstructor(CodeConstructor codeConstructor)
        {
            Constructor cons = new Constructor();
            ConvertCodeMemberMethodBase(codeConstructor, cons);
            //base constructor args
            //chained constructor args
            throw new NotImplementedException();
            return cons;
        }

        public static Field ConvertCodeMemberField(CodeMemberField codeMemberField)
        {
            Field field = new Field();
            field.Name = codeMemberField.Name;
            //field.FieldType = 
            throw new Exception("The method or operation is not implemented.");
            return field;
        }

        public static Statement ConvertStatement(CodeStatement statement)
        {
            throw new NotImplementedException();
        }

        public static Expression ConvertExpression(CodeExpression expr)
        {
            throw new NotImplementedException();
        }
    }
}
