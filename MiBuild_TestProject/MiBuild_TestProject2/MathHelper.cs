

/*****************************************************************************
 *                                                                           *
 *  MathHelper.cs                                                            *
 *  22 December 2007                                                         *
 *  Project: Unnamed Project                                                 *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *****************************************************************************/

using System;
namespace Utilities
{
	class MathHelper
    {
		public void PrintNumbers(Single[] numbersToPrint, float limit, int count)
		{
			int index;

			for (index = 0; index < count; index++)
			{
				if (numbersToPrint[index] >= count)
				{
					this.PrintSingleNumber();
				}
			}
		}
		public void PrintSingleNumber(float number)
		{
		}

    }

}

