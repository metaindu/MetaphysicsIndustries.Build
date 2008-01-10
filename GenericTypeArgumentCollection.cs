
/*****************************************************************************
 *                                                                           *
 *  GenericTypeArgumentCollection.cs                                         *
 *  29 December 2007                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A list of generic type arguments used to form constructed generic types. *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;
using System.ComponentModel;

namespace MetaphysicsIndustries.Build
{
    public class GenericTypeArgumentCollection : List<Type>//IList<Type>
    {
        //public GenericTypeArgumentCollection()
        //{
        //    _list = new List<Type>();
        //}

        //public void Dispose()
        //{
        //    Clear();
        //    if (_list != null)
        //    {
        //        _list.Clear();
        //        _list = null;
        //    }
        //}

        //public virtual void Insert(int index, Type item)
        //{
        //    //GtpcCancelEventArgs	e = new GtpcCancelEventArgs(item, index);
        //    //OnInserting(e);
        //    //if (!e.Cancel)
        //    //{
        //    _list.Insert(index, item);
        //    //    OnInserted(new GtpcEventArgs(item, index));
        //    //}
        //}

        //public virtual bool Contains(Type item)
        //{
        //    return _list.Contains(item);
        //}

        //public virtual void Clear()
        //{
        //    //CancelEventArgs	e = new CancelEventArgs();
        //    //OnClearing(e);
        //    //if (!e.Cancel)
        //    //{
        //    _list.Clear();
        //    //    OnCleared(new EventArgs());
        //    //}
        //}

        //public virtual bool Remove(Type item)
        //{
        //    //GtpcCancelEventArgs	e = new GtpcCancelEventArgs(item);
        //    //OnRemoving(e);
        //    //if (!e.Cancel)
        //    //{
        //    bool ret;
        //    ret = _list.Remove(item);
        //    //OnRemoved(new GtpcEventArgs(item));
        //    return ret;
        //    //}
        //    //return false;
        //}

        //public virtual IEnumerator<Type> GetEnumerator()
        //{
        //    return _list.GetEnumerator();
        //}

        //public virtual void Add(Type item)
        //{
        //    //GtpcCancelEventArgs	e = new GtpcCancelEventArgs(item);
        //    //OnAdding(e);
        //    //if (!e.Cancel)
        //    //{
        //    _list.Add(item);
        //    //    OnAdded(new GtpcEventArgs(item));
        //    //}
        //}

        //public virtual void CopyTo(Type[] array, int arrayIndex)
        //{
        //    _list.CopyTo(array, arrayIndex);
        //}

        //public virtual void RemoveAt(int index)
        //{
        //    //Type	item = _list[index];
        //    //GtpcCancelEventArgs	e = new GtpcCancelEventArgs(item, index);
        //    //OnRemovingAt(e);
        //    //if (!e.Cancel)
        //    //{
        //    _list.RemoveAt(index);
        //    //    OnRemovedAt(new GtpcEventArgs(item, index));
        //    //}
        //}

        //public virtual int IndexOf(Type item)
        //{
        //    return _list.IndexOf(item);
        //}

        //public virtual bool IsReadOnly
        //{
        //    get
        //    {
        //        return false;
        //    }
        //}

        //public virtual int Count
        //{
        //    get
        //    {
        //        return _list.Count;
        //    }
        //}

        //public virtual Type this[int index]
        //{
        //    get
        //    {
        //        return _list[index];
        //    }
        //    set
        //    {
        //        //Type	prevItem = _list[index];
        //        //GtpcSetCancelEventArgs e = new GtpcSetCancelEventArgs(value, prevItem, index);
        //        //OnSetting(e);
        //        //if (!e.Cancel)
        //        //{
        //        _list[index] = value;
        //        //    OnSetted(new GtpcSetEventArgs(value, prevItem, index));
        //        //}
        //    }
        //}

        ////public  event GtpcEventHandler Removed;

        ////public  event GtpcSetCancelEventHandler Setting;

        ////public  event GtpcCancelEventHandler RemovingAt;

        ////public  event GtpcCancelEventHandler Adding;

        ////public  event GtpcEventHandler Added;

        ////public  event GtpcEventHandler RemovedAt;

        ////public  event EventHandler Cleared;

        ////public  event GtpcCancelEventHandler Removing;

        ////public  event GtpcEventHandler Inserted;

        ////public  event GtpcSetEventHandler Setted;

        ////public  event GtpcCancelEventHandler Inserting;

        ////public  event CancelEventHandler Clearing;

        ////protected virtual void OnClearing(CancelEventArgs e)
        ////{
        ////    if (Clearing != null)
        ////    {
        ////        Clearing(this, e);
        ////    }
        ////}

        ////protected virtual void OnInserted(GtpcEventArgs e)
        ////{
        ////    if (Inserted != null)
        ////    {
        ////        Inserted(this, e);
        ////    }
        ////}

        ////protected virtual void OnRemoving(GtpcCancelEventArgs e)
        ////{
        ////    if (Removing != null)
        ////    {
        ////        Removing(this, e);
        ////    }
        ////}

        ////protected virtual void OnRemovingAt(GtpcCancelEventArgs e)
        ////{
        ////    if (RemovingAt != null)
        ////    {
        ////        RemovingAt(this, e);
        ////    }
        ////}

        //System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        //{
        //    return GetEnumerator();
        //}

        ////protected virtual void OnSetting(GtpcSetCancelEventArgs e)
        ////{
        ////    if (Setting != null)
        ////    {
        ////        Setting(this, e);
        ////    }
        ////}

        ////protected virtual void OnAdding(GtpcCancelEventArgs e)
        ////{
        ////    if (Adding != null)
        ////    {
        ////        Adding(this, e);
        ////    }
        ////}

        ////protected virtual void OnAdded(GtpcEventArgs e)
        ////{
        ////    if (Added != null)
        ////    {
        ////        Added(this, e);
        ////    }
        ////}

        ////protected virtual void OnRemovedAt(GtpcEventArgs e)
        ////{
        ////    if (RemovedAt != null)
        ////    {
        ////        RemovedAt(this, e);
        ////    }
        ////}

        ////protected virtual void OnCleared(EventArgs e)
        ////{
        ////    if (Cleared != null)
        ////    {
        ////        Cleared(this, e);
        ////    }
        ////}

        ////protected virtual void OnSetted(GtpcSetEventArgs e)
        ////{
        ////    if (Setted != null)
        ////    {
        ////        Setted(this, e);
        ////    }
        ////}

        ////protected virtual void OnRemoved(GtpcEventArgs e)
        ////{
        ////    if (Removed != null)
        ////    {
        ////        Removed(this, e);
        ////    }
        ////}

        ////protected virtual void OnInserting(GtpcCancelEventArgs e)
        ////{
        ////    if (Inserting != null)
        ////    {
        ////        Inserting(this, e);
        ////    }
        ////}

        //private List<Type> _list;
    }
}
