
rem - perl -W "autogen.pl"

rem - echo Beginning csx
echo csxcsxcsx MetaphysicsIndustries.Build
cd
cd "csx files"
cd
"%1\Publish\Assembly\Debug\csx.exe" /rSystem.dll /rSystem.Data.dll /rSystem.Design.dll /rSystem.Drawing.dll /rSystem.Windows.Forms.dll /rSystem.Xml.dll "/r%1\Publish\Assembly\Debug\MetaphysicsIndustries.Collections.dll" "/r%1\Publish\Assembly\Debug\MetaphysicsIndustries.Build.dll"   /mcsx.GenerateIlStatementClasses Generate_IlStatement_Classes.cs

"%1\Publish\Assembly\Debug\csx.exe" /rSystem.dll /rSystem.Data.dll /rSystem.Design.dll /rSystem.Drawing.dll /rSystem.Windows.Forms.dll /rSystem.Xml.dll "/r%1\Publish\Assembly\Debug\MetaphysicsIndustries.Collections.dll" "/r%1\Publish\Assembly\Debug\MetaphysicsIndustries.Build.dll"   /mcsx.GenerateOpcodeClasses GenerateOpcodeClasses.cs

"%1\Publish\Assembly\Debug\csx.exe" /rSystem.dll /rSystem.Data.dll /rSystem.Design.dll /rSystem.Drawing.dll /rSystem.Windows.Forms.dll /rSystem.Xml.dll "/r%1\Publish\Assembly\Debug\MetaphysicsIndustries.Collections.dll" "/r%1\Publish\Assembly\Debug\MetaphysicsIndustries.Build.dll"   /mcsx.GenerateOpcodeRegistration Generate_Opcode_Registration.cs

"%1\Publish\Assembly\Debug\csx.exe" /rSystem.dll /rSystem.Data.dll /rSystem.Design.dll /rSystem.Drawing.dll /rSystem.Windows.Forms.dll /rSystem.Xml.dll "/r%1\Publish\Assembly\Debug\MetaphysicsIndustries.Collections.dll" "/r%1\Publish\Assembly\Debug\MetaphysicsIndustries.Build.dll"   /mcsx.GenerateIlStatementOpcodeConversion Generate_IlStatement_Opcode_Conversion.cs

"%1\Publish\Assembly\Debug\csx.exe" /rSystem.dll /rSystem.Data.dll /rSystem.Design.dll /rSystem.Drawing.dll /rSystem.Windows.Forms.dll /rSystem.Xml.dll "/r%1\Publish\Assembly\Debug\MetaphysicsIndustries.Collections.dll" "/r%1\Publish\Assembly\Debug\MetaphysicsIndustries.Build.dll"   /mcsx.Generate_Statement_IlStatement_Conversion Generate_Statement_IlStatement_Conversion.cs

rem - "%1\Publish\Assembly\Debug\csx.exe" /rSystem.dll /rSystem.Data.dll /rSystem.Design.dll /rSystem.Drawing.dll /rSystem.Windows.Forms.dll /rSystem.Xml.dll "/r%1\Publish\Assembly\Debug\MetaphysicsIndustries.Collections.dll" "/r%1\Publish\Assembly\Debug\MetaphysicsIndustries.Build.dll"   /mcsx.GenerateClassesforStatementsandExpressions Generate_Classes_for_Statements_and_Expressions.cs

(date /t && time /t) >lastgen.txt