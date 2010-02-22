
/*****************************************************************************
 *                                                                           *
 *  IlStatement.OpcodeConversion.Generated.cs                                *
 *  21 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *  DateGenerated: 8 February 2010                                           *
 *                                                                           *
 *   This file contains a single static method that is called by the         *
 *   IlStatement static initializer to register all of the conversions       *
 *   from Opcode classes to their associated IlStatement classes. This       *
 *   information is then used in the CIL disassembly process. This file      *
 *   is generated from a csx script.                                         *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;

namespace MetaphysicsIndustries.Build
{
    public abstract partial class IlStatement
    {
        private static void RegisterOpcodeConversions()
        {
            RegisterOpcodeConversion<NopOpcode, NopIlStatement>();
            RegisterOpcodeConversion<BreakOpcode, BreakIlStatement>();
            RegisterOpcodeConversion<LoadArgument0Opcode, LoadArgumentIlStatement>();
            RegisterOpcodeConversion<LoadArgument1Opcode, LoadArgumentIlStatement>();
            RegisterOpcodeConversion<LoadArgument2Opcode, LoadArgumentIlStatement>();
            RegisterOpcodeConversion<LoadArgument3Opcode, LoadArgumentIlStatement>();
            RegisterOpcodeConversion<LoadLocalVar0Opcode, LoadLocalVarIlStatement>();
            RegisterOpcodeConversion<LoadLocalVar1Opcode, LoadLocalVarIlStatement>();
            RegisterOpcodeConversion<LoadLocalVar2Opcode, LoadLocalVarIlStatement>();
            RegisterOpcodeConversion<LoadLocalVar3Opcode, LoadLocalVarIlStatement>();
            RegisterOpcodeConversion<StoreLocalVar0Opcode, StoreLocalVarIlStatement>();
            RegisterOpcodeConversion<StoreLocalVar1Opcode, StoreLocalVarIlStatement>();
            RegisterOpcodeConversion<StoreLocalVar2Opcode, StoreLocalVarIlStatement>();
            RegisterOpcodeConversion<StoreLocalVar3Opcode, StoreLocalVarIlStatement>();
            RegisterOpcodeConversion<LoadArgumentSOpcode, LoadArgumentIlStatement>();
            RegisterOpcodeConversion<LoadArgumentAddressSOpcode, LoadArgumentAddressIlStatement>();
            RegisterOpcodeConversion<StoreArgumentSOpcode, StoreArgumentIlStatement>();
            RegisterOpcodeConversion<LoadLocalVarSOpcode, LoadLocalVarIlStatement>();
            RegisterOpcodeConversion<LoadLocalVarAddressSOpcode, LoadLocalVarAddressIlStatement>();
            RegisterOpcodeConversion<StoreLocalVarSOpcode, StoreLocalVarIlStatement>();
            RegisterOpcodeConversion<LoadNullOpcode, LoadNullIlStatement>();
            RegisterOpcodeConversion<LoadIntNumericConstantM1Opcode, LoadIntNumericConstantIlStatement>();
            RegisterOpcodeConversion<LoadIntNumericConstant0Opcode, LoadIntNumericConstantIlStatement>();
            RegisterOpcodeConversion<LoadIntNumericConstant1Opcode, LoadIntNumericConstantIlStatement>();
            RegisterOpcodeConversion<LoadIntNumericConstant2Opcode, LoadIntNumericConstantIlStatement>();
            RegisterOpcodeConversion<LoadIntNumericConstant3Opcode, LoadIntNumericConstantIlStatement>();
            RegisterOpcodeConversion<LoadIntNumericConstant4Opcode, LoadIntNumericConstantIlStatement>();
            RegisterOpcodeConversion<LoadIntNumericConstant5Opcode, LoadIntNumericConstantIlStatement>();
            RegisterOpcodeConversion<LoadIntNumericConstant6Opcode, LoadIntNumericConstantIlStatement>();
            RegisterOpcodeConversion<LoadIntNumericConstant7Opcode, LoadIntNumericConstantIlStatement>();
            RegisterOpcodeConversion<LoadIntNumericConstant8Opcode, LoadIntNumericConstantIlStatement>();
            RegisterOpcodeConversion<LoadIntNumericConstantS8Opcode, LoadIntNumericConstantIlStatement>();
            RegisterOpcodeConversion<LoadIntNumericConstantS32Opcode, LoadIntNumericConstantIlStatement>();
            RegisterOpcodeConversion<LoadIntNumericConstantS64Opcode, LoadIntNumericConstantIlStatement>();
            RegisterOpcodeConversion<LoadFloat32NumericConstantOpcode, LoadFloat32NumericConstantIlStatement>();
            RegisterOpcodeConversion<LoadFloat64NumericConstantOpcode, LoadFloat64NumericConstantIlStatement>();
            RegisterOpcodeConversion<DupOpcode, DupIlStatement>();
            RegisterOpcodeConversion<PopOpcode, PopIlStatement>();
            RegisterOpcodeConversion<JumpOpcode, JumpIlStatement>();
            RegisterOpcodeConversion<CallMethodOpcode, CallMethodIlStatement>();
            RegisterOpcodeConversion<CallMethodIndirectOpcode, CallMethodIndirectIlStatement>();
            RegisterOpcodeConversion<ReturnOpcode, ReturnIlStatement>();
            RegisterOpcodeConversion<Branch8Opcode, BranchUnconditionalIlStatement>();
            RegisterOpcodeConversion<BranchOnFalse8Opcode, BranchOnFalseIlStatement>();
            RegisterOpcodeConversion<BranchOnTrue8Opcode, BranchOnTrueIlStatement>();
            RegisterOpcodeConversion<BranchOnEqual8Opcode, BranchOnEqualIlStatement>();
            RegisterOpcodeConversion<BranchOnGreaterEqual8Opcode, BranchOnGreaterEqualIlStatement>();
            RegisterOpcodeConversion<BranchOnGreater8Opcode, BranchOnGreaterIlStatement>();
            RegisterOpcodeConversion<BranchOnLessEqual8Opcode, BranchOnLessEqualIlStatement>();
            RegisterOpcodeConversion<BranchOnLess8Opcode, BranchOnLessIlStatement>();
            RegisterOpcodeConversion<BranchOnNotEqualOrUnordered8Opcode, BranchOnNotEqualOrUnorderedIlStatement>();
            RegisterOpcodeConversion<BranchOnGreaterEqualUnsigned8Opcode, BranchOnGreaterEqualUnsignedIlStatement>();
            RegisterOpcodeConversion<BranchOnGreaterUnsigned8Opcode, BranchOnGreaterUnsignedIlStatement>();
            RegisterOpcodeConversion<BranchOnLessEqualUnsigned8Opcode, BranchOnLessEqualUnsignedIlStatement>();
            RegisterOpcodeConversion<BranchOnLessUnsigned8Opcode, BranchOnLessUnsignedIlStatement>();
            RegisterOpcodeConversion<Branch32Opcode, BranchUnconditionalIlStatement>();
            RegisterOpcodeConversion<BranchOnFalse32Opcode, BranchOnFalseIlStatement>();
            RegisterOpcodeConversion<BranchOnTrue32Opcode, BranchOnTrueIlStatement>();
            RegisterOpcodeConversion<BranchOnEqual32Opcode, BranchOnEqualIlStatement>();
            RegisterOpcodeConversion<BranchOnGreaterEqual32Opcode, BranchOnGreaterEqualIlStatement>();
            RegisterOpcodeConversion<BranchOnGreater32Opcode, BranchOnGreaterIlStatement>();
            RegisterOpcodeConversion<BranchOnLessEqual32Opcode, BranchOnLessEqualIlStatement>();
            RegisterOpcodeConversion<BranchOnLess32Opcode, BranchOnLessIlStatement>();
            RegisterOpcodeConversion<BranchOnNotEqualOrUnordered32Opcode, BranchOnNotEqualOrUnorderedIlStatement>();
            RegisterOpcodeConversion<BranchOnGreaterEqualUnsigned32Opcode, BranchOnGreaterEqualUnsignedIlStatement>();
            RegisterOpcodeConversion<BranchOnGreaterUnsigned32Opcode, BranchOnGreaterUnsignedIlStatement>();
            RegisterOpcodeConversion<BranchOnLessEqualUnsigned32Opcode, BranchOnLessEqualUnsignedIlStatement>();
            RegisterOpcodeConversion<BranchOnLessUnsigned32Opcode, BranchOnLessUnsignedIlStatement>();
            RegisterOpcodeConversion<SwitchOpcode, SwitchIlStatement>();
            RegisterOpcodeConversion<LoadIndirectInt8Opcode, LoadIndirectIntIlStatement>();
            RegisterOpcodeConversion<LoadIndirectUInt8Opcode, LoadIndirectUIntIlStatement>();
            RegisterOpcodeConversion<LoadIndirectInt16Opcode, LoadIndirectIntIlStatement>();
            RegisterOpcodeConversion<LoadIndirectUInt16Opcode, LoadIndirectUIntIlStatement>();
            RegisterOpcodeConversion<LoadIndirectInt32Opcode, LoadIndirectIntIlStatement>();
            RegisterOpcodeConversion<LoadIndirectUInt32Opcode, LoadIndirectUIntIlStatement>();
            RegisterOpcodeConversion<LoadIndirectInt64Opcode, LoadIndirectIntIlStatement>();
            RegisterOpcodeConversion<LoadIndirectNativeIntOpcode, LoadIndirectNativeIntIlStatement>();
            RegisterOpcodeConversion<LoadIndirectFloat32Opcode, LoadIndirectFloat32IlStatement>();
            RegisterOpcodeConversion<LoadIndirectFloat64Opcode, LoadIndirectFloat64IlStatement>();
            RegisterOpcodeConversion<LoadIndirectObjectRefOpcode, LoadIndirectObjectRefIlStatement>();
            RegisterOpcodeConversion<StoreIndirectObjectRefOpcode, StoreIndirectObjectRefIlStatement>();
            RegisterOpcodeConversion<StoreIndirectInt8Opcode, StoreIndirectIntIlStatement>();
            RegisterOpcodeConversion<StoreIndirectInt16Opcode, StoreIndirectIntIlStatement>();
            RegisterOpcodeConversion<StoreIndirectInt32Opcode, StoreIndirectIntIlStatement>();
            RegisterOpcodeConversion<StoreIndirectInt64Opcode, StoreIndirectIntIlStatement>();
            RegisterOpcodeConversion<StoreIndirectFloat32Opcode, StoreIndirectFloat32IlStatement>();
            RegisterOpcodeConversion<StoreIndirectFloat64Opcode, StoreIndirectFloat64IlStatement>();
            RegisterOpcodeConversion<AddOpcode, AddIlStatement>();
            RegisterOpcodeConversion<SubOpcode, SubIlStatement>();
            RegisterOpcodeConversion<MulOpcode, MulIlStatement>();
            RegisterOpcodeConversion<DivOpcode, DivIlStatement>();
            RegisterOpcodeConversion<DivUnsignedOpcode, DivUnsignedIlStatement>();
            RegisterOpcodeConversion<RemOpcode, RemIlStatement>();
            RegisterOpcodeConversion<RemUnsignedOpcode, RemUnsignedIlStatement>();
            RegisterOpcodeConversion<AndOpcode, AndIlStatement>();
            RegisterOpcodeConversion<OrOpcode, OrIlStatement>();
            RegisterOpcodeConversion<XorOpcode, XorIlStatement>();
            RegisterOpcodeConversion<ShiftLeftOpcode, ShiftLeftIlStatement>();
            RegisterOpcodeConversion<ShiftRightOpcode, ShiftRightIlStatement>();
            RegisterOpcodeConversion<ShiftRightUnsignedOpcode, ShiftRightUnsignedIlStatement>();
            RegisterOpcodeConversion<NegateOpcode, NegateIlStatement>();
            RegisterOpcodeConversion<NotOpcode, NotIlStatement>();
            RegisterOpcodeConversion<ConvertInt8Opcode, ConvertInt8IlStatement>();
            RegisterOpcodeConversion<ConvertInt16Opcode, ConvertInt16IlStatement>();
            RegisterOpcodeConversion<ConvertInt32Opcode, ConvertInt32IlStatement>();
            RegisterOpcodeConversion<ConvertInt64Opcode, ConvertInt64IlStatement>();
            RegisterOpcodeConversion<ConvertFloat32Opcode, ConvertFloat32IlStatement>();
            RegisterOpcodeConversion<ConvertFloat64Opcode, ConvertFloat64IlStatement>();
            RegisterOpcodeConversion<ConvertUInt32Opcode, ConvertUInt32IlStatement>();
            RegisterOpcodeConversion<ConvertUInt64Opcode, ConvertUInt64IlStatement>();
            RegisterOpcodeConversion<CallVirtualOpcode, CallVirtualIlStatement>();
            RegisterOpcodeConversion<CopyObjectOpcode, CopyObjectIlStatement>();
            RegisterOpcodeConversion<LoadObjectOpcode, LoadObjectIlStatement>();
            RegisterOpcodeConversion<LoadStringOpcode, LoadStringIlStatement>();
            RegisterOpcodeConversion<NewObjectOpcode, NewObjectIlStatement>();
            RegisterOpcodeConversion<CastClassOpcode, CastClassIlStatement>();
            RegisterOpcodeConversion<IsInstanceOpcode, IsInstanceIlStatement>();
            RegisterOpcodeConversion<ConvertUIntToFloatOpcode, ConvertUIntToFloatIlStatement>();
            RegisterOpcodeConversion<UnboxOpcode, UnboxIlStatement>();
            RegisterOpcodeConversion<ThrowOpcode, ThrowIlStatement>();
            RegisterOpcodeConversion<LoadFieldOpcode, LoadFieldIlStatement>();
            RegisterOpcodeConversion<LoadFieldAddressOpcode, LoadFieldAddressIlStatement>();
            RegisterOpcodeConversion<StoreFieldOpcode, StoreFieldIlStatement>();
            RegisterOpcodeConversion<LoadStaticFieldOpcode, LoadStaticFieldIlStatement>();
            RegisterOpcodeConversion<LoadStaticFieldAddressOpcode, LoadStaticFieldAddressIlStatement>();
            RegisterOpcodeConversion<StoreStaticFieldOpcode, StoreStaticFieldIlStatement>();
            RegisterOpcodeConversion<StoreObjectOpcode, StoreObjectIlStatement>();
            RegisterOpcodeConversion<ConvertInt8OverflowUnisgnedOpcode, ConvertInt8OverflowUnisgnedIlStatement>();
            RegisterOpcodeConversion<ConvertInt16OverflowUnisgnedOpcode, ConvertInt16OverflowUnisgnedIlStatement>();
            RegisterOpcodeConversion<ConvertInt32OverflowUnisgnedOpcode, ConvertInt32OverflowUnisgnedIlStatement>();
            RegisterOpcodeConversion<ConvertInt64OverflowUnisgnedOpcode, ConvertInt64OverflowUnisgnedIlStatement>();
            RegisterOpcodeConversion<ConvertUInt8OverflowUnisgnedOpcode, ConvertUInt8OverflowUnisgnedIlStatement>();
            RegisterOpcodeConversion<ConvertUInt16OverflowUnisgnedOpcode, ConvertUInt16OverflowUnisgnedIlStatement>();
            RegisterOpcodeConversion<ConvertUInt32OverflowUnisgnedOpcode, ConvertUInt32OverflowUnisgnedIlStatement>();
            RegisterOpcodeConversion<ConvertUInt64OverflowUnisgnedOpcode, ConvertUInt64OverflowUnisgnedIlStatement>();
            RegisterOpcodeConversion<ConvertNativeIntOverflowUnisgnedOpcode, ConvertNativeIntOverflowUnisgnedIlStatement>();
            RegisterOpcodeConversion<ConvertNativeUIntOverflowUnisgnedOpcode, ConvertNativeUIntOverflowUnisgnedIlStatement>();
            RegisterOpcodeConversion<BoxOpcode, BoxIlStatement>();
            RegisterOpcodeConversion<NewArrayOpcode, NewArrayIlStatement>();
            RegisterOpcodeConversion<LoadArrayLengthOpcode, LoadArrayLengthIlStatement>();
            RegisterOpcodeConversion<LoadElementAddressOpcode, LoadElementAddressIlStatement>();
            RegisterOpcodeConversion<LoadElementInt8Opcode, LoadElementInt8IlStatement>();
            RegisterOpcodeConversion<LoadElementUInt8Opcode, LoadElementUInt8IlStatement>();
            RegisterOpcodeConversion<LoadElementInt16Opcode, LoadElementInt16IlStatement>();
            RegisterOpcodeConversion<LoadElementUInt16Opcode, LoadElementUInt16IlStatement>();
            RegisterOpcodeConversion<LoadElementInt32Opcode, LoadElementInt32IlStatement>();
            RegisterOpcodeConversion<LoadElementUInt32Opcode, LoadElementUInt32IlStatement>();
            RegisterOpcodeConversion<LoadElementInt64Opcode, LoadElementInt64IlStatement>();
            RegisterOpcodeConversion<LoadElementNativeIntOpcode, LoadElementNativeIntIlStatement>();
            RegisterOpcodeConversion<LoadElementFloat32Opcode, LoadElementFloat32IlStatement>();
            RegisterOpcodeConversion<LoadElementFloat64Opcode, LoadElementFloat64IlStatement>();
            RegisterOpcodeConversion<LoadElementObjectRefOpcode, LoadElementObjectRefIlStatement>();
            RegisterOpcodeConversion<StoreElementNativeIntOpcode, StoreElementNativeIntIlStatement>();
            RegisterOpcodeConversion<StoreElementInt8Opcode, StoreElementInt8IlStatement>();
            RegisterOpcodeConversion<StoreElementInt16Opcode, StoreElementInt16IlStatement>();
            RegisterOpcodeConversion<StoreElementInt32Opcode, StoreElementInt32IlStatement>();
            RegisterOpcodeConversion<StoreElementInt64Opcode, StoreElementInt64IlStatement>();
            RegisterOpcodeConversion<StoreElementFloat32Opcode, StoreElementFloat32IlStatement>();
            RegisterOpcodeConversion<StoreElementFloat64Opcode, StoreElementFloat64IlStatement>();
            RegisterOpcodeConversion<StoreElementObjectRefOpcode, StoreElementObjectRefIlStatement>();
            RegisterOpcodeConversion<LoadElementOpcode, LoadElementIlStatement>();
            RegisterOpcodeConversion<StoreElementOpcode, StoreElementIlStatement>();
            RegisterOpcodeConversion<UnboxAnyOpcode, UnboxAnyIlStatement>();
            RegisterOpcodeConversion<ConvertInt8OverflowOpcode, ConvertInt8OverflowIlStatement>();
            RegisterOpcodeConversion<ConvertUInt8OverflowOpcode, ConvertUInt8OverflowIlStatement>();
            RegisterOpcodeConversion<ConvertInt16OverflowOpcode, ConvertInt16OverflowIlStatement>();
            RegisterOpcodeConversion<ConvertUInt16OverflowOpcode, ConvertUInt16OverflowIlStatement>();
            RegisterOpcodeConversion<ConvertInt32OverflowOpcode, ConvertInt32OverflowIlStatement>();
            RegisterOpcodeConversion<ConvertUInt32OverflowOpcode, ConvertUInt32OverflowIlStatement>();
            RegisterOpcodeConversion<ConvertInt64OverflowOpcode, ConvertInt64OverflowIlStatement>();
            RegisterOpcodeConversion<ConvertUInt64OverflowOpcode, ConvertUInt64OverflowIlStatement>();
            RegisterOpcodeConversion<CheckFiniteOpcode, CheckFiniteIlStatement>();
            RegisterOpcodeConversion<MakeRefAnyOpcode, MakeRefAnyIlStatement>();
            RegisterOpcodeConversion<LoadTokenOpcode, LoadTokenIlStatement>();
            RegisterOpcodeConversion<ConvertUInt16Opcode, ConvertUInt16IlStatement>();
            RegisterOpcodeConversion<ConvertUInt8Opcode, ConvertUInt8IlStatement>();
            RegisterOpcodeConversion<ConvertNativeIntOpcode, ConvertNativeIntIlStatement>();
            RegisterOpcodeConversion<ConvertNativeIntOverflowOpcode, ConvertNativeIntOverflowIlStatement>();
            RegisterOpcodeConversion<ConvertNativeUIntOverflowOpcode, ConvertNativeUIntOverflowIlStatement>();
            RegisterOpcodeConversion<AddOverflowOpcode, AddOverflowIlStatement>();
            RegisterOpcodeConversion<AddOverflowUnsignedOpcode, AddOverflowUnsignedIlStatement>();
            RegisterOpcodeConversion<MulOverflowOpcode, MulOverflowIlStatement>();
            RegisterOpcodeConversion<MulOverflowUnsignedOpcode, MulOverflowUnsignedIlStatement>();
            RegisterOpcodeConversion<SubOverflowOpcode, SubOverflowIlStatement>();
            RegisterOpcodeConversion<SubOverflowUnsignedOpcode, SubOverflowUnsignedIlStatement>();
            RegisterOpcodeConversion<EndFinallyOpcode, EndFinallyIlStatement>();
            RegisterOpcodeConversion<LeaveOpcode, LeaveIlStatement>();
            RegisterOpcodeConversion<LeaveSOpcode, LeaveIlStatement>();
            RegisterOpcodeConversion<StoreIndirectNativeIntOpcode, StoreIndirectNativeIntIlStatement>();
            RegisterOpcodeConversion<ConvertNativeUIntOpcode, ConvertNativeUIntIlStatement>();
            RegisterOpcodeConversion<ArgListOpcode, ArgListIlStatement>();
            RegisterOpcodeConversion<CompareEqualOpcode, CompareEqualIlStatement>();
            RegisterOpcodeConversion<CompareGreaterOpcode, CompareGreaterIlStatement>();
            RegisterOpcodeConversion<CompareGreaterUnsignedOpcode, CompareGreaterUnsignedIlStatement>();
            RegisterOpcodeConversion<CompareLessOpcode, CompareLessIlStatement>();
            RegisterOpcodeConversion<CompareLessUnsignedOpcode, CompareLessUnsignedIlStatement>();
            RegisterOpcodeConversion<LoadMethodPointerOpcode, LoadMethodPointerIlStatement>();
            RegisterOpcodeConversion<LoadVirtualMethodPointerOpcode, LoadVirtualMethodPointerIlStatement>();
            RegisterOpcodeConversion<LoadArgumentOpcode, LoadArgumentIlStatement>();
            RegisterOpcodeConversion<LoadArgumentAddressOpcode, LoadArgumentAddressIlStatement>();
            RegisterOpcodeConversion<StoreArgumentOpcode, StoreArgumentIlStatement>();
            RegisterOpcodeConversion<LoadLocalVarOpcode, LoadLocalVarIlStatement>();
            RegisterOpcodeConversion<LoadLocalVarAddressOpcode, LoadLocalVarAddressIlStatement>();
            RegisterOpcodeConversion<StoreLocalVarOpcode, StoreLocalVarIlStatement>();
            RegisterOpcodeConversion<InitializeObjectOpcode, InitializeObjectIlStatement>();
            RegisterOpcodeConversion<CopyBlockOpcode, CopyBlockIlStatement>();
            RegisterOpcodeConversion<InitBlockOpcode, InitBlockIlStatement>();
            RegisterOpcodeConversion<RethrowOpcode, RethrowIlStatement>();
            RegisterOpcodeConversion<SizeOfOpcode, SizeOfIlStatement>();
            RegisterOpcodeConversion<UnalignedPrefixOpcode, UnalignedPrefixIlStatement>();
            RegisterOpcodeConversion<VolatilePrefixOpcode, VolatilePrefixIlStatement>();
            RegisterOpcodeConversion<TailPrefixOpcode, TailPrefixIlStatement>();
            RegisterOpcodeConversion<ConstrainedPrefixOpcode, ConstrainedPrefixIlStatement>();
            RegisterOpcodeConversion<NoPrefixOpcode, NoPrefixIlStatement>();
            RegisterOpcodeConversion<ReadOnlyPrefixOpcode, ReadOnlyPrefixIlStatement>();
        }
    }
}

