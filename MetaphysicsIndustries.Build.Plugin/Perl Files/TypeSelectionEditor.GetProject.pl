# ..\..\Perl files\TypeSelectionEditor.GetProject.pl.txt

#note:	eventually, we'll be able to gather this kind of information from
#		the interlinkings specified in the project.

BEGIN
{
	push @INC, 'C:\\Program Files\\Sambar63\\docs\\';
}

use build;

$datafile = "..\\..\\Perl files\\TypeSelectionEditor.GetProject.pl.txt";
$infile = "..\\..\\Perl files\\$file";
$outfile = "..\\..\\TypeSelectionEditor.GetProject.cs";
$datatime = (stat $datafile)[9];
$intime = (stat $infile)[9];
$outtime = (stat $outfile)[9];
if ($intime <= $outtime and $datatime <= $outtime)
{
  print "up to date.\n";
  return 1;
}

@a = split /[\r\n]+/,$a;

$out = '';

$out .= "\n";
$out .= "/\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\n";
$out .= " \*                                                                           \*\n";
$out .= " \*  TypeSelectionEditor.cs                                                   \*\n";
$out .= " \*  12 February 2007                                                         \*\n";
$out .= " \*  Project: MetaphysicsIndustries.Build                                     \*\n";
$out .= " \*  Written by: Richard Sartor                                               \*\n";
$out .= " \*  Copyright © 2007 Metaphysics Industries                                  \*\n";
$out .= " \*                                                                           \*\n";
$out .= " \*  A class that opens a TypeSelectionForm to edit the value of an IType^    \*\n";
$out .= " \*    property.                                                              \*\n";
$out .= " \*                                                                           \*\n";
$out .= " \*  This function retrieves the containing Project object from the           \*\n";
$out .= " \*    object given by ITypeDescriptorContext\'s Instance property.            \*\n";
$out .= " \*                                                                           \*\n";
$out .= " \*  This file is auto-generated.                                             \*\n";
$out .= " \*                                                                           \*\n";
$out .= " \*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*/\n";
$out .= "\n";
$out .= "\n";
$out .= "\n";
#$out .= "#include \"stdafx.h\"\n";
#$out .= "#include \"TypeSelectionEditor.h\"\n";
#$out .= "#include \"Project.h\"\n";
#$out .= "\n";
#$out .= "#include \"Type.h\"\n";
#$out .= "\n";
#$out .= "#include \"Automator.h\"\n";
#$out .= "#include \"BaseClassInheritance.h\"\n";
#$out .= "#include \"Class.h\"\n";
#$out .= "#include \"CodeFile.h\"\n";
#$out .= "#include \"CodeRegion.h\"\n";
#$out .= "#include \"Constructor.h\"\n";
#$out .= "#include \"Destructor.h\"\n";
#$out .= "#include \"Event.h\"\n";
#$out .= "#include \"EventAccessor.h\"\n";
#$out .= "#include \"Field.h\"\n";
#$out .= "#include \"HeaderFile.h\"\n";
#$out .= "#include \"HeaderInclude.h\"\n";
#$out .= "#include \"IType.h\"\n";
#$out .= "#include \"Interface.h\"\n";
#$out .= "#include \"InterfaceInheritance.h\"\n";
#$out .= "#include \"Interlinking.h\"\n";
#$out .= "#include \"Interrelation.h\"\n";
#$out .= "#include \"Method.h\"\n";
#$out .= "#include \"Namespace.h\"\n";
#$out .= "#include \"Parameter.h\"\n";
#$out .= "#include \"Project.h\"\n";
#$out .= "#include \"Property.h\"\n";
#$out .= "#include \"PropertyAccessor.h\"\n";
#$out .= "#include \"RefClassType.h\"\n";
#$out .= "#include \"SourceFile.h\"\n";
#$out .= "#include \"Statement.h\"\n";
#$out .= "#include \"StaticConstructor.h\"\n";
#$out .= "#include \"ValueClassType.h\"\n";
$out .= "using MetaphysicsIndustries.Build;\n";
$out .= "using System.Diagnostics;\n";
$out .= "\n";
$out .= "\n";
#$out .= ";\n";
#$out .= "NAMESPACE_START\n";
#$out .= ";\n";
$out .= "namespace MetaphysicsIndustries.Build.Plugin\n";
$out .= "{\n";
$out .= "\tpublic partial class TypeSelectionEditor\n";
$out .= "\t{\n";
#$out .= "//Automator\n";
#$out .= "//BaseClassInheritance\n";
#$out .= "//Class\n";
#$out .= "//CodeFile\n";
#$out .= "//CodeRegion\n";
#$out .= "//Constructor\n";
#$out .= "//Destructor\n";
#$out .= "//Event\n";
#$out .= "//EventAccessor\n";
#$out .= "//Field\n";
#$out .= "//HeaderFile\n";
#$out .= "//HeaderInclude\n";
#$out .= "//IType\n";
#$out .= "//Interface\n";
#$out .= "//InterfaceInheritance\n";
#$out .= "//Interlinking\n";
#$out .= "//Interrelation\n";
#$out .= "//Method\n";
#$out .= "//Namespace\n";
#$out .= "//Parameter\n";
#$out .= "//Project\n";
#$out .= "//Property\n";
#$out .= "//PropertyAccessor\n";
#$out .= "//RefClassType\n";
#$out .= "//SourceFile\n";
#$out .= "//Statement\n";
#$out .= "//StaticConstructor\n";
#$out .= "//ValueClassType\n";
#$out .= "//\n";
$out .= "\n";
$out .= "\t\tpublic Project GetProject(object o)\n";
$out .= "\t\t{\n";
$out .= "\t\t\tobject _o = o;\n";
$out .= "\n";

for $b (@a)
{
  next if $b =~ /^\s*$/ or $b=~ /^\s*\#/;
  
  ($class, @c) = split/`/,$b;
  $classes{$class} = [@c];
}

for $class (sort keys %classes)
{
  $out .= "\t\t\tif (o is $class)\n";
  $out .= "\t\t\t{\n";
  $c = $class;
  $out .= "\t\t\t\t";
  $y = '';
  while (exists $classes{$c} and $c ne 'Project')
  {
    $y .= '.' . $classes{$c}->[0];
    $c = $classes{$c}->[1];
  }
  if ($c ne 'Project')
  {
    $out .= "//";
  }
  $out .= "return (($class)(o))$y;\n";
  $out .= "\t\t\t}\n";
}

$out .= "\t\t\tif (o is MetaphysicsIndustries.Build.Plugin.Type)\n";
$out .= "\t\t\t{\n";
$out .= "\t\t\t\treturn this.GetProject(((MetaphysicsIndustries.Build.Plugin.Type)(o)).InternalType);\n";
$out .= "\t\t\t}\n";
$out .= "\t\t\tif (o is Build.Type)\n";
$out .= "\t\t\t{\n";
$out .= "\t\t\t\tBuild.Type\tt;\n";
$out .= "\t\t\t\tt = ((Build.Type)(o));\n";
$out .= "\t\t\t\tif (t.IsProjectType)\n";
$out .= "\t\t\t\t{\n";
$out .= "\t\t\t\t\treturn this.GetProject(t.InternalIType);\n";
$out .= "\t\t\t\t}\n";
$out .= "\n";
$out .= "\t\t\t\t//return null;\n";
$out .= "\t\t\t}\n";
$out .= "\n";
$out .= "\t\t\tDebug.Fail(\"Unknown object passed to TypeSelectionEditor::GetProject: \" + o.GetType().FullName);\n";# + \"\\r\\n\" /*+ __WCODESIG__*/);\n";
$out .= "\n";
$out .= "\t\t\treturn null;\n";
$out .= "\t\t}\n";
$out .= "\n";
$out .= "\n";
$out .= "\n";
#$out .= ";\n";
#$out .= "NAMESPACE_END\n";
#$out .= ";\n";
$out .= "\t}\n";
$out .= "}\n";
$out .= "\n";
$out .= "\n";
$out .= "\n";

open FILE, ">$outfile" or die "Can't open \">$outfile\": $!\n";
print FILE $out;
close FILE;

#print $out;



