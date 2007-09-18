
/*****************************************************************************
 *                                                                           *
 *  ThisIsAnInterface.h                                                      *
 *  24 March 2007                                                            *
 *  Project: Unnamed Project                                                 *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries Inc.                             *
 *                                                                           *
 *****************************************************************************/


#pragma once



namespace UnnamedNamespace { 
;



public interface class ThisIsAnInterface
{

public:

	void UnnamedMethod(ThisIsAClass^ param0, int param1);

	property Object^ UnnamedProperty
	{
		Object^ get(void);
		void set(void);
	}

	event EventHandler^ UnnamedEvent
	{
		void add(void);
		void remove(void);
		void raise(void);
	}

};



} 


