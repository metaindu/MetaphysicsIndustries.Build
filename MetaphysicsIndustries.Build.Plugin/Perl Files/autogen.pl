
BEGIN
{
	push @INC, 'C:\\Program Files\\Sambar63\\docs\\';
}

use izrik;
use build;

open STDERR, ">&STDOUT";

@list2 = ();
@list2 = qw(
			TypeSelectionEditor.GetProject.pl
			TypeSelectionForm.SetupSimpleTypeLists.pl
			MyEditor.GenerateChildNode.pl
			MyEditor.treeView1_AfterSelect.pl
			MyEditor.SyncTreeToProject.pl
			MyEditor.SetupMenus.pl
			MyEditor.AddNodeToNode.pl

			);

@list = qw(	
			MyEditor.CalcNodeType.pl
			NodeComparer.pl
			NodeType.pl
			MyEditor.treeView1_AfterLabelEdit.pl
			MyEditor.treeView1_MouseUp.pl
			wrapper_classes.pl
			MyEditor.UpdatePropertyBrowser.pl
			MyEditor.Hydra.pl
			);

print "__BEGINAUTOGEN__\n";
#print join"\n", @list;
print "\n\n";

print "checking syntax\n";
for $file (@list)
{
  print "system \"perl -Wc \\\"..\\..\\Perl files\\$file\\\" \"\n";
  system "perl -Wc \"..\\..\\Perl files\\$file\" ";
  print "\n";
}

#system'cd';

for $file (@list)
{
  #print " # $file \n";
  open FILE, "..\\..\\Perl files\\$file" or die "Can't open \"..\\..\\Perl Files\\$file\": $!\n";
  $line = '';
  while (defined($line) and $line !~ /^\s*\#/) { $line = <FILE>; }
  close FILE;
  #print "$line\n";
  if ((!defined($line)) or length($line) < 1) { $line = '' }
  $line =~ s/^\s*\#\s*//g;
  $a = '';
  if (defined($line) and length($line) > 0)
  {
    open FILE, $line;
    $a = join'',(<FILE>);
    close FILE;
  }
  #print length $a;
  #print "\n";
  #do "..\\..\\Perl files\\$file";
  open FILE, "..\\..\\Perl files\\$file";
  $content = maybe(join'',(<FILE>));
  #print "$content\n\n";
  $! = 0; @! = ();
  print "$file: ".length($content)."\n";
  #print "content=$content\n";
  $ret = (eval $content) || 'nothing';
  if (length $!) { print "ERROR: $!\n"; }
  if (scalar(@!) > 0) { print join"\n",@!; }
  print "ok: return $ret\n";
}

print "\n\n";
print "__ENDAUTOGEN__\n";

