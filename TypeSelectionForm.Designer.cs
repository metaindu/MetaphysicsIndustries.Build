namespace MetaphysicsIndustries.Build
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
            this.cancelButton = new System.Windows.Forms.Button();
            this.okButton = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.simplePage = new System.Windows.Forms.TabPage();
            this.simpleTypeListBox = new System.Windows.Forms.ListBox();
            this.projectPage = new System.Windows.Forms.TabPage();
            this.projectTypeListBox = new System.Windows.Forms.ListBox();
            this.loadedPage = new System.Windows.Forms.TabPage();
            this.loadedAssembliesAssemblyList = new System.Windows.Forms.ComboBox();
            this.loadedAssembliesTypeList = new System.Windows.Forms.ListBox();
            this.browsePage = new System.Windows.Forms.TabPage();
            this.browseTypeList = new System.Windows.Forms.ListBox();
            this.browseFilename = new System.Windows.Forms.ComboBox();
            this.browseButton = new System.Windows.Forms.Button();
            this.cachePage = new System.Windows.Forms.TabPage();
            this.namedPage = new System.Windows.Forms.TabPage();
            this.miscPage = new System.Windows.Forms.TabPage();
            this.gtpParameters = new System.Windows.Forms.ComboBox();
            this.pointerBaseType = new System.Windows.Forms.TextBox();
            this.gtpBaseType = new System.Windows.Forms.TextBox();
            this.constructedSelectButton = new System.Windows.Forms.Button();
            this.pointerSelectButton = new System.Windows.Forms.Button();
            this.gtpSelectButton = new System.Windows.Forms.Button();
            this.arraySelectButton = new System.Windows.Forms.Button();
            this.constructedBaseType = new System.Windows.Forms.TextBox();
            this.arrayElementType = new System.Windows.Forms.TextBox();
            this.editButton = new System.Windows.Forms.Button();
            this.removeButton = new System.Windows.Forms.Button();
            this.addButton = new System.Windows.Forms.Button();
            this.moveDownButton = new System.Windows.Forms.Button();
            this.moveUpButton = new System.Windows.Forms.Button();
            this.constructedTypeParameters = new System.Windows.Forms.ListBox();
            this.typeOfRadio = new System.Windows.Forms.RadioButton();
            this.pointerRadio = new System.Windows.Forms.RadioButton();
            this.gtpRadio = new System.Windows.Forms.RadioButton();
            this.arrayOfRadio = new System.Windows.Forms.RadioButton();
            this.constructedTypeRadio = new System.Windows.Forms.RadioButton();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.panel1.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.simplePage.SuspendLayout();
            this.projectPage.SuspendLayout();
            this.loadedPage.SuspendLayout();
            this.browsePage.SuspendLayout();
            this.miscPage.SuspendLayout();
            this.SuspendLayout();
            // 
            // cancelButton
            // 
            this.cancelButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.cancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.cancelButton.Location = new System.Drawing.Point(417, 450);
            this.cancelButton.Name = "cancelButton";
            this.cancelButton.Size = new System.Drawing.Size(75, 23);
            this.cancelButton.TabIndex = 6;
            this.cancelButton.Text = "Cancel";
            this.cancelButton.UseVisualStyleBackColor = true;
            this.cancelButton.Click += new System.EventHandler(this.cancelButton_Click);
            // 
            // okButton
            // 
            this.okButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.okButton.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.okButton.Location = new System.Drawing.Point(336, 450);
            this.okButton.Name = "okButton";
            this.okButton.Size = new System.Drawing.Size(75, 23);
            this.okButton.TabIndex = 5;
            this.okButton.Text = "OK";
            this.okButton.UseVisualStyleBackColor = true;
            this.okButton.Click += new System.EventHandler(this.okButton_Click);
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
            this.panel1.TabIndex = 4;
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.simplePage);
            this.tabControl1.Controls.Add(this.projectPage);
            this.tabControl1.Controls.Add(this.loadedPage);
            this.tabControl1.Controls.Add(this.browsePage);
            this.tabControl1.Controls.Add(this.cachePage);
            this.tabControl1.Controls.Add(this.namedPage);
            this.tabControl1.Controls.Add(this.miscPage);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(480, 432);
            this.tabControl1.TabIndex = 0;
            this.tabControl1.SelectedIndexChanged += new System.EventHandler(this.tabControl1_SelectedIndexChanged);
            // 
            // simplePage
            // 
            this.simplePage.Controls.Add(this.simpleTypeListBox);
            this.simplePage.Location = new System.Drawing.Point(4, 22);
            this.simplePage.Name = "simplePage";
            this.simplePage.Padding = new System.Windows.Forms.Padding(3);
            this.simplePage.Size = new System.Drawing.Size(472, 406);
            this.simplePage.TabIndex = 0;
            this.simplePage.Text = "Simple Types";
            this.simplePage.UseVisualStyleBackColor = true;
            // 
            // simpleTypeListBox
            // 
            this.simpleTypeListBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.simpleTypeListBox.FormattingEnabled = true;
            this.simpleTypeListBox.Location = new System.Drawing.Point(3, 3);
            this.simpleTypeListBox.Name = "simpleTypeListBox";
            this.simpleTypeListBox.Size = new System.Drawing.Size(466, 400);
            this.simpleTypeListBox.TabIndex = 0;
            this.simpleTypeListBox.SelectedIndexChanged += new System.EventHandler(this.simpleTypeListBox_SelectedIndexChanged);
            // 
            // projectPage
            // 
            this.projectPage.Controls.Add(this.projectTypeListBox);
            this.projectPage.Location = new System.Drawing.Point(4, 22);
            this.projectPage.Name = "projectPage";
            this.projectPage.Padding = new System.Windows.Forms.Padding(3);
            this.projectPage.Size = new System.Drawing.Size(472, 406);
            this.projectPage.TabIndex = 1;
            this.projectPage.Text = "Project Types";
            this.projectPage.UseVisualStyleBackColor = true;
            // 
            // projectTypeListBox
            // 
            this.projectTypeListBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.projectTypeListBox.FormattingEnabled = true;
            this.projectTypeListBox.Location = new System.Drawing.Point(3, 3);
            this.projectTypeListBox.Name = "projectTypeListBox";
            this.projectTypeListBox.Size = new System.Drawing.Size(466, 400);
            this.projectTypeListBox.TabIndex = 0;
            this.projectTypeListBox.SelectedIndexChanged += new System.EventHandler(this.projectTypeListBox_SelectedIndexChanged);
            // 
            // loadedPage
            // 
            this.loadedPage.Controls.Add(this.loadedAssembliesAssemblyList);
            this.loadedPage.Controls.Add(this.loadedAssembliesTypeList);
            this.loadedPage.Location = new System.Drawing.Point(4, 22);
            this.loadedPage.Name = "loadedPage";
            this.loadedPage.Size = new System.Drawing.Size(472, 406);
            this.loadedPage.TabIndex = 2;
            this.loadedPage.Text = "Loaded Assemblies";
            this.loadedPage.UseVisualStyleBackColor = true;
            // 
            // loadedAssembliesAssemblyList
            // 
            this.loadedAssembliesAssemblyList.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.loadedAssembliesAssemblyList.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.loadedAssembliesAssemblyList.FormattingEnabled = true;
            this.loadedAssembliesAssemblyList.Location = new System.Drawing.Point(3, 5);
            this.loadedAssembliesAssemblyList.Name = "loadedAssembliesAssemblyList";
            this.loadedAssembliesAssemblyList.Size = new System.Drawing.Size(466, 21);
            this.loadedAssembliesAssemblyList.TabIndex = 0;
            this.loadedAssembliesAssemblyList.SelectedIndexChanged += new System.EventHandler(this.loadedAssembliesAssemblyList_SelectedIndexChanged);
            // 
            // loadedAssembliesTypeList
            // 
            this.loadedAssembliesTypeList.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.loadedAssembliesTypeList.FormattingEnabled = true;
            this.loadedAssembliesTypeList.Location = new System.Drawing.Point(3, 32);
            this.loadedAssembliesTypeList.Name = "loadedAssembliesTypeList";
            this.loadedAssembliesTypeList.Size = new System.Drawing.Size(466, 368);
            this.loadedAssembliesTypeList.TabIndex = 1;
            this.loadedAssembliesTypeList.SelectedIndexChanged += new System.EventHandler(this.loadedAssembliesTypeList_SelectedIndexChanged);
            // 
            // browsePage
            // 
            this.browsePage.Controls.Add(this.browseTypeList);
            this.browsePage.Controls.Add(this.browseFilename);
            this.browsePage.Controls.Add(this.browseButton);
            this.browsePage.Location = new System.Drawing.Point(4, 22);
            this.browsePage.Name = "browsePage";
            this.browsePage.Size = new System.Drawing.Size(472, 406);
            this.browsePage.TabIndex = 3;
            this.browsePage.Text = "Browse";
            this.browsePage.UseVisualStyleBackColor = true;
            // 
            // browseTypeList
            // 
            this.browseTypeList.FormattingEnabled = true;
            this.browseTypeList.Location = new System.Drawing.Point(3, 32);
            this.browseTypeList.Name = "browseTypeList";
            this.browseTypeList.Size = new System.Drawing.Size(466, 368);
            this.browseTypeList.TabIndex = 2;
            this.browseTypeList.SelectedIndexChanged += new System.EventHandler(this.browseTypeList_SelectedIndexChanged);
            // 
            // browseFilename
            // 
            this.browseFilename.FormattingEnabled = true;
            this.browseFilename.Location = new System.Drawing.Point(3, 5);
            this.browseFilename.Name = "browseFilename";
            this.browseFilename.Size = new System.Drawing.Size(385, 21);
            this.browseFilename.TabIndex = 0;
            this.browseFilename.SelectedIndexChanged += new System.EventHandler(this.browseFilename_SelectedIndexChanged);
            // 
            // browseButton
            // 
            this.browseButton.Location = new System.Drawing.Point(394, 3);
            this.browseButton.Name = "browseButton";
            this.browseButton.Size = new System.Drawing.Size(75, 23);
            this.browseButton.TabIndex = 1;
            this.browseButton.Text = "Browse";
            this.browseButton.UseVisualStyleBackColor = true;
            this.browseButton.Click += new System.EventHandler(this.browseButton_Click);
            // 
            // cachePage
            // 
            this.cachePage.Location = new System.Drawing.Point(4, 22);
            this.cachePage.Name = "cachePage";
            this.cachePage.Size = new System.Drawing.Size(472, 406);
            this.cachePage.TabIndex = 4;
            this.cachePage.Text = "Assembly Cache";
            this.cachePage.UseVisualStyleBackColor = true;
            // 
            // namedPage
            // 
            this.namedPage.Location = new System.Drawing.Point(4, 22);
            this.namedPage.Name = "namedPage";
            this.namedPage.Size = new System.Drawing.Size(472, 406);
            this.namedPage.TabIndex = 5;
            this.namedPage.Text = "Named Types";
            this.namedPage.UseVisualStyleBackColor = true;
            // 
            // miscPage
            // 
            this.miscPage.Controls.Add(this.gtpParameters);
            this.miscPage.Controls.Add(this.pointerBaseType);
            this.miscPage.Controls.Add(this.gtpBaseType);
            this.miscPage.Controls.Add(this.constructedSelectButton);
            this.miscPage.Controls.Add(this.pointerSelectButton);
            this.miscPage.Controls.Add(this.gtpSelectButton);
            this.miscPage.Controls.Add(this.arraySelectButton);
            this.miscPage.Controls.Add(this.constructedBaseType);
            this.miscPage.Controls.Add(this.arrayElementType);
            this.miscPage.Controls.Add(this.editButton);
            this.miscPage.Controls.Add(this.removeButton);
            this.miscPage.Controls.Add(this.addButton);
            this.miscPage.Controls.Add(this.moveDownButton);
            this.miscPage.Controls.Add(this.moveUpButton);
            this.miscPage.Controls.Add(this.constructedTypeParameters);
            this.miscPage.Controls.Add(this.typeOfRadio);
            this.miscPage.Controls.Add(this.pointerRadio);
            this.miscPage.Controls.Add(this.gtpRadio);
            this.miscPage.Controls.Add(this.arrayOfRadio);
            this.miscPage.Controls.Add(this.constructedTypeRadio);
            this.miscPage.Location = new System.Drawing.Point(4, 22);
            this.miscPage.Name = "miscPage";
            this.miscPage.Size = new System.Drawing.Size(472, 406);
            this.miscPage.TabIndex = 6;
            this.miscPage.Text = "Misc";
            this.miscPage.UseVisualStyleBackColor = true;
            // 
            // gtpParameters
            // 
            this.gtpParameters.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.gtpParameters.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.gtpParameters.FormattingEnabled = true;
            this.gtpParameters.Location = new System.Drawing.Point(45, 288);
            this.gtpParameters.Name = "gtpParameters";
            this.gtpParameters.Size = new System.Drawing.Size(343, 21);
            this.gtpParameters.TabIndex = 15;
            this.gtpParameters.SelectedIndexChanged += new System.EventHandler(this.gtpParameters_SelectedIndexChanged);
            // 
            // pointerBaseType
            // 
            this.pointerBaseType.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.pointerBaseType.Location = new System.Drawing.Point(45, 338);
            this.pointerBaseType.Name = "pointerBaseType";
            this.pointerBaseType.ReadOnly = true;
            this.pointerBaseType.Size = new System.Drawing.Size(343, 20);
            this.pointerBaseType.TabIndex = 17;
            // 
            // gtpBaseType
            // 
            this.gtpBaseType.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.gtpBaseType.Location = new System.Drawing.Point(45, 261);
            this.gtpBaseType.Name = "gtpBaseType";
            this.gtpBaseType.ReadOnly = true;
            this.gtpBaseType.Size = new System.Drawing.Size(343, 20);
            this.gtpBaseType.TabIndex = 13;
            // 
            // constructedSelectButton
            // 
            this.constructedSelectButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.constructedSelectButton.Location = new System.Drawing.Point(394, 31);
            this.constructedSelectButton.Name = "constructedSelectButton";
            this.constructedSelectButton.Size = new System.Drawing.Size(75, 23);
            this.constructedSelectButton.TabIndex = 2;
            this.constructedSelectButton.Text = "Select...";
            this.constructedSelectButton.UseVisualStyleBackColor = true;
            this.constructedSelectButton.Click += new System.EventHandler(this.constructedSelectButton_Click);
            // 
            // pointerSelectButton
            // 
            this.pointerSelectButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.pointerSelectButton.Location = new System.Drawing.Point(394, 336);
            this.pointerSelectButton.Name = "pointerSelectButton";
            this.pointerSelectButton.Size = new System.Drawing.Size(75, 23);
            this.pointerSelectButton.TabIndex = 18;
            this.pointerSelectButton.Text = "Select...";
            this.pointerSelectButton.UseVisualStyleBackColor = true;
            this.pointerSelectButton.Click += new System.EventHandler(this.pointerSelectButton_Click);
            // 
            // gtpSelectButton
            // 
            this.gtpSelectButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.gtpSelectButton.Location = new System.Drawing.Point(394, 259);
            this.gtpSelectButton.Name = "gtpSelectButton";
            this.gtpSelectButton.Size = new System.Drawing.Size(75, 23);
            this.gtpSelectButton.TabIndex = 14;
            this.gtpSelectButton.Text = "Select...";
            this.gtpSelectButton.UseVisualStyleBackColor = true;
            this.gtpSelectButton.Click += new System.EventHandler(this.gtpSelectButton_Click);
            // 
            // arraySelectButton
            // 
            this.arraySelectButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.arraySelectButton.Location = new System.Drawing.Point(394, 210);
            this.arraySelectButton.Name = "arraySelectButton";
            this.arraySelectButton.Size = new System.Drawing.Size(75, 23);
            this.arraySelectButton.TabIndex = 11;
            this.arraySelectButton.Text = "Select...";
            this.arraySelectButton.UseVisualStyleBackColor = true;
            this.arraySelectButton.Click += new System.EventHandler(this.arraySelectButton_Click);
            // 
            // constructedBaseType
            // 
            this.constructedBaseType.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.constructedBaseType.Location = new System.Drawing.Point(45, 33);
            this.constructedBaseType.Name = "constructedBaseType";
            this.constructedBaseType.ReadOnly = true;
            this.constructedBaseType.Size = new System.Drawing.Size(343, 20);
            this.constructedBaseType.TabIndex = 1;
            // 
            // arrayElementType
            // 
            this.arrayElementType.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.arrayElementType.Location = new System.Drawing.Point(45, 212);
            this.arrayElementType.Name = "arrayElementType";
            this.arrayElementType.ReadOnly = true;
            this.arrayElementType.Size = new System.Drawing.Size(343, 20);
            this.arrayElementType.TabIndex = 10;
            // 
            // editButton
            // 
            this.editButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.editButton.Location = new System.Drawing.Point(207, 160);
            this.editButton.Name = "editButton";
            this.editButton.Size = new System.Drawing.Size(75, 23);
            this.editButton.TabIndex = 6;
            this.editButton.Text = "Edit";
            this.editButton.UseVisualStyleBackColor = true;
            this.editButton.Click += new System.EventHandler(this.editButton_Click);
            // 
            // removeButton
            // 
            this.removeButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.removeButton.Location = new System.Drawing.Point(126, 160);
            this.removeButton.Name = "removeButton";
            this.removeButton.Size = new System.Drawing.Size(75, 23);
            this.removeButton.TabIndex = 5;
            this.removeButton.Text = "Remove";
            this.removeButton.UseVisualStyleBackColor = true;
            this.removeButton.Click += new System.EventHandler(this.removeButton_Click);
            // 
            // addButton
            // 
            this.addButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.addButton.Location = new System.Drawing.Point(45, 160);
            this.addButton.Name = "addButton";
            this.addButton.Size = new System.Drawing.Size(75, 23);
            this.addButton.TabIndex = 4;
            this.addButton.Text = "Add";
            this.addButton.UseVisualStyleBackColor = true;
            this.addButton.Click += new System.EventHandler(this.addButton_Click);
            // 
            // moveDownButton
            // 
            this.moveDownButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.moveDownButton.Location = new System.Drawing.Point(394, 89);
            this.moveDownButton.Name = "moveDownButton";
            this.moveDownButton.Size = new System.Drawing.Size(75, 23);
            this.moveDownButton.TabIndex = 8;
            this.moveDownButton.Text = "Move Down";
            this.moveDownButton.UseVisualStyleBackColor = true;
            this.moveDownButton.Click += new System.EventHandler(this.moveDownButton_Click);
            // 
            // moveUpButton
            // 
            this.moveUpButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.moveUpButton.Location = new System.Drawing.Point(394, 60);
            this.moveUpButton.Name = "moveUpButton";
            this.moveUpButton.Size = new System.Drawing.Size(75, 23);
            this.moveUpButton.TabIndex = 7;
            this.moveUpButton.Text = "Move Up";
            this.moveUpButton.UseVisualStyleBackColor = true;
            this.moveUpButton.Click += new System.EventHandler(this.moveUpButton_Click);
            // 
            // constructedTypeParameters
            // 
            this.constructedTypeParameters.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.constructedTypeParameters.FormattingEnabled = true;
            this.constructedTypeParameters.Location = new System.Drawing.Point(45, 59);
            this.constructedTypeParameters.Name = "constructedTypeParameters";
            this.constructedTypeParameters.Size = new System.Drawing.Size(343, 95);
            this.constructedTypeParameters.TabIndex = 3;
            this.constructedTypeParameters.SelectedIndexChanged += new System.EventHandler(this.constructedTypeParameters_SelectedIndexChanged);
            // 
            // typeOfRadio
            // 
            this.typeOfRadio.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.typeOfRadio.AutoSize = true;
            this.typeOfRadio.Enabled = false;
            this.typeOfRadio.Location = new System.Drawing.Point(9, 364);
            this.typeOfRadio.Name = "typeOfRadio";
            this.typeOfRadio.Size = new System.Drawing.Size(63, 17);
            this.typeOfRadio.TabIndex = 19;
            this.typeOfRadio.Text = "Type Of";
            this.typeOfRadio.UseVisualStyleBackColor = true;
            this.typeOfRadio.CheckedChanged += new System.EventHandler(this.typeOfRadio_CheckedChanged);
            // 
            // pointerRadio
            // 
            this.pointerRadio.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.pointerRadio.AutoSize = true;
            this.pointerRadio.Location = new System.Drawing.Point(9, 315);
            this.pointerRadio.Name = "pointerRadio";
            this.pointerRadio.Size = new System.Drawing.Size(74, 17);
            this.pointerRadio.TabIndex = 16;
            this.pointerRadio.Text = "Pointer To";
            this.pointerRadio.UseVisualStyleBackColor = true;
            this.pointerRadio.CheckedChanged += new System.EventHandler(this.pointerRadio_CheckedChanged);
            // 
            // gtpRadio
            // 
            this.gtpRadio.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.gtpRadio.AutoSize = true;
            this.gtpRadio.Location = new System.Drawing.Point(9, 238);
            this.gtpRadio.Name = "gtpRadio";
            this.gtpRadio.Size = new System.Drawing.Size(140, 17);
            this.gtpRadio.TabIndex = 12;
            this.gtpRadio.Text = "Generic Type Parameter";
            this.gtpRadio.UseVisualStyleBackColor = true;
            this.gtpRadio.CheckedChanged += new System.EventHandler(this.gtpRadio_CheckedChanged);
            // 
            // arrayOfRadio
            // 
            this.arrayOfRadio.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.arrayOfRadio.AutoSize = true;
            this.arrayOfRadio.Location = new System.Drawing.Point(9, 189);
            this.arrayOfRadio.Name = "arrayOfRadio";
            this.arrayOfRadio.Size = new System.Drawing.Size(63, 17);
            this.arrayOfRadio.TabIndex = 9;
            this.arrayOfRadio.Text = "Array Of";
            this.arrayOfRadio.UseVisualStyleBackColor = true;
            this.arrayOfRadio.CheckedChanged += new System.EventHandler(this.arrayOfRadio_CheckedChanged);
            // 
            // constructedTypeRadio
            // 
            this.constructedTypeRadio.AutoSize = true;
            this.constructedTypeRadio.Checked = true;
            this.constructedTypeRadio.Location = new System.Drawing.Point(9, 10);
            this.constructedTypeRadio.Name = "constructedTypeRadio";
            this.constructedTypeRadio.Size = new System.Drawing.Size(109, 17);
            this.constructedTypeRadio.TabIndex = 0;
            this.constructedTypeRadio.TabStop = true;
            this.constructedTypeRadio.Text = "Constructed Type";
            this.constructedTypeRadio.UseVisualStyleBackColor = true;
            this.constructedTypeRadio.CheckedChanged += new System.EventHandler(this.constructedTypeRadio_CheckedChanged);
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.Filter = "Assembly files (*.dll; *.exe)|*.dll;*.exe|All files (*.*)|*.*";
            // 
            // TypeSelectionForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(504, 485);
            this.Controls.Add(this.cancelButton);
            this.Controls.Add(this.okButton);
            this.Controls.Add(this.panel1);
            this.MinimumSize = new System.Drawing.Size(406, 473);
            this.Name = "TypeSelectionForm";
            this.Text = "TypeSelectionForm";
            this.Load += new System.EventHandler(this.TypeSelectionForm_Load);
            this.panel1.ResumeLayout(false);
            this.tabControl1.ResumeLayout(false);
            this.simplePage.ResumeLayout(false);
            this.projectPage.ResumeLayout(false);
            this.loadedPage.ResumeLayout(false);
            this.browsePage.ResumeLayout(false);
            this.miscPage.ResumeLayout(false);
            this.miscPage.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion


        private System.Windows.Forms.Button cancelButton;
        private System.Windows.Forms.Button okButton;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage simplePage;
        private System.Windows.Forms.ListBox simpleTypeListBox;
        private System.Windows.Forms.TabPage projectPage;
        private System.Windows.Forms.ListBox projectTypeListBox;
        private System.Windows.Forms.TabPage loadedPage;
        private System.Windows.Forms.ComboBox loadedAssembliesAssemblyList;
        private System.Windows.Forms.ListBox loadedAssembliesTypeList;
        private System.Windows.Forms.TabPage browsePage;
        private System.Windows.Forms.ListBox browseTypeList;
        private System.Windows.Forms.ComboBox browseFilename;
        private System.Windows.Forms.Button browseButton;
        private System.Windows.Forms.TabPage miscPage;
        private System.Windows.Forms.ComboBox gtpParameters;
        private System.Windows.Forms.TextBox pointerBaseType;
        private System.Windows.Forms.TextBox gtpBaseType;
        private System.Windows.Forms.Button constructedSelectButton;
        private System.Windows.Forms.Button pointerSelectButton;
        private System.Windows.Forms.Button gtpSelectButton;
        private System.Windows.Forms.Button arraySelectButton;
        private System.Windows.Forms.TextBox constructedBaseType;
        private System.Windows.Forms.TextBox arrayElementType;
        private System.Windows.Forms.Button editButton;
        private System.Windows.Forms.Button removeButton;
        private System.Windows.Forms.Button addButton;
        private System.Windows.Forms.Button moveDownButton;
        private System.Windows.Forms.Button moveUpButton;
        private System.Windows.Forms.ListBox constructedTypeParameters;
        private System.Windows.Forms.RadioButton typeOfRadio;
        private System.Windows.Forms.RadioButton pointerRadio;
        private System.Windows.Forms.RadioButton gtpRadio;
        private System.Windows.Forms.RadioButton arrayOfRadio;
        private System.Windows.Forms.RadioButton constructedTypeRadio;
        private System.Windows.Forms.TabPage cachePage;
        private System.Windows.Forms.TabPage namedPage;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
    }
}