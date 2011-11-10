
rem - perl -W "autogen.pl"

rem - echo Beginning csx
echo csxcsxcsx MetaphysicsIndustries.Build
cd
cd "csx files"
cd

rem - echo ====================================
rem - echo "%1\..\MetaphysicsIndustries.Build\bin\Debug\MetaphysicsIndustries.Build.dll"
rem - dir "%1\..\MetaphysicsIndustries.Build\bin\Debug\MetaphysicsIndustries.Build.dll"
rem - echo ====================================

rem - echo "csx.exe" /rSystem.dll /rSystem.Data.dll /rSystem.Design.dll /rSystem.Drawing.dll /rSystem.Windows.Forms.dll /rSystem.Xml.dll "/r%1\..\MetaphysicsIndustries.Collections\bin\Debug\MetaphysicsIndustries.Collections.dll" /mcsx.GenerateIlStatementClasses Generate_IlStatement_Classes.cs ..\HeaderServices.cs Instruction.cs
rem - "csx.exe" /rSystem.dll /rSystem.Data.dll /rSystem.Design.dll /rSystem.Drawing.dll /rSystem.Windows.Forms.dll /rSystem.Xml.dll "/r%1\..\MetaphysicsIndustries.Collections\bin\Debug\MetaphysicsIndustries.Collections.dll" /mcsx.GenerateIlStatementClasses Generate_IlStatement_Classes.cs ..\HeaderServices.cs Instruction.cs

rem - "csx.exe" /rSystem.dll /rSystem.Data.dll /rSystem.Design.dll /rSystem.Drawing.dll /rSystem.Windows.Forms.dll /rSystem.Xml.dll "/r%1\..\MetaphysicsIndustries.Collections\bin\Debug\MetaphysicsIndustries.Collections.dll"   /mcsx.GenerateOpcodeClasses GenerateOpcodeClasses.cs ..\HeaderServices.cs Instruction.cs

rem - "csx.exe" /rSystem.dll /rSystem.Data.dll /rSystem.Design.dll /rSystem.Drawing.dll /rSystem.Windows.Forms.dll /rSystem.Xml.dll "/r%1\..\MetaphysicsIndustries.Collections\bin\Debug\MetaphysicsIndustries.Collections.dll"   /mcsx.GenerateOpcodeRegistration Generate_Opcode_Registration.cs ..\HeaderServices.cs Instruction.cs

rem - "csx.exe" /rSystem.dll /rSystem.Data.dll /rSystem.Design.dll /rSystem.Drawing.dll /rSystem.Windows.Forms.dll /rSystem.Xml.dll "/r%1\..\MetaphysicsIndustries.Collections\bin\Debug\MetaphysicsIndustries.Collections.dll"   /mcsx.GenerateIlStatementOpcodeConversion Generate_IlStatement_Opcode_Conversion.cs ..\HeaderServices.cs

rem - "csx.exe" /rSystem.dll /rSystem.Data.dll /rSystem.Design.dll /rSystem.Drawing.dll /rSystem.Windows.Forms.dll /rSystem.Xml.dll "/r%1\..\MetaphysicsIndustries.Collections\bin\Debug\MetaphysicsIndustries.Collections.dll"   /mcsx.Generate_Statement_IlStatement_Conversion Generate_Statement_IlStatement_Conversion.cs ..\HeaderServices.cs

rem - "csx.exe" /rSystem.dll /rSystem.Data.dll /rSystem.Design.dll /rSystem.Drawing.dll /rSystem.Windows.Forms.dll /rSystem.Xml.dll "/r%1\..\MetaphysicsIndustries.Collections\bin\Debug\MetaphysicsIndustries.Collections.dll"    /mcsx.GenerateClassesforStatementsandExpressions Generate_Classes_for_Statements_and_Expressions.cs ..\HeaderServices.cs

(date /t && time /t) >lastgen.txt