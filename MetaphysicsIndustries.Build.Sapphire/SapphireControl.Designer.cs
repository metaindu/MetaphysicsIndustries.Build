using System.Windows.Forms;
namespace MetaphysicsIndustries.Build.Sapphire
{
    partial class SapphireControl
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.SuspendLayout();
            // 
            // saveFileDialog1
            // 
            this.saveFileDialog1.Filter = "Sapphire Files (*.sap)|*.sap|All Files (*.*)|*.*";
            // 
            // SapphireControl
            // 
            this.Name = "SapphireControl";
            this.ResumeLayout(false);
        }

        private SaveFileDialog saveFileDialog1;

        #endregion
    }
}
