namespace MetaphysicsIndustries.Build.TestApp
{
    partial class Form2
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
            this.toolStripContainer1 = new System.Windows.Forms.ToolStripContainer();
            this.zirconiaControl1 = new MetaphysicsIndustries.Zirconia.ZirconiaControl();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.loadFromAssemblyToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.openToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveAsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.testToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.flowChartToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.rubyToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.emeraldToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sapphireToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.serializationToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.deserializationToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.testCsxMethodToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.disassemblerToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.decompilerToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sortaDecompileAnAssemblyToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.verifyProjectToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.generateCodeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.renderAssemblyToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.parseCodeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.saveFileDialogForAssemblies = new System.Windows.Forms.SaveFileDialog();
            this._assemblyOpenFileDialog = new System.Windows.Forms.OpenFileDialog();
            this.folderBrowserDialog1 = new System.Windows.Forms.FolderBrowserDialog();
            this.decompiler2ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripContainer1.ContentPanel.SuspendLayout();
            this.toolStripContainer1.TopToolStripPanel.SuspendLayout();
            this.toolStripContainer1.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // toolStripContainer1
            // 
            // 
            // toolStripContainer1.ContentPanel
            // 
            this.toolStripContainer1.ContentPanel.Controls.Add(this.zirconiaControl1);
            this.toolStripContainer1.ContentPanel.Size = new System.Drawing.Size(504, 461);
            this.toolStripContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.toolStripContainer1.Location = new System.Drawing.Point(0, 0);
            this.toolStripContainer1.Name = "toolStripContainer1";
            this.toolStripContainer1.Size = new System.Drawing.Size(504, 485);
            this.toolStripContainer1.TabIndex = 3;
            this.toolStripContainer1.Text = "toolStripContainer1";
            // 
            // toolStripContainer1.TopToolStripPanel
            // 
            this.toolStripContainer1.TopToolStripPanel.Controls.Add(this.menuStrip1);
            // 
            // zirconiaControl1
            // 
            this.zirconiaControl1.AutoScroll = true;
            this.zirconiaControl1.AutoScrollMinSize = new System.Drawing.Size(500, 457);
            this.zirconiaControl1.BackColor = System.Drawing.SystemColors.Window;
            this.zirconiaControl1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.zirconiaControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.zirconiaControl1.BoxCollisions = true;
            this.zirconiaControl1.Font = new System.Drawing.Font("Courier New", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.zirconiaControl1.Location = new System.Drawing.Point(0, 0);
            this.zirconiaControl1.Name = "zirconiaControl1";
            this.zirconiaControl1.ShallRenderElements = true;
            this.zirconiaControl1.ShallRenderPaths = true;
            this.zirconiaControl1.ShowDebugInfo = false;
            this.zirconiaControl1.ShowPathArrows = true;
            this.zirconiaControl1.ShowPathJoints = false;
            this.zirconiaControl1.Size = new System.Drawing.Size(504, 461);
            this.zirconiaControl1.TabIndex = 0;
            // 
            // menuStrip1
            // 
            this.menuStrip1.Dock = System.Windows.Forms.DockStyle.None;
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem,
            this.testToolStripMenuItem,
            this.toolsToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(504, 24);
            this.menuStrip1.TabIndex = 1;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.loadFromAssemblyToolStripMenuItem,
            this.openToolStripMenuItem,
            this.saveAsToolStripMenuItem});
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(35, 20);
            this.fileToolStripMenuItem.Text = "&File";
            // 
            // loadFromAssemblyToolStripMenuItem
            // 
            this.loadFromAssemblyToolStripMenuItem.Enabled = false;
            this.loadFromAssemblyToolStripMenuItem.Name = "loadFromAssemblyToolStripMenuItem";
            this.loadFromAssemblyToolStripMenuItem.Size = new System.Drawing.Size(183, 22);
            this.loadFromAssemblyToolStripMenuItem.Text = "Load From Assembly";
            // 
            // openToolStripMenuItem
            // 
            this.openToolStripMenuItem.Name = "openToolStripMenuItem";
            this.openToolStripMenuItem.Size = new System.Drawing.Size(183, 22);
            this.openToolStripMenuItem.Text = "Open...";
            this.openToolStripMenuItem.Click += new System.EventHandler(this.openToolStripMenuItem_Click);
            // 
            // saveAsToolStripMenuItem
            // 
            this.saveAsToolStripMenuItem.Name = "saveAsToolStripMenuItem";
            this.saveAsToolStripMenuItem.Size = new System.Drawing.Size(183, 22);
            this.saveAsToolStripMenuItem.Text = "Save As...";
            this.saveAsToolStripMenuItem.Click += new System.EventHandler(this.saveToolStripMenuItem_Click);
            // 
            // testToolStripMenuItem
            // 
            this.testToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.flowChartToolStripMenuItem,
            this.rubyToolStripMenuItem,
            this.emeraldToolStripMenuItem,
            this.sapphireToolStripMenuItem,
            this.toolStripSeparator1,
            this.serializationToolStripMenuItem,
            this.deserializationToolStripMenuItem,
            this.toolStripSeparator2,
            this.testCsxMethodToolStripMenuItem,
            this.toolStripSeparator3,
            this.disassemblerToolStripMenuItem,
            this.decompilerToolStripMenuItem,
            this.sortaDecompileAnAssemblyToolStripMenuItem,
            this.decompiler2ToolStripMenuItem});
            this.testToolStripMenuItem.Name = "testToolStripMenuItem";
            this.testToolStripMenuItem.Size = new System.Drawing.Size(40, 20);
            this.testToolStripMenuItem.Text = "Test";
            // 
            // flowChartToolStripMenuItem
            // 
            this.flowChartToolStripMenuItem.Enabled = false;
            this.flowChartToolStripMenuItem.Name = "flowChartToolStripMenuItem";
            this.flowChartToolStripMenuItem.Size = new System.Drawing.Size(237, 22);
            this.flowChartToolStripMenuItem.Text = "&FlowChart";
            // 
            // rubyToolStripMenuItem
            // 
            this.rubyToolStripMenuItem.Name = "rubyToolStripMenuItem";
            this.rubyToolStripMenuItem.Size = new System.Drawing.Size(237, 22);
            this.rubyToolStripMenuItem.Text = "&Ruby";
            this.rubyToolStripMenuItem.Click += new System.EventHandler(this.rubyToolStripMenuItem_Click);
            // 
            // emeraldToolStripMenuItem
            // 
            this.emeraldToolStripMenuItem.Name = "emeraldToolStripMenuItem";
            this.emeraldToolStripMenuItem.Size = new System.Drawing.Size(237, 22);
            this.emeraldToolStripMenuItem.Text = "&Emerald";
            this.emeraldToolStripMenuItem.Click += new System.EventHandler(this.emeraldToolStripMenuItem_Click);
            // 
            // sapphireToolStripMenuItem
            // 
            this.sapphireToolStripMenuItem.Name = "sapphireToolStripMenuItem";
            this.sapphireToolStripMenuItem.Size = new System.Drawing.Size(237, 22);
            this.sapphireToolStripMenuItem.Text = "&Sapphire";
            this.sapphireToolStripMenuItem.Click += new System.EventHandler(this.sapphireToolStripMenuItem_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(234, 6);
            // 
            // serializationToolStripMenuItem
            // 
            this.serializationToolStripMenuItem.Name = "serializationToolStripMenuItem";
            this.serializationToolStripMenuItem.Size = new System.Drawing.Size(237, 22);
            this.serializationToolStripMenuItem.Text = "Serialization";
            this.serializationToolStripMenuItem.Click += new System.EventHandler(this.serializationToolStripMenuItem_Click);
            // 
            // deserializationToolStripMenuItem
            // 
            this.deserializationToolStripMenuItem.Name = "deserializationToolStripMenuItem";
            this.deserializationToolStripMenuItem.Size = new System.Drawing.Size(237, 22);
            this.deserializationToolStripMenuItem.Text = "Deserialization";
            this.deserializationToolStripMenuItem.Click += new System.EventHandler(this.deserializationToolStripMenuItem_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(234, 6);
            // 
            // testCsxMethodToolStripMenuItem
            // 
            this.testCsxMethodToolStripMenuItem.Name = "testCsxMethodToolStripMenuItem";
            this.testCsxMethodToolStripMenuItem.Size = new System.Drawing.Size(237, 22);
            this.testCsxMethodToolStripMenuItem.Text = "Test csx method";
            this.testCsxMethodToolStripMenuItem.Click += new System.EventHandler(this.testCsxMethodToolStripMenuItem_Click);
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(234, 6);
            // 
            // disassemblerToolStripMenuItem
            // 
            this.disassemblerToolStripMenuItem.Name = "disassemblerToolStripMenuItem";
            this.disassemblerToolStripMenuItem.Size = new System.Drawing.Size(237, 22);
            this.disassemblerToolStripMenuItem.Text = "Disassembler";
            this.disassemblerToolStripMenuItem.Click += new System.EventHandler(this.disassemblerToolStripMenuItem_Click);
            // 
            // decompilerToolStripMenuItem
            // 
            this.decompilerToolStripMenuItem.Name = "decompilerToolStripMenuItem";
            this.decompilerToolStripMenuItem.Size = new System.Drawing.Size(237, 22);
            this.decompilerToolStripMenuItem.Text = "Decompiler";
            this.decompilerToolStripMenuItem.Click += new System.EventHandler(this.decompilerToolStripMenuItem_Click);
            // 
            // sortaDecompileAnAssemblyToolStripMenuItem
            // 
            this.sortaDecompileAnAssemblyToolStripMenuItem.Name = "sortaDecompileAnAssemblyToolStripMenuItem";
            this.sortaDecompileAnAssemblyToolStripMenuItem.Size = new System.Drawing.Size(237, 22);
            this.sortaDecompileAnAssemblyToolStripMenuItem.Text = "Sorta Decompile an Assembly...";
            this.sortaDecompileAnAssemblyToolStripMenuItem.Click += new System.EventHandler(this.sortaDecompileAnAssemblyToolStripMenuItem_Click);
            // 
            // toolsToolStripMenuItem
            // 
            this.toolsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.verifyProjectToolStripMenuItem,
            this.generateCodeToolStripMenuItem,
            this.renderAssemblyToolStripMenuItem,
            this.parseCodeToolStripMenuItem});
            this.toolsToolStripMenuItem.Name = "toolsToolStripMenuItem";
            this.toolsToolStripMenuItem.Size = new System.Drawing.Size(44, 20);
            this.toolsToolStripMenuItem.Text = "Tools";
            // 
            // verifyProjectToolStripMenuItem
            // 
            this.verifyProjectToolStripMenuItem.Name = "verifyProjectToolStripMenuItem";
            this.verifyProjectToolStripMenuItem.Size = new System.Drawing.Size(168, 22);
            this.verifyProjectToolStripMenuItem.Text = "Verify Project";
            this.verifyProjectToolStripMenuItem.Click += new System.EventHandler(this.verifyProjectToolStripMenuItem_Click);
            // 
            // generateCodeToolStripMenuItem
            // 
            this.generateCodeToolStripMenuItem.Name = "generateCodeToolStripMenuItem";
            this.generateCodeToolStripMenuItem.Size = new System.Drawing.Size(168, 22);
            this.generateCodeToolStripMenuItem.Text = "Generate Code";
            this.generateCodeToolStripMenuItem.Click += new System.EventHandler(this.generateCodeToolStripMenuItem_Click_1);
            // 
            // renderAssemblyToolStripMenuItem
            // 
            this.renderAssemblyToolStripMenuItem.Name = "renderAssemblyToolStripMenuItem";
            this.renderAssemblyToolStripMenuItem.Size = new System.Drawing.Size(168, 22);
            this.renderAssemblyToolStripMenuItem.Text = "Render Assembly";
            this.renderAssemblyToolStripMenuItem.Click += new System.EventHandler(this.renderAssemblyToolStripMenuItem_Click);
            // 
            // parseCodeToolStripMenuItem
            // 
            this.parseCodeToolStripMenuItem.Name = "parseCodeToolStripMenuItem";
            this.parseCodeToolStripMenuItem.Size = new System.Drawing.Size(168, 22);
            this.parseCodeToolStripMenuItem.Text = "Parse Code";
            this.parseCodeToolStripMenuItem.Click += new System.EventHandler(this.parseCodeToolStripMenuItem_Click);
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.Filter = "Project Files (*.zir)|*.zir|All Files (*.*)|*.*";
            // 
            // saveFileDialog1
            // 
            this.saveFileDialog1.Filter = "Project Files (*.zir)|*.zir|All Files (*.*)|*.*";
            // 
            // saveFileDialogForAssemblies
            // 
            this.saveFileDialogForAssemblies.DefaultExt = "dll";
            this.saveFileDialogForAssemblies.Filter = "Assembly files (*.dll, *.exe)|*.dll, *.exe|All files (*.*)|*.*";
            // 
            // _assemblyOpenFileDialog
            // 
            this._assemblyOpenFileDialog.Filter = "Assemblies (*.exe; *.dll)|*.exe;*.dll|All files (*.*)|*.*";
            // 
            // folderBrowserDialog1
            // 
            this.folderBrowserDialog1.SelectedPath = "C:\\Documents and Settings\\izrik\\Desktop\\zirconia\\decomp\\mscorlib";
            // 
            // decompiler2ToolStripMenuItem
            // 
            this.decompiler2ToolStripMenuItem.Name = "decompiler2ToolStripMenuItem";
            this.decompiler2ToolStripMenuItem.Size = new System.Drawing.Size(237, 22);
            this.decompiler2ToolStripMenuItem.Text = "Decompiler2";
            this.decompiler2ToolStripMenuItem.Click += new System.EventHandler(this.decompiler2ToolStripMenuItem_Click);
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(504, 485);
            this.Controls.Add(this.toolStripContainer1);
            this.Name = "Form2";
            this.Text = "MetaphysicsIndustries.Build TestApp";
            this.Load += new System.EventHandler(this.Form2_Load);
            this.toolStripContainer1.ContentPanel.ResumeLayout(false);
            this.toolStripContainer1.TopToolStripPanel.ResumeLayout(false);
            this.toolStripContainer1.TopToolStripPanel.PerformLayout();
            this.toolStripContainer1.ResumeLayout(false);
            this.toolStripContainer1.PerformLayout();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ToolStripContainer toolStripContainer1;
        private MetaphysicsIndustries.Zirconia.ZirconiaControl zirconiaControl1;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem loadFromAssemblyToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem testToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem flowChartToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem rubyToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem emeraldToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem toolsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem generateCodeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem verifyProjectToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem openToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saveAsToolStripMenuItem;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
        private System.Windows.Forms.ToolStripMenuItem renderAssemblyToolStripMenuItem;
        private System.Windows.Forms.SaveFileDialog saveFileDialogForAssemblies;
        private System.Windows.Forms.ToolStripMenuItem parseCodeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem sapphireToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem serializationToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem deserializationToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripMenuItem testCsxMethodToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripMenuItem disassemblerToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem decompilerToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem sortaDecompileAnAssemblyToolStripMenuItem;
        private System.Windows.Forms.OpenFileDialog _assemblyOpenFileDialog;
        private System.Windows.Forms.FolderBrowserDialog folderBrowserDialog1;
        private System.Windows.Forms.ToolStripMenuItem decompiler2ToolStripMenuItem;
    }
}