
/*****************************************************************************
 *                                                                           *
 *  StuffImpl.h                                                              *
 *  31 March 2007                                                            *
 *  Project: Unnamed Project                                                 *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *****************************************************************************/


#pragma once



namespace MetaIndu { 
;



public ref class StuffImpl
{

public:

	void DoStuff(Object^ what, int times);

	property Object^ Thing
	{
		Object^ get(void);
	}

private:

	Object^	_thing;

};



} 



