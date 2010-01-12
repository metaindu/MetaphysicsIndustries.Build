using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build
{
    public partial class DecompilerJewel : MetaphysicsIndustries.Crystalline.CrystallineControl
    {
        public class Source
        {
            public Source(JewelElement jewelElement)
            {
                _receivers = new SourceReceiverNeighborCollection(this);
                _jewelElement = jewelElement;
            }

            private SourceReceiverNeighborCollection _receivers;
            public SourceReceiverNeighborCollection Receivers
            {
                get { return _receivers; }
            }

            private JewelElement _jewelElement;
            public JewelElement JewelElement
            {
                get { return _jewelElement; }
            }

        }
    }
}
