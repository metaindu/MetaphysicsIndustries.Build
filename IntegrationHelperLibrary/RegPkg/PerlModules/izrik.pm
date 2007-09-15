#!/usr/bin/perl

#izrik.pm module v 1.0
#by Richard Sartor
#version date: Wednesday 7 June 2006 12:46:31

package izrik;
use Exporter 'import'; # gives you Exporter's import() method directly
@EXPORT = qw(clean clean2 getdebug setdebug cleardebug debug 
               makehex unmakehex process_path get_path print_tree
               output_tree output_tree2 maybe cull keep makedate);  # symbols exported

use CGI ();

$g_debug = 0;

sub clean
{
  if (scalar(@_) > 0)
  {
    return CGI::escapeHTML(join'',@_);
  }
  return '';
}

sub clean2
{
  if (scalar(@_) > 0)
  {
    return CGI::escape(join'',@_);
  }
  return '';
}

sub getdebug
{
  return $g_debug;
}

sub setdebug
{
  $g_debug = shift || 1;
}

sub cleardebug
{
  $g_debug = shift || '';
}

sub debug
{
  if (getdebug)
  {
    my $out = "@_";
    my $c = 0;
    if ($out =~ /(?:\n(?:\r?))$/)
    {
      $c = 1;
    }
    if ($c)
    {
      chomp $out;
    }
    print "<pre>";
    print $out;
    print "</pre>";
    if ($c)
    {
      print "\n";
    }
  }
}

sub makehex
{
  my $str = join'',(splice @_);
  return (undef) if (!length($str));
  my $out = '';
  for my $a (split//,$str) { $out .= sprintf("%.2X", ord ($a)) }
  return $out;
}

sub unmakehex
{
  my $str = join'',(splice @_);
  return (undef) if (!length($str));
  return (undef) if $str =~ /[^0-9a-zA-Z]/i;
  my $out = '';
  for my $a (split/(..)/,$str) { next unless $a; $out .= chr (hex($a)); }
  return $out;
}
sub process_path
{
  my $a = shift;
  my $drive;
  $a =~ s/^(\w\:)//;
  $drive = $1 || '';
  $a =~ s/[^-\w\.\(\)\!\~\+\=\[\]\{\}\\\/\,\;\ ]//g;
  $a =~ s/[\\\/]+/\//g;
  $a =~ s/\/\.\//\//g;
  $a =~ s/^\.\///;
  while ($a =~ s/(?:(?<=\/)|^)(?:(?:(?:\.?)[^\.][^\/]*)|(?:\.\.[^\/]+))\/\.\.(?:\/|$)//g) { }
  $a = "$drive$a";

  return $a;
}

sub get_path
{
  my $a;
  $a = shift;
  $a =~ s/[\\\/]+/\\/g;
  $a =~ s/[\\\/]+$//;
  $a =~ s/[^\\\/]*$//;
  return $a;
}

sub print_tree
{
  my $a = shift || '';
  my $r = ref($a) || '';

  my $s = shift || '';
  my $cleans = clean($s);

  if ($r eq 'SCALAR')
  {
    print $cleans.clean('$')."\n";
#    print $cleans."SCALAR\n";
    print_tree($$a, "$s ");
  }
  elsif ($r eq 'ARRAY')
  {
    print $cleans.clean('@')."\n";
#    print $cleans."ARRAY\n";
    for my $b (@$a)
    {
      print_tree($b, "$s ");
    }
  }
  elsif ($r eq 'HASH')
  {
    print $cleans.clean('%')."\n";
#    print $cleans."HASH\n";
    for my $b (sort keys %$a)
    {
      print "$cleans ".clean($b)."=\n";
      print_tree($a->{$b}, "$s  ");
    }
  }
  elsif ($r)
  {
    print $cleans."ref=".clean($$a)."\n";
  }
  else
  {
#    print clean($s)."VALUE\n";
    print clean($s).clean($a)."\n";;
  }
}

sub output_tree
{
  my $a = shift || '';
  my $r = ref($a) || '';

  my $s = shift || '';

  my $out = '';
  if ($r eq 'SCALAR')
  {
    $out .= "$s\$\n";
#    $out .= "${s}SCALAR\n";
    $out .= output_tree($$a, "$s ");
  }
  elsif ($r eq 'ARRAY')
  {
    $out .= "$s\@\n";
#    $out .= "${s}ARRAY\n";
    for my $b (@$a)
    {
      $out .= output_tree($b, "$s ");
    }
  }
  elsif ($r eq 'HASH')
  {
    $out .= "$s\%\n";
#    $out .= "${s}HASH\n";
    for my $b (sort keys %$a)
    {
      $out .= "$s $b=\n";
      $out .= output_tree($a->{$b}, "$s  ");
    }
  }
  elsif ($r)
  {
    $out .= "${s}ref=".($$a)."\n";
  }
  else
  {
#    $out .= "${s}VALUE\n";
    $out .= "$s$a\n";;
  }
  
  return $out;
}

sub output_tree2
{
  my $a = shift || '';
  my $r = ref($a) || '';
  my $s = shift || '';
  
  my $out = '';
  if ($r eq 'SCALAR')
  {
  }
  elsif ($r eq 'ARRAY')
  {
    for my $i (0..@$a-1)
    {
      $out .= output_tree2($$a[$i], "${s}[$i]");
    }
  }
  elsif ($r eq 'HASH')
  {
    for my $b (sort keys %$a)
    {
      $out .= output_tree2($a->{$b}, "$s\{\'$b\'\}");
    }
  }
  elsif ($r)
  {
    $out .= "${s}\\=".($$a)."\n";
  }
  else
  {
    $out .= "$s=$a\n";
  }
  
  return $out;
}

sub maybe
{
  my $a;
  for $a (@_)
  {
    return $a if defined $a;
  }
  return '';
}

sub keep
{
  my $regex = shift;

  my @a;

  for (@_) { push @a, $_ if /$regex/ }

  return @a;
}

sub cull
{
  my $regex = shift;

  my @a;

  for (@_) { push @a, $_ unless /$regex/ }

  return @a;
}

sub makedate
{
  my $time = shift || time;
  my @months = qw(January February March April May June July August September October November December);
  my @days = qw(Sunday Monday Tuesday Wednesday Thursday Friday Saturday);

  my $format = '%02i/%02i/%04i/%02i:%02i:%02i';
  my @times = (localtime($time))[4,3,5,2,1,0];
  $times[0]++;
  $times[2]+=1900;
  my $out = sprintf($format, @times);

  return $out;
}



1;
