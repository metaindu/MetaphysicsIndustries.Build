
/*****************************************************************************
 *                                                                           *
 *  Verifier.cs                                                              *
 *  1 September 2007                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A class that verifies and/or checks the correctness of a project tree.   *
 *                                                                           *
 *****************************************************************************/



using System;
using System.Collections.Generic;
using System.Diagnostics;



namespace MetaphysicsIndustries.Build
{

    public partial class Verifier
    {
        public Verifier()
        {
        }

        public virtual void VerifyAutomator(Automator automator, VerificationReport report)
        {
            throw new Exception("The method or operation is not implemented.");
        }

        public virtual void VerifyClass(Class cc, VerificationReport report)
        {
            VerifyName(cc.Name, cc, report);

            foreach (Constructor constructor in cc.Constructors)
            {
                VerifyMethod(constructor, report);
            }

            if (cc.StaticConstructor != null)
            {
                VerifyMethod(cc.StaticConstructor, report);
            }

            //if (cc.Destructor != null)
            //{
            //    VerifyMethod(cc.Destructor, report);
            //}

            //foreach (Automator automator in cc.Automators)
            //{
            //    VerifyAutomator(automator, report);
            //}

            foreach (Method method in cc.Methods)
            {
                VerifyMethod(method, report);
            }
        }


        public virtual void VerifyConstructor(Constructor constructor, VerificationReport report)
        {
            if (constructor is StaticConstructor)
            {
                VerifyStaticConstructor(constructor as StaticConstructor, report);
            }
        }


        //public virtual void VerifyDestructor(Destructor destructor, VerificationReport report)
        //{
        //}


        public virtual void VerifyEvent(Event ev, VerificationReport report)
        {
            VerifyName(ev.Name, ev, report);

            if (ev.AddAccessor != null)
            {
                VerifyMethod(ev.AddAccessor, report);
            }
            else
            {
            }

            if (ev.RemoveAccessor != null)
            {
                VerifyMethod(ev.RemoveAccessor, report);
            }
            else
            {
            }

            if (ev.RaiseAccessor != null)
            {
                VerifyMethod(ev.RaiseAccessor, report);
            }
            else
            {
            }

            if ((ev.AddAccessor != null && ev.RemoveAccessor == null) ||
                (ev.AddAccessor == null && ev.RemoveAccessor != null))
            {
                report.Add(new VerificationReportEntry("The event \"" + ev.Name + "\" in \"" + ev.ParentType.Name + "\" has one accessor but not both.", ev));
            }
        }


        public virtual void VerifyEventAccessor(EventAccessor eventAccessor, VerificationReport report)
        {
        }


        public virtual void VerifyField(Field field, VerificationReport report)
        {
            VerifyName(field.Name, field, report);
        }


        public virtual void VerifyGenericTypeParameter(GenericTypeParameter gtp, VerificationReport report)
        {
            VerifyName(gtp.Name, gtp, report);
        }


        public virtual void VerifyInterface(Interface ii, VerificationReport report)
        {
            if (ii.Fields.Count > 0)
            {
                report.Add(new VerificationReportEntry("The interface \"" + ii.Name + "\" has fields", ii));
            }
        }

        public virtual void VerifyVariable(Variable variable, VerificationReport report)
        {
            VerifyName(variable.Name, variable, report);

            if (variable.Type == null)
            {
                report.Add(new VerificationReportEntry("LocalVar lacks a type", variable));
            }

            if (variable is Parameter)
            {
                VerifyParameter(variable as Parameter, report);
            }
            else if (variable is LocalVar)
            {
                VerifyLocalVar(variable as LocalVar, report);
            }
            else
            {
                throw new InvalidOperationException("Unknown kind of Variable: " + variable.ToString());
            }
        }

        public virtual void VerifyLocalVar(LocalVar localVar, VerificationReport report)
        {
            if (localVar.Initialization != null)
            {
                VerifyExpression(localVar.Initialization, report);
            }
        }


        public virtual void VerifyMethod(Method method, VerificationReport report)
        {
            VerifyName(method.Name, method, report);

            foreach (LocalVar localVar in method.LocalVars)
            {
                VerifyVariable(localVar, report);
            }

            foreach (Parameter parameter in method.Parameters)
            {
                VerifyVariable(parameter, report);
            }

            VerifyStatementContainer(method, report);

            if (method is EventAccessor)
            {
                VerifyEventAccessor(method as EventAccessor, report);
            }
            else if (method is PropertyAccessor)
            {
                VerifyPropertyAccessor(method as PropertyAccessor, report);
            }
            else if (method is Constructor)
            {
                VerifyConstructor(method as Constructor, report);
            }
            //else if (method is Destructor)
            //{
            //    VerifyDestructor(method as Destructor, report);
            //}
        }

        public virtual void VerifyMethodCallExpression(MethodCallExpression mce, VerificationReport report)
        {
            if (mce.Value == null)
            {
                report.Add(new VerificationReportEntry("MethodCallExpression lacks a Value", mce));
            }
            else
            {
                VerifyExpression(mce.Value,report);
            }
            if (mce.MemberMethod == null)
            {
                report.Add(new VerificationReportEntry("MethodCallExpression lacks a MemberMethod", mce));
            }
            VerifyExpressionContainer(mce.Arguments, report);
        }

        public virtual void VerifyNewExpression(NewExpression ne, VerificationReport report)
        {
            if (ne == null)
            {
                report.Add(new VerificationReportEntry("NewExpression is null", null));
                return;
            }

            VerifyExpressionContainer(ne.ConstructorArguments, report);

            if (ne.Type == null)
            {
                report.Add(new VerificationReportEntry("NewExpression requires a Type", ne));
            }
        }

        private void VerifyExpressionContainer(IList<Expression> exprs, VerificationReport report)
        {
            int x = 0;
            foreach (Expression expr in exprs)
            {
                if (expr == null)
                {
                    report.Add(new VerificationReportEntry("Expression " + x.ToString() + " is null", exprs));
                }
                else
                {
                    VerifyExpression(expr, report);
                }
                x++;
            }
        }

        public virtual void VerifyName(string name, object parentObject, VerificationReport report)
        {
        }


        public virtual void VerifyNamespace(Namespace ns, VerificationReport report)
        {
            VerifyName(ns.Name, ns, report);

            foreach (Namespace ns2 in ns.Namespaces)
            {
                VerifyNamespace(ns2, report);
            }
            foreach (Type type in ns.Types)
            {
                VerifyType(type, report);
            }
        }


        public virtual void VerifyParameter(Parameter parameter, VerificationReport report)
        {
        }


        public virtual VerificationReport VerifyProject(Project project)
        {
            VerificationReport report = new VerificationReport();

            VerifyNamespace(project, report);
            Debug.WriteLine("!@#$ : Verifier.VerifyProject");
            //author?
            //project name? --> namespace name?
            //description?

            return report;
        }


        public virtual void VerifyProperty(Property prop, VerificationReport report)
        {
            VerifyName(prop.Name, prop, report);

            if (prop.GetAccessor != null)
            {
                VerifyMethod(prop.GetAccessor, report);
            }
            else
            {
            }

            if (prop.SetAccessor != null)
            {
                VerifyMethod(prop.SetAccessor, report);
            }
            else
            {
            }
        }


        public virtual void VerifyPropertyAccessor(PropertyAccessor propertyAccessor, VerificationReport report)
        {
        }


        public virtual void VerifyStatementContainer(IStatementContainer iStatementContainer, VerificationReport report)
        {
            foreach (Statement statement in iStatementContainer.Statements)
            {
                VerifyStatement(statement, report);
            }
        }


        public virtual void VerifyStatementList(StatementList statementList, VerificationReport report)
        {
            VerifyStatementContainer(statementList, report);
        }


        public virtual void VerifyStaticConstructor(StaticConstructor staticConstructor, VerificationReport report)
        {
        }


        public virtual void VerifyType(Type type, VerificationReport report)
        {
            VerifyName(type.Name, type, report);


            foreach (Method method in type.Methods)
            {
                VerifyMethod(method, report);
            }
            foreach (Property prop in type.Properties)
            {
                VerifyProperty(prop, report);
            }
            foreach (Event ev in type.Events)
            {
                VerifyEvent(ev, report);
            }
            foreach (Field field in type.Fields)
            {
                VerifyField(field, report);
            }
            foreach (Type arg in type.GenericTypeArguments)
            {
                //VerifyGenericTypeParameter(arg, report);
            }

            if (type is Class)
            {
                VerifyClass(type as Class, report);
            }
            else if (type is Interface)
            {
                VerifyInterface(type as Interface, report);
            }
            else
            {
                throw new InvalidOperationException("Unknown kind of type: " + type.ToString());
            }
        }


        private void VerifyExpressionExtra(Expression expression, VerificationReport report)
        {
            if (expression is NewExpression)
            {
                VerifyNewExpression(expression as NewExpression, report);
            }
            else if (expression is MethodCallExpression)
            {
                VerifyMethodCallExpression(expression as MethodCallExpression, report);
            }
            else
            {
                throw new InvalidOperationException("Unknown kind of Expression: " + expression.ToString());
            }
        }

        private void VerifyWhileStatementExtra(WhileStatement whileStatement, VerificationReport report)
        {
        }

    }
}


