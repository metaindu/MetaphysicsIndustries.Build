
BEGIN
{
  push @INC, '..\\..\\PerlModules';
}

use izrik;

open FILE, 'MyEditor.Hydra.pl.txt' or die "Can't open the file: $!\n";
@lines = (<FILE>);
close FILE;

@counts = ();

for $i (0..@lines-1)
{
  $line = $lines[$i];
  chomp $line;
  $lines[$i] = $line;
  $line =~ s/^\s+//;
  next if $line =~ /^#/ or $line eq '';

  $counts[$i] = [ map { length || 1 } split /`/, $line ];
}

#print output_tree2( { counts => \@counts } );

@maxs = ();

sub max
{
  my $x = shift || 0;
  my $y = shift || 0;
  return $x >= $y ? $x : $y;
}

for $i (0..@lines-1)
{
  $counts = $counts[$i] || next;
  @cc = @{$counts[$i]};
  for $x (0..@cc-1)
  {
    $maxs[$x] = max($maxs[$x], $cc[$x]) || 1;
  }
}


print "maxs = ".(join'`',@maxs);
print "\n";

for $i (0..@lines-1)
{
  $line = $lines[$i];
  chomp $line;
  $line =~ s/^\s+//;
  next if $line =~ /^#/ or $line eq '';

  @line = split/`/,$line;
  for $x (0..@line-1)
  {
    $part = $line[$x];
    $q = $maxs[$x] || 1;

#    print "x = $x\n";
#    print "q = $q\n";
#    print "=$part=\n";
    $part = sprintf('%-'.$q.'s', $part);
#    print "=$part=\n";
#    print "\n";
    $line[$x] = $part;
  }
  $line = join' ` ',@line;
  
  $lines[$i] = $line;
}

open FILE,'>MyEditor.Hydra.2.pl.txt';
print FILE join"\n", @lines;
close FILE;
