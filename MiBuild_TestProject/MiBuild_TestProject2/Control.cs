

/*****************************************************************************
 *                                                                           *
 *  Control.cs                                                               *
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
	class Control
    {
		public virtual void Dispose()
		{
			ParentWindow = null;
		}

		public Window ParentWindow
		{
			get
			{
				return _parentWindow;
			}
			set
			{
				if (_parentWindow != value)
				{
					if (_parentWindow != null)
					{
						_parentWindow.Controls.Remove(this);
					}
					_parentWindow = value;
					if (_parentWindow != null)
					{
						_parentWindow.Controls.Add(this);
					}
				}
			}
		}

		public Window _parentWindow;
    }

}

