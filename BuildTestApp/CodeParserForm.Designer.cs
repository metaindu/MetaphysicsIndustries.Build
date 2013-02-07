namespace MetaphysicsIndustries.Build.TestApp
{
    partial class CodeParserForm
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
            this._parseButton = new System.Windows.Forms.Button();
            this._codeTextBox = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // _parseButton
            // 
            this._parseButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this._parseButton.Location = new System.Drawing.Point(205, 238);
            this._parseButton.Name = "_parseButton";
            this._parseButton.Size = new System.Drawing.Size(75, 23);
            this._parseButton.TabIndex = 0;
            this._parseButton.Text = "Parse...";
            this._parseButton.UseVisualStyleBackColor = true;
            this._parseButton.Click += new System.EventHandler(this._parseButton_Click);
            // 
            // _codeTextBox
            // 
            this._codeTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this._codeTextBox.Location = new System.Drawing.Point(12, 12);
            this._codeTextBox.Multiline = true;
            this._codeTextBox.Name = "_codeTextBox";
            this._codeTextBox.Size = new System.Drawing.Size(268, 220);
            this._codeTextBox.TabIndex = 1;
            // 
            // CodeParserForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(292, 273);
            this.Controls.Add(this._codeTextBox);
            this.Controls.Add(this._parseButton);
            this.Name = "CodeParserForm";
            this.Text = "CodeParserForm";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button _parseButton;
        private System.Windows.Forms.TextBox _codeTextBox;
    }
}