

/*****************************************************************************
 *                                                                           *
 *  Orko.cs                                                                  *
 *  20 September 2007                                                        *
 *  Project: Unnamed Project                                                 *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *****************************************************************************/

namespace Kekussos
{
	class Orko
    {
		public System.Drawing.Color Color
		{
			get
			{
				return this._color;
			}
		}

		public event System.EventHandler TheOrkoEvent;

		public System.Drawing.Color _color;

    }

}

