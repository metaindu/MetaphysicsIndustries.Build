
/*****************************************************************************
 *                                                                           *
 *  Thing.h                                                                  *
 *  6 March 2007                                                             *
 *  Project:                                                                 *
 *  Written By:                                                              *
 *  Copyright © 2007                                                         *
 *                                                                           *
 *****************************************************************************/

#pragma once



namespace MetaphysicsIndutries { namespace Build { 
;



public ref class Thing
{

public:

	Void DoStuff(void);

	property Object^ Name
	{
		Object^ get(void);
		//Void set(Object^);
	}
	property Object^ Number
	{
		Object^ get(void);
	}

	Object^	_name;
	Object^	_number;

};



} } 



