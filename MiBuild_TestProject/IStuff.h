
/*****************************************************************************
 *                                                                           *
 *  IStuff.h                                                                 *
 *  31 March 2007                                                            *
 *  Project: Unnamed Project                                                 *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *****************************************************************************/


#pragma once



namespace MetaIndu { 
;



public interface class IStuff
{

public:

	void DoStuff(Object^ what, int times);

	property Object^ Thing
	{
		Object^ get(void);
	}

};



} 


