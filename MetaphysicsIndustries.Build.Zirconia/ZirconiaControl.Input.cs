
/*****************************************************************************
 *                                                                           *
 *  ZirconiaControl.cs                                                      *
 *  10 January 2008                                                          *
 *  Project: Zirconia                                                        *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A specialized form of the Crystalline control that constructs Build      *
 *    projects.                                                              *
 *                                                                           *
 *  This file customizes response to user input.                             *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using MetaphysicsIndustries.Crystalline;
using MetaphysicsIndustries.Collections;
using MetaphysicsIndustries.Build.Ruby;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class ZirconiaControl : CrystallineControl
    {
        //note: these two are redundant; we might as well have 
        //_connectionManager and a bool _connecting
        bool _connecting = false;
        IConnectionManager _connectionManager = null;

        Pen _connectionPen = new Pen(Color.Gold, 2);
        Pen _connectionDashPen = new Pen(Color.Gold, 2);
        //ZirconiaPath _connectionPath = new ZirconiaPath(null);
        ZirconiaElementBase _connectionCandidate = null;

        //protected override void ProcessMouseDown(MouseEventArgs e)
        //{
        //    if (_connecting)
        //    {
        //    }
        //    else
        //    {
        //        base.ProcessMouseDown(e);
        //    }
        //}

        protected override void ProcessMouseMove(MouseEventArgs e)
        {
            if (_connecting && _connectionManager != null)
            {
                PointF docSpace = DocumentSpaceFromClientSpace(e.Location);

                ProcessMouseMoveForConnection(docSpace);
            }
            else
            {
                base.ProcessMouseMove(e);
            }
        }

        protected virtual void ProcessMouseMoveForConnection(PointF docSpace)
        {
            InvalidateConnectionLine();
            InvalidateRectFromPointsInDocument(GetConnectionManagerPoint(), docSpace);

            if (_connectionCandidate != null)
            {
                InvalidateRectFromElement(_connectionCandidate);
            }

            Set<Element> elems = GetElementsAtPoint(docSpace);

            if (elems.Count > 0)
            {
                ZirconiaElementBase zeb = null;
                foreach (Element elem in elems)
                {
                    if (elem is ZirconiaElementBase)
                    {
                        zeb = (ZirconiaElementBase)elem;
                        break;
                    }
                }

                if (zeb != null && _connectionManager.IsConnectableElement(zeb))
                {
                    _connectionCandidate = zeb;

                    InvalidateRectFromElement(_connectionCandidate);
                }
                else
                {
                    _connectionCandidate = null;
                }
            }
            else
            {
                _connectionCandidate = null;
            }

            InvalidateRectFromElement(_connectionManager.ContainingElement);
            InvalidateConnectionLine();
        }

        protected override void ProcessMouseUp(MouseEventArgs e)
        {
            if (_connecting)
            {
                FinishConnecting();
            }
            else
            {
                base.ProcessMouseUp(e);
            }
        }

        protected virtual void FinishConnecting()
        {
            //if (e.Button == MouseButtons.Left)
            //{
            if (_connectionCandidate != null)
            {
                _connectionManager.ConnectElement(_connectionCandidate);
            }
            //}

            _connectionCandidate = null;
            _connectionManager = null;
            _connecting = false;

            Invalidate();
        }

        protected override void ProcessMouseDoubleClick(MouseEventArgs e)
        {
            PointF docSpace = DocumentSpaceFromClientSpace(e.Location);
            ZirconiaElementBase elem = GetSelectedElementAtLocationInDocumentSpace(docSpace);

            if (elem is FlowchartElement)
            {
                CrystallineContainerForm form = new CrystallineContainerForm(new RubyControl());
                form.Size = new Size(512, 512);
                form.ShowDialog(this);
            }
            else
            {
                base.ProcessMouseDoubleClick(e);
            }
        }
    }
}


