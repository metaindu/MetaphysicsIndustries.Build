
/*****************************************************************************
 *                                                                           *
 *  Decompiler.StatementConversion.Generated.cs                              *
 *  21 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  DateGenerated: 22 December 2009                                          *
 *                                                                           *
 *   This file contains code used to convert individual IlStatements into    *
 *   complexes of Statements and Expressions during the decompilation        *
 *   process. This file is generated from a csx script.                      *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public partial class Decompiler
    {
        private static Expression ExpressionFromIlStatementEx(IlStatement ilst, Expression[] stackItems)
        {
            if (ilst is AddIlStatement)
            {
                AdditionExpression additionExpression1 = new AdditionExpression();
                {
                    additionExpression1.LeftOperand = stackItems[0];
                    additionExpression1.RightOperand = stackItems[1];
                }
                return additionExpression1;
            }
            else if (ilst is AddOverflowIlStatement)
            {
                AdditionExpression additionExpression1 = new AdditionExpression();
                {
                    additionExpression1.LeftOperand = stackItems[0];
                    additionExpression1.RightOperand = stackItems[1];
                }
                return additionExpression1;
            }
            else if (ilst is AddOverflowUnsignedIlStatement)
            {
                AdditionExpression additionExpression1 = new AdditionExpression();
                {
                    additionExpression1.LeftOperand = stackItems[0];
                    additionExpression1.RightOperand = stackItems[1];
                }
                return additionExpression1;
            }
            else if (ilst is AndIlStatement)
            {
                BitwiseAndExpression bitwiseAndExpression1 = new BitwiseAndExpression();
                {
                    bitwiseAndExpression1.LeftOperand = stackItems[0];
                    bitwiseAndExpression1.RightOperand = stackItems[1];
                }
                return bitwiseAndExpression1;
            }
            else if (ilst is CompareEqualIlStatement)
            {
                EqualExpression equalExpression1 = new EqualExpression();
                {
                    equalExpression1.LeftOperand = stackItems[0];
                    equalExpression1.RightOperand = stackItems[1];
                }
                return equalExpression1;
            }
            else if (ilst is CompareGreaterIlStatement)
            {
                GreaterThanExpression greaterThanExpression1 = new GreaterThanExpression();
                {
                    greaterThanExpression1.LeftOperand = stackItems[0];
                    greaterThanExpression1.RightOperand = stackItems[1];
                }
                return greaterThanExpression1;
            }
            else if (ilst is CompareGreaterUnsignedIlStatement)
            {
                GreaterThanExpression greaterThanExpression1 = new GreaterThanExpression();
                {
                    greaterThanExpression1.LeftOperand = stackItems[0];
                    greaterThanExpression1.RightOperand = stackItems[1];
                }
                return greaterThanExpression1;
            }
            else if (ilst is CompareLessIlStatement)
            {
                LessThanExpression lessThanExpression1 = new LessThanExpression();
                {
                    lessThanExpression1.LeftOperand = stackItems[0];
                    lessThanExpression1.RightOperand = stackItems[1];
                }
                return lessThanExpression1;
            }
            else if (ilst is CompareLessUnsignedIlStatement)
            {
                LessThanExpression lessThanExpression1 = new LessThanExpression();
                {
                    lessThanExpression1.LeftOperand = stackItems[0];
                    lessThanExpression1.RightOperand = stackItems[1];
                }
                return lessThanExpression1;
            }
            else if (ilst is DivIlStatement)
            {
                DivisionExpression divisionExpression1 = new DivisionExpression();
                {
                    divisionExpression1.LeftOperand = stackItems[0];
                    divisionExpression1.RightOperand = stackItems[1];
                }
                return divisionExpression1;
            }
            else if (ilst is DivUnsignedIlStatement)
            {
                DivisionExpression divisionExpression1 = new DivisionExpression();
                {
                    divisionExpression1.LeftOperand = stackItems[0];
                    divisionExpression1.RightOperand = stackItems[1];
                }
                return divisionExpression1;
            }
            else if (ilst is LoadIntNumericConstantIlStatement)
            {
                IntegerLiteralExpression integerLiteralExpression1 = new IntegerLiteralExpression();
                {
                    integerLiteralExpression1.Value = (ilst as LoadIntNumericConstantIlStatement).Value;
                }
                return integerLiteralExpression1;
            }
            else if (ilst is LoadFloat32NumericConstantIlStatement)
            {
                SingleLiteralExpression singleLiteralExpression1 = new SingleLiteralExpression();
                {
                    singleLiteralExpression1.Value = (ilst as LoadFloat32NumericConstantIlStatement).Value;
                }
                return singleLiteralExpression1;
            }
            else if (ilst is LoadFloat64NumericConstantIlStatement)
            {
                DoubleLiteralExpression doubleLiteralExpression1 = new DoubleLiteralExpression();
                {
                    doubleLiteralExpression1.Value = (ilst as LoadFloat64NumericConstantIlStatement).Value;
                }
                return doubleLiteralExpression1;
            }
            else if (ilst is LoadLocalVarIlStatement)
            {
                LocalVarAccessExpression localVarAccessExpression1 = new LocalVarAccessExpression();
                {
                    localVarAccessExpression1.Variable = (ilst as LoadLocalVarIlStatement).LocalVar;
                }
                return localVarAccessExpression1;
            }
            else if (ilst is LoadNullIlStatement)
            {
                NullExpression nullExpression1 = new NullExpression();
                return nullExpression1;
            }
            else if (ilst is MulIlStatement)
            {
                MultiplicationExpression multiplicationExpression1 = new MultiplicationExpression();
                {
                    multiplicationExpression1.LeftOperand = stackItems[0];
                    multiplicationExpression1.RightOperand = stackItems[1];
                }
                return multiplicationExpression1;
            }
            else if (ilst is MulOverflowIlStatement)
            {
                MultiplicationExpression multiplicationExpression1 = new MultiplicationExpression();
                {
                    multiplicationExpression1.LeftOperand = stackItems[0];
                    multiplicationExpression1.RightOperand = stackItems[1];
                }
                return multiplicationExpression1;
            }
            else if (ilst is MulOverflowUnsignedIlStatement)
            {
                MultiplicationExpression multiplicationExpression1 = new MultiplicationExpression();
                {
                    multiplicationExpression1.LeftOperand = stackItems[0];
                    multiplicationExpression1.RightOperand = stackItems[1];
                }
                return multiplicationExpression1;
            }
            else if (ilst is NotIlStatement)
            {
                BitwiseNotExpression bitwiseNotExpression1 = new BitwiseNotExpression();
                {
                    bitwiseNotExpression1.Operand = stackItems[0];
                }
                return bitwiseNotExpression1;
            }
            else if (ilst is OrIlStatement)
            {
                BitwiseOrExpression bitwiseOrExpression1 = new BitwiseOrExpression();
                {
                    bitwiseOrExpression1.LeftOperand = stackItems[0];
                    bitwiseOrExpression1.RightOperand = stackItems[1];
                }
                return bitwiseOrExpression1;
            }
            else if (ilst is RemIlStatement)
            {
                ModExpression modExpression1 = new ModExpression();
                {
                    modExpression1.LeftOperand = stackItems[0];
                    modExpression1.RightOperand = stackItems[1];
                }
                return modExpression1;
            }
            else if (ilst is RemUnsignedIlStatement)
            {
                ModExpression modExpression1 = new ModExpression();
                {
                    modExpression1.LeftOperand = stackItems[0];
                    modExpression1.RightOperand = stackItems[1];
                }
                return modExpression1;
            }
            else if (ilst is ShiftLeftIlStatement)
            {
                BitshiftLeftExpression bitshiftLeftExpression1 = new BitshiftLeftExpression();
                {
                    bitshiftLeftExpression1.LeftOperand = stackItems[0];
                    bitshiftLeftExpression1.RightOperand = stackItems[1];
                }
                return bitshiftLeftExpression1;
            }
            else if (ilst is ShiftRightIlStatement)
            {
                BitshiftRightExpression bitshiftRightExpression1 = new BitshiftRightExpression();
                {
                    bitshiftRightExpression1.LeftOperand = stackItems[0];
                    bitshiftRightExpression1.RightOperand = stackItems[1];
                }
                return bitshiftRightExpression1;
            }
            else if (ilst is StoreArgumentIlStatement)
            {
                AssignmentExpression assignmentExpression1 = new AssignmentExpression();
                {
                    ParameterAccessExpression parameterAccessExpression1 = new ParameterAccessExpression();
                    {
                        parameterAccessExpression1.Param = (ilst as StoreArgumentIlStatement).Parameter;
                    }
                    assignmentExpression1.LeftOperand = parameterAccessExpression1;
                    assignmentExpression1.RightOperand = stackItems[0];
                }
                return assignmentExpression1;
            }
            else if (ilst is StoreLocalVarIlStatement)
            {
                AssignmentExpression assignmentExpression1 = new AssignmentExpression();
                {
                    LocalVarAccessExpression localVarAccessExpression1 = new LocalVarAccessExpression();
                    {
                        localVarAccessExpression1.Variable = (ilst as StoreLocalVarIlStatement).LocalVar;
                    }
                    assignmentExpression1.LeftOperand = localVarAccessExpression1;
                    assignmentExpression1.RightOperand = stackItems[0];
                }
                return assignmentExpression1;
            }
            else if (ilst is SubIlStatement)
            {
                SubtractionExpression subtractionExpression1 = new SubtractionExpression();
                {
                    subtractionExpression1.LeftOperand = stackItems[0];
                    subtractionExpression1.RightOperand = stackItems[1];
                }
                return subtractionExpression1;
            }
            else if (ilst is XorIlStatement)
            {
                BitwiseXorExpression bitwiseXorExpression1 = new BitwiseXorExpression();
                {
                    bitwiseXorExpression1.LeftOperand = stackItems[0];
                    bitwiseXorExpression1.RightOperand = stackItems[1];
                }
                return bitwiseXorExpression1;
            }
            else if (ilst is LoadElementIlStatement)
            {
                ArrayElementAccessExpression arrayElementAccessExpression1 = new ArrayElementAccessExpression();
                {
                    arrayElementAccessExpression1.Value = stackItems[0];
                    arrayElementAccessExpression1.Index = stackItems[1];
                }
                return arrayElementAccessExpression1;
            }
            else if (ilst is LoadFieldIlStatement)
            {
                FieldAccessExpression fieldAccessExpression1 = new FieldAccessExpression();
                {
                    fieldAccessExpression1.Value = stackItems[0];
                    fieldAccessExpression1.MemberField = (ilst as LoadFieldIlStatement).Field;
                }
                return fieldAccessExpression1;
            }
            else if (ilst is LoadStaticFieldIlStatement)
            {
                FieldAccessExpression fieldAccessExpression1 = new FieldAccessExpression();
                {
                    fieldAccessExpression1.MemberField = (ilst as LoadStaticFieldIlStatement).Field;
                }
                return fieldAccessExpression1;
            }
            else if (ilst is LoadStringIlStatement)
            {
                StringLiteralExpression stringLiteralExpression1 = new StringLiteralExpression();
                {
                    stringLiteralExpression1.Value = (ilst as LoadStringIlStatement).Value;
                }
                return stringLiteralExpression1;
            }
            else if (ilst is NewArrayIlStatement)
            {
                NewArrayExpression newArrayExpression1 = new NewArrayExpression();
                {
                    newArrayExpression1.ElementType = (ilst as NewArrayIlStatement).Type;
                    newArrayExpression1.Length = stackItems[0];
                }
                return newArrayExpression1;
            }
            else if (ilst is StoreElementIlStatement)
            {
                AssignmentExpression assignmentExpression1 = new AssignmentExpression();
                {
                    ArrayElementAccessExpression arrayElementAccessExpression1 = new ArrayElementAccessExpression();
                    {
                        arrayElementAccessExpression1.Value = stackItems[0];
                        arrayElementAccessExpression1.Index = stackItems[1];
                    }
                    assignmentExpression1.LeftOperand = arrayElementAccessExpression1;
                    assignmentExpression1.RightOperand = stackItems[2];
                }
                return assignmentExpression1;
            }
            else if (ilst is StoreFieldIlStatement)
            {
                AssignmentExpression assignmentExpression1 = new AssignmentExpression();
                {
                    FieldAccessExpression fieldAccessExpression1 = new FieldAccessExpression();
                    {
                        fieldAccessExpression1.Value = stackItems[0];
                        fieldAccessExpression1.MemberField = (ilst as StoreFieldIlStatement).Field;
                    }
                    assignmentExpression1.LeftOperand = fieldAccessExpression1;
                    assignmentExpression1.RightOperand = stackItems[1];
                }
                return assignmentExpression1;
            }
            else if (ilst is StoreStaticFieldIlStatement)
            {
                AssignmentExpression assignmentExpression1 = new AssignmentExpression();
                {
                    FieldAccessExpression fieldAccessExpression1 = new FieldAccessExpression();
                    {
                        fieldAccessExpression1.MemberField = (ilst as StoreStaticFieldIlStatement).Field;
                    }
                    assignmentExpression1.LeftOperand = fieldAccessExpression1;
                    assignmentExpression1.RightOperand = stackItems[0];
                }
                return assignmentExpression1;
            }

            throw new InvalidOperationException("Unknown statement type: " + ilst.GetType().FullName);
        }
    }
}

