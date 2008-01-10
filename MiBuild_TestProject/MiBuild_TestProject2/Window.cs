

/*****************************************************************************
 *                                                                           *
 *  Window.cs                                                                *
 *  1 January 2008                                                           *
 *  Project: Unnamed Project                                                 *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;

namespace Stuff
{
	class Window
    {
		public Window()
		{
			_controls = new WindowControlParentChildrenCollection(this);
		}

		public virtual void Dispose()
		{
			Controls.Clear();
			Controls.Dispose();
		}

		public WindowControlParentChildrenCollection Controls
		{
			get
			{
				return _controls;
			}
		}

		public WindowControlParentChildrenCollection _controls;
    }

}

