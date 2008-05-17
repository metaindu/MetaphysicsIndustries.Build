# ..\..\Perl files\NodeTypes.txt

#note:	above list excludes interlinking ChildrenCollections and enums

BEGIN
{
	push @INC, '..\\..\\..\\PerlModules';
}

use build;

$datafile = "..\\..\\Perl files\\NodeTypes.txt";
$datatime = (stat $datafile)[9];
$infile = "..\\..\\Perl files\\$file";
$outfile = "..\\..\\NodeType.cs";
$intime = (stat $infile)[9];
$outtime = (stat $outfile)[9];
if ($intime <= $outtime and $datatime <= $outtime)
{
  print "up to date.\n";
  return 1;
}

@a = sort split /[\r\n]+/,$a;

#NodeType

$out = '';

$out .= "//\n";
$out .= "// NodeType.cs\n";
$out .= "//\n";
$out .= "\n";
$out .= "using System;\n";
$out .= "\n";
$out .= "namespace MetaphysicsIndustries.Build.ZirconiaTreeControl\n";
$out .= "{\n";
$out .= "    public enum NodeType\n";
$out .= "    {\n";
$out .= "\t\tUnknown,\n\n";
for $b (@a)
{
  next if $b =~ /^\s*$/ or $b =~ /^\s*\#/;
  
  my $flags = '';
  $b =~ s/^(\w+)\?//;
  $flags = $1 || '';
  
  #next if ($flags =~ /h/);
  
  $out .= "\t\t$b,\n";
}
$out .= "\n";
$out .= "    };\n";
$out .= "}\n";
$out .= "\n\n";

open FILE, ">$outfile";
print FILE $out;
close FILE;


