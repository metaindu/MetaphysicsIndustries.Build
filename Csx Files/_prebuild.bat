
rem - perl -W "autogen.pl"

rem - echo Beginning csx
echo csxcsxcsx MetaphysicsIndustries.Build
cd
cd "csx files"
cd
"C:\Metaphysics Industries\Projects\Publish\Assembly\Debug\csx.exe" /rSystem.dll /rSystem.Data.dll /rSystem.Design.dll /rSystem.Drawing.dll /rSystem.Windows.Forms.dll /rSystem.Xml.dll "/rC:\Metaphysics Industries\Projects\Publish\Assembly\Debug\MetaphysicsIndustries.Collections.dll" "/rC:\Metaphysics Industries\Projects\Publish\Assembly\Debug\MetaphysicsIndustries.Build.dll"   /mcsx.GenerateIlStatementClasses Generate_IlStatement_Classes.cs

"C:\Metaphysics Industries\Projects\Publish\Assembly\Debug\csx.exe" /rSystem.dll /rSystem.Data.dll /rSystem.Design.dll /rSystem.Drawing.dll /rSystem.Windows.Forms.dll /rSystem.Xml.dll "/rC:\Metaphysics Industries\Projects\Publish\Assembly\Debug\MetaphysicsIndustries.Collections.dll" "/rC:\Metaphysics Industries\Projects\Publish\Assembly\Debug\MetaphysicsIndustries.Build.dll"   /mcsx.GenerateOpcodeClasses GenerateOpcodeClasses.cs

"C:\Metaphysics Industries\Projects\Publish\Assembly\Debug\csx.exe" /rSystem.dll /rSystem.Data.dll /rSystem.Design.dll /rSystem.Drawing.dll /rSystem.Windows.Forms.dll /rSystem.Xml.dll "/rC:\Metaphysics Industries\Projects\Publish\Assembly\Debug\MetaphysicsIndustries.Collections.dll" "/rC:\Metaphysics Industries\Projects\Publish\Assembly\Debug\MetaphysicsIndustries.Build.dll"   /mcsx.GenerateOpcodeRegistration Generate_Opcode_Registration.cs

"C:\Metaphysics Industries\Projects\Publish\Assembly\Debug\csx.exe" /rSystem.dll /rSystem.Data.dll /rSystem.Design.dll /rSystem.Drawing.dll /rSystem.Windows.Forms.dll /rSystem.Xml.dll "/rC:\Metaphysics Industries\Projects\Publish\Assembly\Debug\MetaphysicsIndustries.Collections.dll" "/rC:\Metaphysics Industries\Projects\Publish\Assembly\Debug\MetaphysicsIndustries.Build.dll"   /mcsx.GenerateIlStatementOpcodeConversion Generate_IlStatement_Opcode_Conversion.cs

"C:\Metaphysics Industries\Projects\Publish\Assembly\Debug\csx.exe" /rSystem.dll /rSystem.Data.dll /rSystem.Design.dll /rSystem.Drawing.dll /rSystem.Windows.Forms.dll /rSystem.Xml.dll "/rC:\Metaphysics Industries\Projects\Publish\Assembly\Debug\MetaphysicsIndustries.Collections.dll" "/rC:\Metaphysics Industries\Projects\Publish\Assembly\Debug\MetaphysicsIndustries.Build.dll"   /mcsx.Generate_Statement_IlStatement_Conversion Generate_Statement_IlStatement_Conversion.cs

rem - "C:\Metaphysics Industries\Projects\Publish\Assembly\Debug\csx.exe" /rSystem.dll /rSystem.Data.dll /rSystem.Design.dll /rSystem.Drawing.dll /rSystem.Windows.Forms.dll /rSystem.Xml.dll "/rC:\Metaphysics Industries\Projects\Publish\Assembly\Debug\MetaphysicsIndustries.Collections.dll" "/rC:\Metaphysics Industries\Projects\Publish\Assembly\Debug\MetaphysicsIndustries.Build.dll"   /mcsx.GenerateClassesforStatementsandExpressions Generate_Classes_for_Statements_and_Expressions.cs

(date /t && time /t) >lastgen.txt