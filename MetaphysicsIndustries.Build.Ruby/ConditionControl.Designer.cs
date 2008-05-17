namespace MetaphysicsIndustries.Build.Ruby
{
    partial class ConditionControl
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.conditionTypeComboBox = new System.Windows.Forms.ComboBox();
            this.leftVariableNameComboBox = new System.Windows.Forms.ComboBox();
            this.rightVariableNameComboBox = new System.Windows.Forms.ComboBox();
            this.valueTextBox = new System.Windows.Forms.TextBox();
            this.variableRadioButton = new System.Windows.Forms.RadioButton();
            this.valueRadioButton = new System.Windows.Forms.RadioButton();
            this.SuspendLayout();
            // 
            // conditionTypeComboBox
            // 
            this.conditionTypeComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.conditionTypeComboBox.FormattingEnabled = true;
            this.conditionTypeComboBox.Items.AddRange(new object[] {
            "==",
            "!=",
            "<",
            "<=",
            ">",
            ">=",
            " "});
            this.conditionTypeComboBox.Location = new System.Drawing.Point(130, 16);
            this.conditionTypeComboBox.Name = "conditionTypeComboBox";
            this.conditionTypeComboBox.Size = new System.Drawing.Size(48, 21);
            this.conditionTypeComboBox.TabIndex = 1;
            // 
            // leftVariableNameComboBox
            // 
            this.leftVariableNameComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.leftVariableNameComboBox.FormattingEnabled = true;
            this.leftVariableNameComboBox.Location = new System.Drawing.Point(3, 16);
            this.leftVariableNameComboBox.Name = "leftVariableNameComboBox";
            this.leftVariableNameComboBox.Size = new System.Drawing.Size(121, 21);
            this.leftVariableNameComboBox.TabIndex = 0;
            // 
            // rightVariableNameComboBox
            // 
            this.rightVariableNameComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.rightVariableNameComboBox.FormattingEnabled = true;
            this.rightVariableNameComboBox.Location = new System.Drawing.Point(204, 3);
            this.rightVariableNameComboBox.Name = "rightVariableNameComboBox";
            this.rightVariableNameComboBox.Size = new System.Drawing.Size(121, 21);
            this.rightVariableNameComboBox.TabIndex = 4;
            // 
            // valueTextBox
            // 
            this.valueTextBox.Location = new System.Drawing.Point(204, 30);
            this.valueTextBox.Name = "valueTextBox";
            this.valueTextBox.Size = new System.Drawing.Size(121, 20);
            this.valueTextBox.TabIndex = 5;
            // 
            // variableRadioButton
            // 
            this.variableRadioButton.AutoSize = true;
            this.variableRadioButton.Location = new System.Drawing.Point(184, 6);
            this.variableRadioButton.Name = "variableRadioButton";
            this.variableRadioButton.Size = new System.Drawing.Size(14, 13);
            this.variableRadioButton.TabIndex = 2;
            this.variableRadioButton.TabStop = true;
            this.variableRadioButton.UseVisualStyleBackColor = true;
            this.variableRadioButton.CheckedChanged += new System.EventHandler(this.variableRadioButton_CheckedChanged);
            // 
            // valueRadioButton
            // 
            this.valueRadioButton.AutoSize = true;
            this.valueRadioButton.Location = new System.Drawing.Point(184, 33);
            this.valueRadioButton.Name = "valueRadioButton";
            this.valueRadioButton.Size = new System.Drawing.Size(14, 13);
            this.valueRadioButton.TabIndex = 3;
            this.valueRadioButton.TabStop = true;
            this.valueRadioButton.UseVisualStyleBackColor = true;
            this.valueRadioButton.CheckedChanged += new System.EventHandler(this.valueRadioButton_CheckedChanged);
            // 
            // ConditionControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.valueRadioButton);
            this.Controls.Add(this.variableRadioButton);
            this.Controls.Add(this.valueTextBox);
            this.Controls.Add(this.rightVariableNameComboBox);
            this.Controls.Add(this.leftVariableNameComboBox);
            this.Controls.Add(this.conditionTypeComboBox);
            this.Name = "ConditionControl";
            this.Size = new System.Drawing.Size(328, 53);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox conditionTypeComboBox;
        private System.Windows.Forms.ComboBox leftVariableNameComboBox;
        private System.Windows.Forms.ComboBox rightVariableNameComboBox;
        private System.Windows.Forms.TextBox valueTextBox;
        private System.Windows.Forms.RadioButton variableRadioButton;
        private System.Windows.Forms.RadioButton valueRadioButton;
    }
}
