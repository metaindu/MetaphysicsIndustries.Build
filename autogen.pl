#
# autogen - automated source code generation utility
# by Richard Sartor
# Copyright © 2007 Metaphysics Industries, Inc.
#
# See autogen.txt for a description of the input format.
#



open STDERR, ">&STDOUT";		#redirect STDERR to output window

print "__BEGINAUTOGEN__\n";

print "args:".(join',',@ARGV)."\n";
%ARGV = map { ($_, 1) } @ARGV;
local $force = 0;
if (exists $ARGV{'--force'})
{
  $force = 1;
}

#comment out this line if you're doing a C++ project. it's only for C# projects
#chdir "..\\..\\Perl Files" or die "ERROR: Can't change directory: $!\n";

open FILE, "autogen.txt" or die "ERROR: Can't open \"autogen.txt\": $!\n";
@jobs = ();
for $line (<FILE>)
{
  chomp $line;
  if ($line !~ /^\#/ and $line !~ /^\s*$/)
  {
    push @jobs, $line;
  }
}
close FILE;

for $job (@jobs)
{
  next if $job =~ /^\#/ or $job =~ /^\s*$/;
  
  my $script;
  my $input;
  my $output;
  my $c;
  
  ($script, $input, $output) = ((split/`/,$job), '', '', '');
  
  next unless length $script;# and length $output;
  unless (-e $script)
  {
    print "ERROR: Could not find script file \"$script\"\n";
    next;
  }
  my @infiles = split/\|/,$input;
  my @outfiles = split/\|/,$output;
  
  #print "in:".scalar(@infiles)."\nout:".scalar(@outfiles)."\n";

  if (@infiles > 0 and @outfiles > 0)
  {
    #next if (@outfiles <= 0);
    
    my $infile;
    $c = 0;
    for $infile (@infiles)
    {
      unless (-e $infile)
      {
        print "ERROR: Could not find input file \"$infile\"\n";
        $c = 1;
        last;
      }
    }
    next if $c;
    
    $c = 0;
    my $outfile;
    for $outfile (@outfiles)
    {
      unless (-e $outfile)
      {
        $c = 1;
        last;
      }
    }
    
    unless ($c)
    {
      my $minoutfiletime = (stat($outfiles[0]))[9];
      print "\$minoutfiletime = $minoutfiletime\n";
      print "\$outfiles[0] = $outfiles[0]\n";
      print "stat \$outfile[0] = ".(join'`',(stat($outfiles[0])))."\n";
      for $outfile (@outfiles)
      {
        my $outfiletime = (stat $outfile)[9];
        if ($outfiletime < $minoutfiletime)
        {
          $minoutfiletime = $outfiletime;
        }
      }
    
      next if $minoutfiletime > (stat $script)[9];
      for $infile (@infiles)
      {
        if ($minoutfiletime < (stat $infile)[9])
        {
          $c = 1;
          last;
        }
      }
    }
    
    next unless ($c or $force);
  }
  
  exec_script($script, scalar(@infiles), @infiles, @outfiles);
    
}

sub exec_script
{
  local $content;
  local $script = shift;
  my $numinfiles = shift;
  local @infiles = ();
  local @outfiles = ();
  local $force = $force;
  
  @infiles = splice @_, 0, $numinfiles;
  @outfiles = splice @_;

  print "$script ===\n";
  open FILE, $script or die "Can't open script \"$script\": $!\n";
  $content = join'',(<FILE>);
  close FILE;
  
  #print "exec_script: $script\n";
  
  eval $content;
  #print "ERROR: $!\n" if length $! > 0;
  #print "ERROR: ".(join"\nERROR: ",@!)."\n" if @! > 0;
}



#print "\n\n";
print "__ENDAUTOGEN__\n";



