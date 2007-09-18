//
// MyEditor.treeView1_AfterLabelEdit.cs
//

using System;
//using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using Microsoft.VisualStudio.Shell.Interop;
//using MetaphysicsIndustries.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Resources;

namespace MetaphysicsIndustries.Build.Plugin
{
    /// <summary>
    /// Extension of a RichTextBox
    /// </summary>
    public partial class MyEditor : UserControl//RichTextBox
    {

        void treeView1_AfterLabelEdit(object sender, NodeLabelEditEventArgs e)
        {
            TreeNode tn;
            NodeType nt;

            if (e.Label == null) { return ; }

            tn = e.Node;
            nt = this.CalcNodeType(tn);

            switch (nt)
            {
				case NodeType.Automator:
					//check for invalid automator name here
					MessageBox.Show("Can't edit the name of an Automator.");
					e.CancelEdit = true;
					//(tn.Tag as AutomatorWrapper).Automator.Name = e.Label;
					break;

				case NodeType.BaseClassInheritance:
					//check for invalid baseclassinheritance name here
					MessageBox.Show("Can't edit the name of a BaseClassInheritance.");
					e.CancelEdit = true;
					//(tn.Tag as BaseClassInheritanceWrapper).BaseClassInheritance.Name = e.Label;
					break;

				case NodeType.Class:
					//check for invalid class name here
					(tn.Tag as ClassWrapper).Class.Name = e.Label;

					MetaphysicsIndustries.Build.Class c;

					c = (tn.Tag as ClassWrapper).Class;
					//NodeTags[c.Source].Text = c.Source.Filename;
					//NodeTags[c.Header].Text = c.Header.Filename;
					foreach (MetaphysicsIndustries.Build.Constructor cc in c.Constructors)
					{
						NodeTags[cc].Text = cc.Name;
					}
					if (c.StaticConstructor != null)
					{
						NodeTags[c.StaticConstructor].Text = c.StaticConstructor.Name;
					}
					if (c.Destructor != null)
					{
						NodeTags[c.Destructor].Text = c.Destructor.Name;
					}
					break;

				case NodeType.CodeFile:
					//check for invalid codefile name here
					MessageBox.Show("Can't edit the name of a CodeFile.");
					e.CancelEdit = true;
					//(tn.Tag as CodeFileWrapper).CodeFile.Name = e.Label;
					break;

				case NodeType.CodeRegion:
					//check for invalid coderegion name here
					MessageBox.Show("Can't edit the name of a CodeRegion.");
					e.CancelEdit = true;
					//(tn.Tag as CodeRegionWrapper).CodeRegion.Name = e.Label;
					break;

				case NodeType.Constructor:
					//check for invalid constructor name here
					MessageBox.Show("Can't edit the name of a Constructor.");
					e.CancelEdit = true;
					//(tn.Tag as ConstructorWrapper).Constructor.Name = e.Label;
					break;

				case NodeType.Destructor:
					//check for invalid destructor name here
					MessageBox.Show("Can't edit the name of a Destructor.");
					e.CancelEdit = true;
					//(tn.Tag as DestructorWrapper).Destructor.Name = e.Label;
					break;

				case NodeType.Event:
					//check for invalid event name here
					(tn.Tag as EventWrapper).Event.Name = e.Label;
					break;

				case NodeType.EventAccessor:
					//check for invalid eventaccessor name here
					MessageBox.Show("Can't edit the name of an EventAccessor.");
					e.CancelEdit = true;
					//(tn.Tag as EventAccessorWrapper).EventAccessor.Name = e.Label;
					break;

				case NodeType.Field:
					//check for invalid field name here
					(tn.Tag as FieldWrapper).Field.Name = e.Label;
					break;

				case NodeType.HeaderFile:
					//check for invalid headerfile name here
					MessageBox.Show("Can't edit the name of a HeaderFile.");
					e.CancelEdit = true;
					//(tn.Tag as HeaderFileWrapper).HeaderFile.Name = e.Label;
					break;

				case NodeType.HeaderInclude:
					//check for invalid headerinclude name here
					MessageBox.Show("Can't edit the name of a HeaderInclude.");
					e.CancelEdit = true;
					//(tn.Tag as HeaderIncludeWrapper).HeaderInclude.Name = e.Label;
					break;

				case NodeType.Type:
					//check for invalid type name here
					(tn.Tag as TypeWrapper).Type.Name = e.Label;
					break;

				case NodeType.Interface:
					//check for invalid interface name here
					(tn.Tag as InterfaceWrapper).Interface.Name = e.Label;

					MetaphysicsIndustries.Build.Interface   i;
					i = (tn.Tag as InterfaceWrapper).Interface;

					//NodeTags[i.Header].Text = i.Header.Filename;
					break;

				case NodeType.InterfaceInheritance:
					//check for invalid interfaceinheritance name here
					MessageBox.Show("Can't edit the name of an InterfaceInheritance.");
					e.CancelEdit = true;
					//(tn.Tag as InterfaceInheritanceWrapper).InterfaceInheritance.Name = e.Label;
					break;

				case NodeType.Interlinking:
					//check for invalid interlinking name here
					MessageBox.Show("Can't edit the name of an Interlinking.");
					e.CancelEdit = true;
					//(tn.Tag as InterlinkingWrapper).Interlinking.Name = e.Label;
					break;

				case NodeType.Interrelation:
					//check for invalid interrelation name here
					MessageBox.Show("Can't edit the name of an Interrelation.");
					e.CancelEdit = true;
					//(tn.Tag as InterrelationWrapper).Interrelation.Name = e.Label;
					break;

				case NodeType.Method:
					//check for invalid method name here
					(tn.Tag as MethodWrapper).Method.Name = e.Label;
					break;

				case NodeType.Namespace:

					if ((tn.Tag as NamespaceWrapper).Namespace.ParentNamespace == null)
					{
						MessageBox.Show("Can't edit the name of the global namespace.");
						e.CancelEdit = true;
						break;
					}

					//check for invalid namespace name here
					(tn.Tag as NamespaceWrapper).Namespace.Name = e.Label;
					break;

				case NodeType.LocalVar:
					//check for invalid localvar name here
					(tn.Tag as LocalVarWrapper).LocalVar.Name = e.Label;
					break;

				case NodeType.Parameter:
					//check for invalid parameter name here
					(tn.Tag as ParameterWrapper).Parameter.Name = e.Label;
					break;

				case NodeType.Project:
					//check for invalid project name here
					MessageBox.Show("Can't edit the name of a Project.");
					e.CancelEdit = true;
					//(tn.Tag as ProjectWrapper).Project.Name = e.Label;
					break;

				case NodeType.Property:
					//check for invalid property name here
					(tn.Tag as PropertyWrapper).Property.Name = e.Label;
					break;

				case NodeType.PropertyAccessor:
					//check for invalid propertyaccessor name here
					MessageBox.Show("Can't edit the name of a PropertyAccessor.");
					e.CancelEdit = true;
					//(tn.Tag as PropertyAccessorWrapper).PropertyAccessor.Name = e.Label;
					break;

				case NodeType.SourceFile:
					//check for invalid sourcefile name here
					MessageBox.Show("Can't edit the name of a SourceFile.");
					e.CancelEdit = true;
					//(tn.Tag as SourceFileWrapper).SourceFile.Name = e.Label;
					break;

				case NodeType.Statement:
					//check for invalid statement name here
					MessageBox.Show("Can't edit the name of a Statement.");
					e.CancelEdit = true;
					//(tn.Tag as StatementWrapper).Statement.Name = e.Label;
					break;

				case NodeType.StaticConstructor:
					//check for invalid staticconstructor name here
					MessageBox.Show("Can't edit the name of a StaticConstructor.");
					e.CancelEdit = true;
					//(tn.Tag as StaticConstructorWrapper).StaticConstructor.Name = e.Label;
					break;

				case NodeType.DoWhileStatement:
					//check for invalid dowhilestatement name here
					MessageBox.Show("Can't edit the name of a DoWhileStatement.");
					e.CancelEdit = true;
					//(tn.Tag as DoWhileStatementWrapper).DoWhileStatement.Name = e.Label;
					break;

				case NodeType.ExpressionStatement:
					//check for invalid expressionstatement name here
					MessageBox.Show("Can't edit the name of an ExpressionStatement.");
					e.CancelEdit = true;
					//(tn.Tag as ExpressionStatementWrapper).ExpressionStatement.Name = e.Label;
					break;

				case NodeType.ForeachStatement:
					//check for invalid foreachstatement name here
					MessageBox.Show("Can't edit the name of a ForeachStatement.");
					e.CancelEdit = true;
					//(tn.Tag as ForeachStatementWrapper).ForeachStatement.Name = e.Label;
					break;

				case NodeType.ForStatement:
					//check for invalid forstatement name here
					MessageBox.Show("Can't edit the name of a ForStatement.");
					e.CancelEdit = true;
					//(tn.Tag as ForStatementWrapper).ForStatement.Name = e.Label;
					break;

				case NodeType.IfStatement:
					//check for invalid ifstatement name here
					MessageBox.Show("Can't edit the name of an IfStatement.");
					e.CancelEdit = true;
					//(tn.Tag as IfStatementWrapper).IfStatement.Name = e.Label;
					break;

				case NodeType.NopStatement:
					//check for invalid nopstatement name here
					MessageBox.Show("Can't edit the name of a NopStatement.");
					e.CancelEdit = true;
					//(tn.Tag as NopStatementWrapper).NopStatement.Name = e.Label;
					break;

				case NodeType.WhileStatement:
					//check for invalid whilestatement name here
					MessageBox.Show("Can't edit the name of a WhileStatement.");
					e.CancelEdit = true;
					//(tn.Tag as WhileStatementWrapper).WhileStatement.Name = e.Label;
					break;

				case NodeType.StatementList:
					//check for invalid statementlist name here
					MessageBox.Show("Can't edit the name of a StatementList.");
					e.CancelEdit = true;
					//(tn.Tag as StatementListWrapper).StatementList.Name = e.Label;
					break;

				case NodeType.ReturnStatement:
					//check for invalid returnstatement name here
					MessageBox.Show("Can't edit the name of a ReturnStatement.");
					e.CancelEdit = true;
					//(tn.Tag as ReturnStatementWrapper).ReturnStatement.Name = e.Label;
					break;

				case NodeType.ArrayElementAccessExpression:
					//check for invalid arrayelementaccessexpression name here
					MessageBox.Show("Can't edit the name of an ArrayElementAccessExpression.");
					e.CancelEdit = true;
					//(tn.Tag as ArrayElementAccessExpressionWrapper).ArrayElementAccessExpression.Name = e.Label;
					break;

				case NodeType.BooleanLiteralExpression:
					//check for invalid booleanliteralexpression name here
					MessageBox.Show("Can't edit the name of a BooleanLiteralExpression.");
					e.CancelEdit = true;
					//(tn.Tag as BooleanLiteralExpressionWrapper).BooleanLiteralExpression.Name = e.Label;
					break;

				case NodeType.CharLiteralExpression:
					//check for invalid charliteralexpression name here
					MessageBox.Show("Can't edit the name of a CharLiteralExpression.");
					e.CancelEdit = true;
					//(tn.Tag as CharLiteralExpressionWrapper).CharLiteralExpression.Name = e.Label;
					break;

				case NodeType.DoubleLiteralExpression:
					//check for invalid doubleliteralexpression name here
					MessageBox.Show("Can't edit the name of a DoubleLiteralExpression.");
					e.CancelEdit = true;
					//(tn.Tag as DoubleLiteralExpressionWrapper).DoubleLiteralExpression.Name = e.Label;
					break;

				case NodeType.EventAccessExpression:
					//check for invalid eventaccessexpression name here
					MessageBox.Show("Can't edit the name of an EventAccessExpression.");
					e.CancelEdit = true;
					//(tn.Tag as EventAccessExpressionWrapper).EventAccessExpression.Name = e.Label;
					break;

				case NodeType.FieldAccessExpression:
					//check for invalid fieldaccessexpression name here
					MessageBox.Show("Can't edit the name of a FieldAccessExpression.");
					e.CancelEdit = true;
					//(tn.Tag as FieldAccessExpressionWrapper).FieldAccessExpression.Name = e.Label;
					break;

				case NodeType.IntegerLiteralExpression:
					//check for invalid integerliteralexpression name here
					MessageBox.Show("Can't edit the name of an IntegerLiteralExpression.");
					e.CancelEdit = true;
					//(tn.Tag as IntegerLiteralExpressionWrapper).IntegerLiteralExpression.Name = e.Label;
					break;

				case NodeType.MethodCallExpression:
					//check for invalid methodcallexpression name here
					MessageBox.Show("Can't edit the name of a MethodCallExpression.");
					e.CancelEdit = true;
					//(tn.Tag as MethodCallExpressionWrapper).MethodCallExpression.Name = e.Label;
					break;

				case NodeType.LocalVarAccessExpression:
					//check for invalid localvaraccessexpression name here
					MessageBox.Show("Can't edit the name of a LocalVarAccessExpression.");
					e.CancelEdit = true;
					//(tn.Tag as LocalVarAccessExpressionWrapper).LocalVarAccessExpression.Name = e.Label;
					break;

				case NodeType.ParameterAccessExpression:
					//check for invalid parameteraccessexpression name here
					MessageBox.Show("Can't edit the name of a ParameterAccessExpression.");
					e.CancelEdit = true;
					//(tn.Tag as ParameterAccessExpressionWrapper).ParameterAccessExpression.Name = e.Label;
					break;

				case NodeType.PropertyAccessExpression:
					//check for invalid propertyaccessexpression name here
					MessageBox.Show("Can't edit the name of a PropertyAccessExpression.");
					e.CancelEdit = true;
					//(tn.Tag as PropertyAccessExpressionWrapper).PropertyAccessExpression.Name = e.Label;
					break;

				case NodeType.SingleLiteralExpression:
					//check for invalid singleliteralexpression name here
					MessageBox.Show("Can't edit the name of a SingleLiteralExpression.");
					e.CancelEdit = true;
					//(tn.Tag as SingleLiteralExpressionWrapper).SingleLiteralExpression.Name = e.Label;
					break;

				case NodeType.StringLiteralExpression:
					//check for invalid stringliteralexpression name here
					MessageBox.Show("Can't edit the name of a StringLiteralExpression.");
					e.CancelEdit = true;
					//(tn.Tag as StringLiteralExpressionWrapper).StringLiteralExpression.Name = e.Label;
					break;

				case NodeType.TernaryConditionalExpression:
					//check for invalid ternaryconditionalexpression name here
					MessageBox.Show("Can't edit the name of a TernaryConditionalExpression.");
					e.CancelEdit = true;
					//(tn.Tag as TernaryConditionalExpressionWrapper).TernaryConditionalExpression.Name = e.Label;
					break;

				case NodeType.ThisExpression:
					//check for invalid thisexpression name here
					MessageBox.Show("Can't edit the name of a ThisExpression.");
					e.CancelEdit = true;
					//(tn.Tag as ThisExpressionWrapper).ThisExpression.Name = e.Label;
					break;

				case NodeType.BinaryOperationExpression:
					//check for invalid binaryoperationexpression name here
					MessageBox.Show("Can't edit the name of a BinaryOperationExpression.");
					e.CancelEdit = true;
					//(tn.Tag as BinaryOperationExpressionWrapper).BinaryOperationExpression.Name = e.Label;
					break;

				case NodeType.UnaryOperationExpression:
					//check for invalid unaryoperationexpression name here
					MessageBox.Show("Can't edit the name of an UnaryOperationExpression.");
					e.CancelEdit = true;
					//(tn.Tag as UnaryOperationExpressionWrapper).UnaryOperationExpression.Name = e.Label;
					break;

				case NodeType.NullExpression:
					//check for invalid nullexpression name here
					MessageBox.Show("Can't edit the name of a NullExpression.");
					e.CancelEdit = true;
					//(tn.Tag as NullExpressionWrapper).NullExpression.Name = e.Label;
					break;

				case NodeType.AdditionAssignmentExpression:
					//check for invalid additionassignmentexpression name here
					MessageBox.Show("Can't edit the name of an AdditionAssignmentExpression.");
					e.CancelEdit = true;
					//(tn.Tag as AdditionAssignmentExpressionWrapper).AdditionAssignmentExpression.Name = e.Label;
					break;

				case NodeType.AdditionExpression:
					//check for invalid additionexpression name here
					MessageBox.Show("Can't edit the name of an AdditionExpression.");
					e.CancelEdit = true;
					//(tn.Tag as AdditionExpressionWrapper).AdditionExpression.Name = e.Label;
					break;

				case NodeType.AssignmentExpression:
					//check for invalid assignmentexpression name here
					MessageBox.Show("Can't edit the name of an AssignmentExpression.");
					e.CancelEdit = true;
					//(tn.Tag as AssignmentExpressionWrapper).AssignmentExpression.Name = e.Label;
					break;

				case NodeType.BitshiftLeftAssignmentExpression:
					//check for invalid bitshiftleftassignmentexpression name here
					MessageBox.Show("Can't edit the name of a BitshiftLeftAssignmentExpression.");
					e.CancelEdit = true;
					//(tn.Tag as BitshiftLeftAssignmentExpressionWrapper).BitshiftLeftAssignmentExpression.Name = e.Label;
					break;

				case NodeType.BitshiftLeftExpression:
					//check for invalid bitshiftleftexpression name here
					MessageBox.Show("Can't edit the name of a BitshiftLeftExpression.");
					e.CancelEdit = true;
					//(tn.Tag as BitshiftLeftExpressionWrapper).BitshiftLeftExpression.Name = e.Label;
					break;

				case NodeType.BitshiftRightAssignmentExpression:
					//check for invalid bitshiftrightassignmentexpression name here
					MessageBox.Show("Can't edit the name of a BitshiftRightAssignmentExpression.");
					e.CancelEdit = true;
					//(tn.Tag as BitshiftRightAssignmentExpressionWrapper).BitshiftRightAssignmentExpression.Name = e.Label;
					break;

				case NodeType.BitshiftRightExpression:
					//check for invalid bitshiftrightexpression name here
					MessageBox.Show("Can't edit the name of a BitshiftRightExpression.");
					e.CancelEdit = true;
					//(tn.Tag as BitshiftRightExpressionWrapper).BitshiftRightExpression.Name = e.Label;
					break;

				case NodeType.BitwiseAndAssignmentExpression:
					//check for invalid bitwiseandassignmentexpression name here
					MessageBox.Show("Can't edit the name of a BitwiseAndAssignmentExpression.");
					e.CancelEdit = true;
					//(tn.Tag as BitwiseAndAssignmentExpressionWrapper).BitwiseAndAssignmentExpression.Name = e.Label;
					break;

				case NodeType.BitwiseAndExpression:
					//check for invalid bitwiseandexpression name here
					MessageBox.Show("Can't edit the name of a BitwiseAndExpression.");
					e.CancelEdit = true;
					//(tn.Tag as BitwiseAndExpressionWrapper).BitwiseAndExpression.Name = e.Label;
					break;

				case NodeType.BitwiseOrAssignmentExpression:
					//check for invalid bitwiseorassignmentexpression name here
					MessageBox.Show("Can't edit the name of a BitwiseOrAssignmentExpression.");
					e.CancelEdit = true;
					//(tn.Tag as BitwiseOrAssignmentExpressionWrapper).BitwiseOrAssignmentExpression.Name = e.Label;
					break;

				case NodeType.BitwiseOrExpression:
					//check for invalid bitwiseorexpression name here
					MessageBox.Show("Can't edit the name of a BitwiseOrExpression.");
					e.CancelEdit = true;
					//(tn.Tag as BitwiseOrExpressionWrapper).BitwiseOrExpression.Name = e.Label;
					break;

				case NodeType.BitwiseXorAssignmentExpression:
					//check for invalid bitwisexorassignmentexpression name here
					MessageBox.Show("Can't edit the name of a BitwiseXorAssignmentExpression.");
					e.CancelEdit = true;
					//(tn.Tag as BitwiseXorAssignmentExpressionWrapper).BitwiseXorAssignmentExpression.Name = e.Label;
					break;

				case NodeType.BitwiseXorExpression:
					//check for invalid bitwisexorexpression name here
					MessageBox.Show("Can't edit the name of a BitwiseXorExpression.");
					e.CancelEdit = true;
					//(tn.Tag as BitwiseXorExpressionWrapper).BitwiseXorExpression.Name = e.Label;
					break;

				case NodeType.DivisionAssignmentExpression:
					//check for invalid divisionassignmentexpression name here
					MessageBox.Show("Can't edit the name of a DivisionAssignmentExpression.");
					e.CancelEdit = true;
					//(tn.Tag as DivisionAssignmentExpressionWrapper).DivisionAssignmentExpression.Name = e.Label;
					break;

				case NodeType.DivisionExpression:
					//check for invalid divisionexpression name here
					MessageBox.Show("Can't edit the name of a DivisionExpression.");
					e.CancelEdit = true;
					//(tn.Tag as DivisionExpressionWrapper).DivisionExpression.Name = e.Label;
					break;

				case NodeType.EqualExpression:
					//check for invalid equalexpression name here
					MessageBox.Show("Can't edit the name of an EqualExpression.");
					e.CancelEdit = true;
					//(tn.Tag as EqualExpressionWrapper).EqualExpression.Name = e.Label;
					break;

				case NodeType.GreaterOrEqualExpression:
					//check for invalid greaterorequalexpression name here
					MessageBox.Show("Can't edit the name of a GreaterOrEqualExpression.");
					e.CancelEdit = true;
					//(tn.Tag as GreaterOrEqualExpressionWrapper).GreaterOrEqualExpression.Name = e.Label;
					break;

				case NodeType.GreaterThanExpression:
					//check for invalid greaterthanexpression name here
					MessageBox.Show("Can't edit the name of a GreaterThanExpression.");
					e.CancelEdit = true;
					//(tn.Tag as GreaterThanExpressionWrapper).GreaterThanExpression.Name = e.Label;
					break;

				case NodeType.LessOrEqualExpression:
					//check for invalid lessorequalexpression name here
					MessageBox.Show("Can't edit the name of a LessOrEqualExpression.");
					e.CancelEdit = true;
					//(tn.Tag as LessOrEqualExpressionWrapper).LessOrEqualExpression.Name = e.Label;
					break;

				case NodeType.LessThanExpression:
					//check for invalid lessthanexpression name here
					MessageBox.Show("Can't edit the name of a LessThanExpression.");
					e.CancelEdit = true;
					//(tn.Tag as LessThanExpressionWrapper).LessThanExpression.Name = e.Label;
					break;

				case NodeType.LogicalAndExpression:
					//check for invalid logicalandexpression name here
					MessageBox.Show("Can't edit the name of a LogicalAndExpression.");
					e.CancelEdit = true;
					//(tn.Tag as LogicalAndExpressionWrapper).LogicalAndExpression.Name = e.Label;
					break;

				case NodeType.LogicalOrExpression:
					//check for invalid logicalorexpression name here
					MessageBox.Show("Can't edit the name of a LogicalOrExpression.");
					e.CancelEdit = true;
					//(tn.Tag as LogicalOrExpressionWrapper).LogicalOrExpression.Name = e.Label;
					break;

				case NodeType.ModAssignmentExpression:
					//check for invalid modassignmentexpression name here
					MessageBox.Show("Can't edit the name of a ModAssignmentExpression.");
					e.CancelEdit = true;
					//(tn.Tag as ModAssignmentExpressionWrapper).ModAssignmentExpression.Name = e.Label;
					break;

				case NodeType.ModExpression:
					//check for invalid modexpression name here
					MessageBox.Show("Can't edit the name of a ModExpression.");
					e.CancelEdit = true;
					//(tn.Tag as ModExpressionWrapper).ModExpression.Name = e.Label;
					break;

				case NodeType.MultiplicationAssignmentExpression:
					//check for invalid multiplicationassignmentexpression name here
					MessageBox.Show("Can't edit the name of a MultiplicationAssignmentExpression.");
					e.CancelEdit = true;
					//(tn.Tag as MultiplicationAssignmentExpressionWrapper).MultiplicationAssignmentExpression.Name = e.Label;
					break;

				case NodeType.MultiplicationExpression:
					//check for invalid multiplicationexpression name here
					MessageBox.Show("Can't edit the name of a MultiplicationExpression.");
					e.CancelEdit = true;
					//(tn.Tag as MultiplicationExpressionWrapper).MultiplicationExpression.Name = e.Label;
					break;

				case NodeType.NotEqualExpression:
					//check for invalid notequalexpression name here
					MessageBox.Show("Can't edit the name of a NotEqualExpression.");
					e.CancelEdit = true;
					//(tn.Tag as NotEqualExpressionWrapper).NotEqualExpression.Name = e.Label;
					break;

				case NodeType.SubtractionAssignmentExpression:
					//check for invalid subtractionassignmentexpression name here
					MessageBox.Show("Can't edit the name of a SubtractionAssignmentExpression.");
					e.CancelEdit = true;
					//(tn.Tag as SubtractionAssignmentExpressionWrapper).SubtractionAssignmentExpression.Name = e.Label;
					break;

				case NodeType.SubtractionExpression:
					//check for invalid subtractionexpression name here
					MessageBox.Show("Can't edit the name of a SubtractionExpression.");
					e.CancelEdit = true;
					//(tn.Tag as SubtractionExpressionWrapper).SubtractionExpression.Name = e.Label;
					break;

				case NodeType.BitwiseNotExpression:
					//check for invalid bitwisenotexpression name here
					MessageBox.Show("Can't edit the name of a BitwiseNotExpression.");
					e.CancelEdit = true;
					//(tn.Tag as BitwiseNotExpressionWrapper).BitwiseNotExpression.Name = e.Label;
					break;

				case NodeType.LogicalNotExpression:
					//check for invalid logicalnotexpression name here
					MessageBox.Show("Can't edit the name of a LogicalNotExpression.");
					e.CancelEdit = true;
					//(tn.Tag as LogicalNotExpressionWrapper).LogicalNotExpression.Name = e.Label;
					break;

				case NodeType.TypeOfExpression:
					//check for invalid typeofexpression name here
					MessageBox.Show("Can't edit the name of a TypeOfExpression.");
					e.CancelEdit = true;
					//(tn.Tag as TypeOfExpressionWrapper).TypeOfExpression.Name = e.Label;
					break;

				default:
					Debug.Fail("Unknown node type.");
					break;

            }

            if (!e.CancelEdit)
            {
                IVsUIShell sh;
                sh = (this.Parent as EditorPane).GetVsService(typeof(SVsUIShell)) as IVsUIShell;
                sh.RefreshPropertyBrowser(0);
            }
        }
    }
}


