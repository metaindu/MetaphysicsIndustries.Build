namespace MetaphysicsIndustries.Build
{
    partial class ParameterEditorForm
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
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this._nameTextBox = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this._noModifierRadio = new System.Windows.Forms.RadioButton();
            this._outModifierRadio = new System.Windows.Forms.RadioButton();
            this._refModifierRadio = new System.Windows.Forms.RadioButton();
            this.SuspendLayout();
            // 
            // textBox1
            // 
            this.textBox1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.textBox1.Location = new System.Drawing.Point(53, 14);
            this.textBox1.Name = "textBox1";
            this.textBox1.ReadOnly = true;
            this.textBox1.Size = new System.Drawing.Size(146, 20);
            this.textBox1.TabIndex = 0;
            // 
            // button1
            // 
            this.button1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button1.Location = new System.Drawing.Point(205, 12);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 1;
            this.button1.Text = "Choose...";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.chooseButton_Click);
            // 
            // textBox2
            // 
            this._nameTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this._nameTextBox.Location = new System.Drawing.Point(53, 41);
            this._nameTextBox.Name = "textBox2";
            this._nameTextBox.Size = new System.Drawing.Size(227, 20);
            this._nameTextBox.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 17);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(31, 13);
            this.label1.TabIndex = 3;
            this.label1.Text = "Type";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 44);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(35, 13);
            this.label2.TabIndex = 4;
            this.label2.Text = "Name";
            // 
            // button2
            // 
            this.button2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.button2.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.button2.Location = new System.Drawing.Point(124, 94);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(75, 23);
            this.button2.TabIndex = 5;
            this.button2.Text = "OK";
            this.button2.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            this.button3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.button3.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.button3.Location = new System.Drawing.Point(205, 94);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(75, 23);
            this.button3.TabIndex = 6;
            this.button3.Text = "Cancel";
            this.button3.UseVisualStyleBackColor = true;
            // 
            // _noModifierRadio
            // 
            this._noModifierRadio.AutoSize = true;
            this._noModifierRadio.Location = new System.Drawing.Point(53, 67);
            this._noModifierRadio.Name = "_noModifierRadio";
            this._noModifierRadio.Size = new System.Drawing.Size(78, 17);
            this._noModifierRadio.TabIndex = 7;
            this._noModifierRadio.TabStop = true;
            this._noModifierRadio.Text = "No modifier";
            this._noModifierRadio.UseVisualStyleBackColor = true;
            // 
            // _outModifierRadio
            // 
            this._outModifierRadio.AutoSize = true;
            this._outModifierRadio.Location = new System.Drawing.Point(137, 67);
            this._outModifierRadio.Name = "_outModifierRadio";
            this._outModifierRadio.Size = new System.Drawing.Size(40, 17);
            this._outModifierRadio.TabIndex = 8;
            this._outModifierRadio.TabStop = true;
            this._outModifierRadio.Text = "out";
            this._outModifierRadio.UseVisualStyleBackColor = true;
            // 
            // _refModifierRadio
            // 
            this._refModifierRadio.AutoSize = true;
            this._refModifierRadio.Location = new System.Drawing.Point(183, 67);
            this._refModifierRadio.Name = "_refModifierRadio";
            this._refModifierRadio.Size = new System.Drawing.Size(37, 17);
            this._refModifierRadio.TabIndex = 9;
            this._refModifierRadio.TabStop = true;
            this._refModifierRadio.Text = "ref";
            this._refModifierRadio.UseVisualStyleBackColor = true;
            // 
            // ParameterEditorForm
            // 
            this.AcceptButton = this.button2;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.button3;
            this.ClientSize = new System.Drawing.Size(292, 129);
            this.Controls.Add(this._refModifierRadio);
            this.Controls.Add(this._outModifierRadio);
            this.Controls.Add(this._noModifierRadio);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this._nameTextBox);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.textBox1);
            this.MinimumSize = new System.Drawing.Size(300, 156);
            this.Name = "ParameterEditorForm";
            this.Text = "ParameterEditorForm";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox _nameTextBox;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.RadioButton _noModifierRadio;
        private System.Windows.Forms.RadioButton _outModifierRadio;
        private System.Windows.Forms.RadioButton _refModifierRadio;
    }
}