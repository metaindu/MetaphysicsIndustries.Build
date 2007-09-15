namespace MetaphysicsIndustries.Build.Plugin
{
    partial class TypeSelectionForm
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
            this.TheCancelButton = new System.Windows.Forms.Button();
            this.OkButton = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.SimpleTypePage = new System.Windows.Forms.TabPage();
            this.SimpleTypeListBox = new System.Windows.Forms.ListBox();
            this.ProjectTypePage = new System.Windows.Forms.TabPage();
            this.ProjectTypeListBox = new System.Windows.Forms.ListBox();
            this.BrowsePage = new System.Windows.Forms.TabPage();
            this.panel4 = new System.Windows.Forms.Panel();
            this.BrowseTypeList = new System.Windows.Forms.ListBox();
            this.BrowseButton = new System.Windows.Forms.Button();
            this.BrowseAssemblyFilename = new System.Windows.Forms.ComboBox();
            this.LoadedAssembliesPage = new System.Windows.Forms.TabPage();
            this.panel2 = new System.Windows.Forms.Panel();
            this.LoadedAssembliesTypeList = new System.Windows.Forms.ListBox();
            this.LoadedAssembliesAssemblyList = new System.Windows.Forms.ComboBox();
            this.panel1.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.SimpleTypePage.SuspendLayout();
            this.ProjectTypePage.SuspendLayout();
            this.BrowsePage.SuspendLayout();
            this.panel4.SuspendLayout();
            this.LoadedAssembliesPage.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // TheCancelButton
            // 
            this.TheCancelButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.TheCancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.TheCancelButton.Location = new System.Drawing.Point(417, 450);
            this.TheCancelButton.Name = "TheCancelButton";
            this.TheCancelButton.Size = new System.Drawing.Size(75, 23);
            this.TheCancelButton.TabIndex = 9;
            this.TheCancelButton.Text = "Cancel";
            this.TheCancelButton.UseVisualStyleBackColor = true;
            // 
            // OkButton
            // 
            this.OkButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.OkButton.Location = new System.Drawing.Point(336, 450);
            this.OkButton.Name = "OkButton";
            this.OkButton.Size = new System.Drawing.Size(75, 23);
            this.OkButton.TabIndex = 8;
            this.OkButton.Text = "OK";
            this.OkButton.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.panel1.Controls.Add(this.tabControl1);
            this.panel1.Location = new System.Drawing.Point(12, 12);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(480, 432);
            this.panel1.TabIndex = 10;
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.SimpleTypePage);
            this.tabControl1.Controls.Add(this.ProjectTypePage);
            this.tabControl1.Controls.Add(this.BrowsePage);
            this.tabControl1.Controls.Add(this.LoadedAssembliesPage);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(480, 432);
            this.tabControl1.TabIndex = 0;
            // 
            // SimpleTypePage
            // 
            this.SimpleTypePage.Controls.Add(this.SimpleTypeListBox);
            this.SimpleTypePage.Location = new System.Drawing.Point(4, 22);
            this.SimpleTypePage.Name = "SimpleTypePage";
            this.SimpleTypePage.Padding = new System.Windows.Forms.Padding(3);
            this.SimpleTypePage.Size = new System.Drawing.Size(472, 406);
            this.SimpleTypePage.TabIndex = 0;
            this.SimpleTypePage.Text = "Simple Type";
            this.SimpleTypePage.UseVisualStyleBackColor = true;
            // 
            // SimpleTypeListBox
            // 
            this.SimpleTypeListBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.SimpleTypeListBox.FormattingEnabled = true;
            this.SimpleTypeListBox.Location = new System.Drawing.Point(3, 3);
            this.SimpleTypeListBox.Name = "SimpleTypeListBox";
            this.SimpleTypeListBox.Size = new System.Drawing.Size(466, 394);
            this.SimpleTypeListBox.TabIndex = 0;
            // 
            // ProjectTypePage
            // 
            this.ProjectTypePage.Controls.Add(this.ProjectTypeListBox);
            this.ProjectTypePage.Location = new System.Drawing.Point(4, 22);
            this.ProjectTypePage.Name = "ProjectTypePage";
            this.ProjectTypePage.Padding = new System.Windows.Forms.Padding(3);
            this.ProjectTypePage.Size = new System.Drawing.Size(472, 406);
            this.ProjectTypePage.TabIndex = 3;
            this.ProjectTypePage.Text = "Project Type";
            this.ProjectTypePage.UseVisualStyleBackColor = true;
            // 
            // ProjectTypeListBox
            // 
            this.ProjectTypeListBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ProjectTypeListBox.FormattingEnabled = true;
            this.ProjectTypeListBox.Location = new System.Drawing.Point(3, 3);
            this.ProjectTypeListBox.Name = "ProjectTypeListBox";
            this.ProjectTypeListBox.Size = new System.Drawing.Size(466, 394);
            this.ProjectTypeListBox.TabIndex = 0;
            // 
            // BrowsePage
            // 
            this.BrowsePage.Controls.Add(this.panel4);
            this.BrowsePage.Controls.Add(this.BrowseButton);
            this.BrowsePage.Controls.Add(this.BrowseAssemblyFilename);
            this.BrowsePage.Location = new System.Drawing.Point(4, 22);
            this.BrowsePage.Name = "BrowsePage";
            this.BrowsePage.Padding = new System.Windows.Forms.Padding(3);
            this.BrowsePage.Size = new System.Drawing.Size(472, 406);
            this.BrowsePage.TabIndex = 4;
            this.BrowsePage.Text = "Browse";
            this.BrowsePage.UseVisualStyleBackColor = true;
            // 
            // panel4
            // 
            this.panel4.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.panel4.Controls.Add(this.BrowseTypeList);
            this.panel4.Location = new System.Drawing.Point(6, 35);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(460, 365);
            this.panel4.TabIndex = 2;
            // 
            // BrowseTypeList
            // 
            this.BrowseTypeList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.BrowseTypeList.FormattingEnabled = true;
            this.BrowseTypeList.Location = new System.Drawing.Point(0, 0);
            this.BrowseTypeList.Name = "BrowseTypeList";
            this.BrowseTypeList.Size = new System.Drawing.Size(460, 355);
            this.BrowseTypeList.TabIndex = 0;
            // 
            // BrowseButton
            // 
            this.BrowseButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.BrowseButton.Location = new System.Drawing.Point(391, 6);
            this.BrowseButton.Name = "BrowseButton";
            this.BrowseButton.Size = new System.Drawing.Size(75, 23);
            this.BrowseButton.TabIndex = 1;
            this.BrowseButton.Text = "Browse";
            this.BrowseButton.UseVisualStyleBackColor = true;
            // 
            // BrowseAssemblyFilename
            // 
            this.BrowseAssemblyFilename.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.BrowseAssemblyFilename.FormattingEnabled = true;
            this.BrowseAssemblyFilename.Location = new System.Drawing.Point(6, 6);
            this.BrowseAssemblyFilename.Name = "BrowseAssemblyFilename";
            this.BrowseAssemblyFilename.Size = new System.Drawing.Size(379, 21);
            this.BrowseAssemblyFilename.TabIndex = 0;
            // 
            // LoadedAssembliesPage
            // 
            this.LoadedAssembliesPage.Controls.Add(this.panel2);
            this.LoadedAssembliesPage.Controls.Add(this.LoadedAssembliesAssemblyList);
            this.LoadedAssembliesPage.Location = new System.Drawing.Point(4, 22);
            this.LoadedAssembliesPage.Name = "LoadedAssembliesPage";
            this.LoadedAssembliesPage.Padding = new System.Windows.Forms.Padding(3);
            this.LoadedAssembliesPage.Size = new System.Drawing.Size(472, 406);
            this.LoadedAssembliesPage.TabIndex = 1;
            this.LoadedAssembliesPage.Text = "Loaded Assemblies";
            this.LoadedAssembliesPage.UseVisualStyleBackColor = true;
            // 
            // panel2
            // 
            this.panel2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.panel2.Controls.Add(this.LoadedAssembliesTypeList);
            this.panel2.Location = new System.Drawing.Point(6, 35);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(460, 365);
            this.panel2.TabIndex = 2;
            // 
            // LoadedAssembliesTypeList
            // 
            this.LoadedAssembliesTypeList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LoadedAssembliesTypeList.FormattingEnabled = true;
            this.LoadedAssembliesTypeList.Location = new System.Drawing.Point(0, 0);
            this.LoadedAssembliesTypeList.Name = "LoadedAssembliesTypeList";
            this.LoadedAssembliesTypeList.Size = new System.Drawing.Size(460, 355);
            this.LoadedAssembliesTypeList.TabIndex = 0;
            // 
            // LoadedAssembliesAssemblyList
            // 
            this.LoadedAssembliesAssemblyList.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.LoadedAssembliesAssemblyList.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.LoadedAssembliesAssemblyList.FormattingEnabled = true;
            this.LoadedAssembliesAssemblyList.Location = new System.Drawing.Point(6, 6);
            this.LoadedAssembliesAssemblyList.Name = "LoadedAssembliesAssemblyList";
            this.LoadedAssembliesAssemblyList.Size = new System.Drawing.Size(460, 21);
            this.LoadedAssembliesAssemblyList.TabIndex = 0;
            // 
            // TypeSelectionForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(504, 485);
            this.Controls.Add(this.TheCancelButton);
            this.Controls.Add(this.OkButton);
            this.Controls.Add(this.panel1);
            this.Name = "TypeSelectionForm";
            this.Text = "TypeSelectionForm";
            this.Load += new System.EventHandler(this.TypeSelectionForm_Load);
            this.panel1.ResumeLayout(false);
            this.tabControl1.ResumeLayout(false);
            this.SimpleTypePage.ResumeLayout(false);
            this.ProjectTypePage.ResumeLayout(false);
            this.BrowsePage.ResumeLayout(false);
            this.panel4.ResumeLayout(false);
            this.LoadedAssembliesPage.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button TheCancelButton;
        private System.Windows.Forms.Button OkButton;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage SimpleTypePage;
        private System.Windows.Forms.ListBox SimpleTypeListBox;
        private System.Windows.Forms.TabPage ProjectTypePage;
        private System.Windows.Forms.ListBox ProjectTypeListBox;
        private System.Windows.Forms.TabPage BrowsePage;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.ListBox BrowseTypeList;
        private System.Windows.Forms.Button BrowseButton;
        private System.Windows.Forms.ComboBox BrowseAssemblyFilename;
        private System.Windows.Forms.TabPage LoadedAssembliesPage;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.ListBox LoadedAssembliesTypeList;
        private System.Windows.Forms.ComboBox LoadedAssembliesAssemblyList;
    }
}