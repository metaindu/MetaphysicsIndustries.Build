# ..\..\Perl files\NodeTypes.txt

#note:	above list excludes interlinking ChildrenCollections and enums

BEGIN
{
	push @INC, '..\\..\\..\\PerlModules';
}

use build;

#print "\$0 = $0\n";
#print "\$file = $file\n";

#put data file in here

$datafile = "..\\..\\Perl files\\NodeTypes.txt";
$datatime = (stat $datafile)[9];
$infile = "..\\..\\Perl files\\$file";
$outfile = "..\\..\\ZirconiaTreeControl.CalcNodeType.cs";
$intime = (stat $infile)[9];
$outtime = (stat $outfile)[9];
$datafile2 = "..\\..\\Perl files\\wrapper_classes.txt";
$datatime2 = (stat $datafile2)[9];
if ($intime <= $outtime and $datatime <= $outtime and $datatime2 <= $outtime)
{
  print "up to date.\n";
  return 1;
}

open FILE, "..\\..\\Perl files\\wrapper_classes.txt" or die "Can't open \"..\\..\\Perl files\\wrapper_classes.txt\": $!\n";
@w = (<FILE>);
close FILE;
chomp @w;

@a = split /[\r\n]+/,$a;

$out = '';

$out .= "//\n";
$out .= "// ZirconiaTreeControl.CalcNodeType.cs\n";
$out .= "//\n\n";
$out .= "using System;\n";
$out .= "//using System.Collections;\n";
$out .= "using System.ComponentModel;\n";
$out .= "using System.Drawing;\n";
$out .= "using System.Windows.Forms;\n";
$out .= "using System.Runtime.InteropServices;\n";
$out .= "using Microsoft.VisualStudio.Shell.Interop;\n";
$out .= "//using MetaphysicsIndustries.Collections;\n";
$out .= "using System.Collections.Generic;\n";
$out .= "using System.Diagnostics;\n";
$out .= "using System.Resources;\n";
$out .= "\n";
$out .= "namespace MetaphysicsIndustries.Build.ZirconiaTreeControl\n";
$out .= "{\n";
$out .= "    /// <summary>\n";
$out .= "    /// Extension of a RichTextBox\n";
$out .= "    /// </summary>\n";
$out .= "    public partial class ZirconiaTreeControl : UserControl\n";
$out .= "    {\n";
$out .= "        public NodeType CalcNodeType(TreeNode n)\n";
$out .= "        {\n";
$out .= "            while (n != null && n.Tag == null)\n";
$out .= "            {\n";
$out .= "                n = n.Parent;\n";
$out .= "            }\n";
$out .= "            if (n == null)\n";
$out .= "            {\n";
$out .= "                Debug.Fail(\"Unknown NodeType\");\n";
$out .= "                return NodeType.Unknown;\n";
$out .= "            }\n";
$out .= "\n";
$out .= "            object tag = n.Tag;\n";
$out .= "            if (tag is PropertyRepWrapperBase) { tag = (tag as PropertyRepWrapperBase).ParentObject; }\n";
$out .= "\n";
$out .= "\t\t\tSystem.Type tt = tag.GetType();\n";
for $b (@a)
{
  next if $b =~ /^\s*$/ or $b =~ /^\s*\#/;
  
  my $flags = '';
  $b =~ s/^(\w+)\?//;
  $flags = $1 || '';
  
  next if ($flags =~ /h/);
  
  $out .= "\t\t\tif (tt == typeof(MetaphysicsIndustries.Build.$b)) return NodeType.$b;\n";
}
for $b (@w)
{
  next if $b =~ /^\s*$/ or $b =~ /^\s*\#/;
  
  my $flags = '';
  $b =~ s/^(\w+)\?//;
  $flags = $1 || '';
  
  next if ($flags =~ /h/);
  
  my $c = $b;
  $c =~ s/\`.*//g;
  #$c =~ s/^\?+//;
  $c =~ s/^[^\?]*\?//;
  
  $out .= "\t\t\tif (tt == typeof(${c}Wrapper)) return NodeType.$c;\n";
}
$out .= "\n";
$out .= "            Debug.Fail(\"Unknown NodeType\");\n";
$out .= "            return NodeType.Unknown;\n";
$out .= "        }\n";
$out .= "    }\n";
$out .= "}\n";
$out .= "\n";
$out .= "\n";
$out .= "\n\n";

open FILE, ">$outfile";
print FILE $out;
close FILE;


