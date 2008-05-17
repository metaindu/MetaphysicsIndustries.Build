using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using MetaphysicsIndustries.Serialization;

namespace MetaphysicsIndustries.Build.Ruby
{
    public partial class FlowCharterForm : Form
    {
        public FlowCharterForm()
        {
            InitializeComponent();
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
            //if (openFileDialog1.ShowDialog(this) == DialogResult.OK)
            //{
            //    Deserializer des = new Deserializer(openFileDialog1.FileName);
            //    SaveFile sf = (SaveFile)des.Deserialize();
            //    sf.Load(flowCharterControl1);
            //}
        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
            //if (saveFileDialog1.ShowDialog(this) == DialogResult.OK)
            //{
            //    Serializer ser = new Serializer();
            //    SaveFile sf = new SaveFile(flowCharterControl1);
            //    ser.Serialize(sf);
            //    ser.WriteContentsToFile(saveFileDialog1.FileName);
            //}
        }


    }
}