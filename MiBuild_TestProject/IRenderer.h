
/*****************************************************************************
 *                                                                           *
 *  IRenderer.h                                                              *
 *  25 June 2007                                                             *
 *  Project: Unnamed Project                                                 *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *****************************************************************************/


#pragma once



namespace StoneMason { namespace MetaphysicsIndustries { 
;



public interface class IRenderer
{

public:

	void Render(void);

	property Object^ RenderMode
	{
		Object^ get(void);
		void set(void);
	}

	event EventHandler^ RenderingComplete
	{
		void add(void);
		void remove(void);
		void raise(void);
	}

};



} } 


