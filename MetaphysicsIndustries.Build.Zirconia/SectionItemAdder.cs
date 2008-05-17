using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public abstract class SectionItemAdder<TSection, TElement> : ItemAdder<TSection, TSection, TElement>
        where TSection : ProjectElement
        where TElement : ZirconiaElement<TSection>, new()
    {
        public SectionItemAdder(ICollectionValueManager<TSection> valueManager)
            : base(valueManager)
        {
        }
    }

    public abstract class ItemAdder<TSection, TItem, TElement> : ItemAdderBase
        where TSection : ProjectElement
        where TItem : TSection
        where TElement : ZirconiaElement<TItem>, new()
        //where TManager : ProjectElement
        //where TSubElement : ZirconiaElement<TManager>
    {
        public ItemAdder(ICollectionValueManager<TSection> valueManager)
        {
            if (valueManager == null) { throw new ArgumentNullException("valueManager"); }
            _valueManager = valueManager;
        }
        private IValueManager<TSection> _valueManager;

        public override ZirconiaElementBase CreateElementInSection(ElementSectionBase section)
        {
            TElement elem = new TElement();
            ZirconiaSubElement<TSection> sub = new ZirconiaSubElement<TSection>(section.SubElements.Count.ToString(), _valueManager, null);

            section.SubElements.Add(sub);

            sub.SetElement(elem, elem.ProjectElement);

            return elem;
        }

        //public virtual ZirconiaElementBase CreateElementForSingleItem(IValueManager
    }
}
