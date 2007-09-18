# ..\..\Perl files\simpletypes.txt

BEGIN
{
	push @INC, 'C:\\Program Files\\Sambar63\\docs\\';
}

use build;

$datafile = "..\\..\\Perl files\\simpletypes.txt";
$infile = "..\\..\\Perl files\\$file";
$outfile = "..\\..\\TypeSelectionForm.SetupSimpleTypeLists.cs";
$datatime = (stat $datafile)[9];
$intime = (stat $infile)[9];
$outtime = (stat $outfile)[9];
if ($intime <= $outtime and $datatime <= $outtime)
{
  print "up to date.\n";
  return 1;
}

$out = '';
$out .= "\n";
$out .= "/\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\n";
$out .= " \*                                                                           \*\n";
$out .= " \*  TypeSelectionForm.cs                                                     \*\n";
$out .= " \*  12 February 2007                                                         \*\n";
$out .= " \*  Project:                                                                 \*\n";
$out .= " \*  Written by: Richard Sartor                                               \*\n";
$out .= " \*  Copyright © 2007 Metaphysics Industries                                  \*\n";
$out .= " \*                                                                           \*\n";
$out .= " \*  A form class that allows the user to select a type for a member,         \*\n";
$out .= " \*    parameter, etc.                                                        \*\n";
$out .= " \*                                                                           \*\n";
$out .= " \*  This function initializes the list of types that appear in the           \*\n";
$out .= " \*    Simple Types tab.                                                      \*\n";
$out .= " \*                                                                           \*\n";
$out .= " \*  This file is auto-generated.                                             \*\n";
$out .= " \*                                                                           \*\n";
$out .= " \*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*/\n";
$out .= "\n";
$out .= "\n";
$out .= "\n";
#$out .= "#include \"StdAfx.h\"\n";
#$out .= "#include \"TypeSelectionForm.h\"\n";
#$out .= "#include \"Namespace.h\"\n";
#$out .= "#include \"Class.h\"\n";
#$out .= "#include \"Interface.h\"\n";
#$out .= "\n";
$out .= "using System;\n";
$out .= "using System.Collections.Generic;\n";
$out .= "using System.Windows.Forms;\n";
$out .= "\n";
$out .= "\n";
$out .= "\n";
#$out .= "NAMESPACE_START;\n";
$out .= "namespace MetaphysicsIndustries.Build.Plugin\n";
$out .= "{\n";
$out .= "\n";
$out .= "\tpublic partial class TypeSelectionForm : Form\n";
$out .= "\t{\n";
$out .= "\n";
$out .= "\t\tvoid SetupSimpleTypeLists()\n";
$out .= "\t\t{\n";
$out .= "\t\t\tthis.simpletypes = new List<Build.Type>();\n";
$out .= "\t\t\tthis.simpletypesdisplay = new List<string>();\n";
$out .= "\n";

@a = split /[\r\n]+/,$a;
for $t (@a)
{
  $t =~ s/^\s+//;
  $t =~ s/\s+$//;
  ($disp, $type) = split/`/,$t;
  $out .= "\t\t\tthis.simpletypes.Add(new Build.Type(typeof($type)));\n";
  $out .= "\t\t\tthis.simpletypesdisplay.Add(\"$disp\");\n";
  $out .= "\n";
}

$out .= "\t\t}\n";
$out .= "\n";
$out .= "\n";
$out .= "\n";
$out .= "\t}\n";
#$out .= "NAMESPACE_END;\n";
$out .= "}\n";
$out .= "\n";
$out .= "\n";
$out .= "\n";

open FILE, ">$outfile" or die "Can't open \">$outfile\": $!\n";
print FILE $out;
close FILE;






