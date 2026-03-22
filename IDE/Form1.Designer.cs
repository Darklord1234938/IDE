namespace IDE
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            FolderList = new ListBox();
            toolStrip1 = new ToolStrip();
            toolStripDropDownButton1 = new ToolStripDropDownButton();
            nEWToolStripMenuItem = new ToolStripMenuItem();
            pROJECTToolStripMenuItem = new ToolStripMenuItem();
            rEPOSIToolStripMenuItem = new ToolStripMenuItem();
            fILEToolStripMenuItem = new ToolStripMenuItem();
            oPENToolStripMenuItem = new ToolStripMenuItem();
            pROJECTToolStripMenuItem1 = new ToolStripMenuItem();
            fOLDERToolStripMenuItem = new ToolStripMenuItem();
            fILEToolStripMenuItem1 = new ToolStripMenuItem();
            cLONEREPOSITORYToolStripMenuItem = new ToolStripMenuItem();
            sAVEToolStripMenuItem = new ToolStripMenuItem();
            fILEToolStripMenuItem2 = new ToolStripMenuItem();
            aLLToolStripMenuItem = new ToolStripMenuItem();
            aSToolStripMenuItem = new ToolStripMenuItem();
            eXITToolStripMenuItem = new ToolStripMenuItem();
            toolStripDropDownButton2 = new ToolStripDropDownButton();
            fINDANDREPLACEToolStripMenuItem = new ToolStripMenuItem();
            uNDOToolStripMenuItem = new ToolStripMenuItem();
            rEDOToolStripMenuItem = new ToolStripMenuItem();
            cUTToolStripMenuItem = new ToolStripMenuItem();
            cOPYToolStripMenuItem = new ToolStripMenuItem();
            pASTToolStripMenuItem = new ToolStripMenuItem();
            sToolStripMenuItem = new ToolStripMenuItem();
            toolStripDropDownButton3 = new ToolStripDropDownButton();
            toolStripDropDownButton4 = new ToolStripDropDownButton();
            cLONEREPOSITORYToolStripMenuItem1 = new ToolStripMenuItem();
            cREATEREPOSITORYToolStripMenuItem = new ToolStripMenuItem();
            cOMMITToolStripMenuItem = new ToolStripMenuItem();
            sETTINGSToolStripMenuItem = new ToolStripMenuItem();
            toolStripDropDownButton5 = new ToolStripDropDownButton();
            toolStripDropDownButton6 = new ToolStripDropDownButton();
            toolStripDropDownButton7 = new ToolStripDropDownButton();
            toolStripDropDownButton8 = new ToolStripDropDownButton();
            toolStripDropDownButton9 = new ToolStripDropDownButton();
            toolStripDropDownButton10 = new ToolStripDropDownButton();
            toolStripDropDownButton11 = new ToolStripDropDownButton();
            toolStripDropDownButton12 = new ToolStripDropDownButton();
            toolStripDropDownButton13 = new ToolStripDropDownButton();
            toolStripSeparator1 = new ToolStripSeparator();
            toolStripDropDownButton14 = new ToolStripDropDownButton();
            toolStrip2 = new ToolStrip();
            UndoBttn = new ToolStripButton();
            RedoBttn = new ToolStripButton();
            toolStripSeparator2 = new ToolStripSeparator();
            NewProjectBttn = new ToolStripButton();
            OpenBttn = new ToolStripButton();
            SaveBttn = new ToolStripButton();
            SaveAllBttn = new ToolStripButton();
            toolStripSeparator3 = new ToolStripSeparator();
            toolStripComboBox1 = new ToolStripComboBox();
            toolStripComboBox2 = new ToolStripComboBox();
            DebugWithoutDebuggingBttn = new ToolStripButton();
            DebugBttn = new ToolStripButton();
            toolStripSeparator4 = new ToolStripSeparator();
            CodeBox = new RichTextBox();
            OutputText = new RichTextBox();
            toolStrip1.SuspendLayout();
            toolStrip2.SuspendLayout();
            SuspendLayout();
            // 
            // FolderList
            // 
            FolderList.Font = new Font("Agency FB", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            FolderList.FormattingEnabled = true;
            FolderList.ItemHeight = 28;
            FolderList.Location = new Point(895, 68);
            FolderList.Name = "FolderList";
            FolderList.Size = new Size(365, 508);
            FolderList.TabIndex = 0;
            FolderList.SelectedIndexChanged += FolderList_SelectedIndexChanged;
            // 
            // toolStrip1
            // 
            toolStrip1.Font = new Font("Agency FB", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            toolStrip1.ImageScalingSize = new Size(20, 20);
            toolStrip1.Items.AddRange(new ToolStripItem[] { toolStripDropDownButton1, toolStripDropDownButton2, toolStripDropDownButton3, toolStripDropDownButton4, toolStripDropDownButton5, toolStripDropDownButton6, toolStripDropDownButton7, toolStripDropDownButton8, toolStripDropDownButton9, toolStripDropDownButton10, toolStripDropDownButton11, toolStripDropDownButton12, toolStripDropDownButton13, toolStripSeparator1, toolStripDropDownButton14 });
            toolStrip1.Location = new Point(0, 0);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(1272, 35);
            toolStrip1.TabIndex = 1;
            toolStrip1.Text = "toolStrip1";
            // 
            // toolStripDropDownButton1
            // 
            toolStripDropDownButton1.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripDropDownButton1.DropDownItems.AddRange(new ToolStripItem[] { nEWToolStripMenuItem, oPENToolStripMenuItem, cLONEREPOSITORYToolStripMenuItem, sAVEToolStripMenuItem, eXITToolStripMenuItem });
            toolStripDropDownButton1.Image = Properties.Resources.google_docs;
            toolStripDropDownButton1.ImageTransparentColor = Color.Magenta;
            toolStripDropDownButton1.Name = "toolStripDropDownButton1";
            toolStripDropDownButton1.Size = new Size(51, 32);
            toolStripDropDownButton1.Text = "FILE";
            toolStripDropDownButton1.ToolTipText = "FILE";
            // 
            // nEWToolStripMenuItem
            // 
            nEWToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { pROJECTToolStripMenuItem, rEPOSIToolStripMenuItem, fILEToolStripMenuItem });
            nEWToolStripMenuItem.Image = Properties.Resources.add_button;
            nEWToolStripMenuItem.Name = "nEWToolStripMenuItem";
            nEWToolStripMenuItem.Size = new Size(238, 32);
            nEWToolStripMenuItem.Text = "NEW";
            // 
            // pROJECTToolStripMenuItem
            // 
            pROJECTToolStripMenuItem.Image = Properties.Resources.new_folder;
            pROJECTToolStripMenuItem.Name = "pROJECTToolStripMenuItem";
            pROJECTToolStripMenuItem.Size = new Size(201, 32);
            pROJECTToolStripMenuItem.Text = "PROJECT...";
            // 
            // rEPOSIToolStripMenuItem
            // 
            rEPOSIToolStripMenuItem.Image = Properties.Resources.git;
            rEPOSIToolStripMenuItem.Name = "rEPOSIToolStripMenuItem";
            rEPOSIToolStripMenuItem.Size = new Size(201, 32);
            rEPOSIToolStripMenuItem.Text = "REPOSITORY...";
            // 
            // fILEToolStripMenuItem
            // 
            fILEToolStripMenuItem.Image = Properties.Resources.new_document;
            fILEToolStripMenuItem.Name = "fILEToolStripMenuItem";
            fILEToolStripMenuItem.Size = new Size(201, 32);
            fILEToolStripMenuItem.Text = "FILE...";
            // 
            // oPENToolStripMenuItem
            // 
            oPENToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { pROJECTToolStripMenuItem1, fOLDERToolStripMenuItem, fILEToolStripMenuItem1 });
            oPENToolStripMenuItem.Image = Properties.Resources.upload;
            oPENToolStripMenuItem.Name = "oPENToolStripMenuItem";
            oPENToolStripMenuItem.Size = new Size(238, 32);
            oPENToolStripMenuItem.Text = "OPEN";
            // 
            // pROJECTToolStripMenuItem1
            // 
            pROJECTToolStripMenuItem1.Image = Properties.Resources.open_folder;
            pROJECTToolStripMenuItem1.Name = "pROJECTToolStripMenuItem1";
            pROJECTToolStripMenuItem1.Size = new Size(177, 32);
            pROJECTToolStripMenuItem1.Text = "PROJECT...";
            // 
            // fOLDERToolStripMenuItem
            // 
            fOLDERToolStripMenuItem.Image = Properties.Resources.open_folder;
            fOLDERToolStripMenuItem.Name = "fOLDERToolStripMenuItem";
            fOLDERToolStripMenuItem.Size = new Size(177, 32);
            fOLDERToolStripMenuItem.Text = "FOLDER...";
            // 
            // fILEToolStripMenuItem1
            // 
            fILEToolStripMenuItem1.Image = Properties.Resources.google_docs;
            fILEToolStripMenuItem1.Name = "fILEToolStripMenuItem1";
            fILEToolStripMenuItem1.Size = new Size(177, 32);
            fILEToolStripMenuItem1.Text = "FILE...";
            // 
            // cLONEREPOSITORYToolStripMenuItem
            // 
            cLONEREPOSITORYToolStripMenuItem.Image = Properties.Resources.git;
            cLONEREPOSITORYToolStripMenuItem.Name = "cLONEREPOSITORYToolStripMenuItem";
            cLONEREPOSITORYToolStripMenuItem.Size = new Size(238, 32);
            cLONEREPOSITORYToolStripMenuItem.Text = "CLONE REPOSITORY";
            // 
            // sAVEToolStripMenuItem
            // 
            sAVEToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { fILEToolStripMenuItem2, aLLToolStripMenuItem, aSToolStripMenuItem });
            sAVEToolStripMenuItem.Image = Properties.Resources.save;
            sAVEToolStripMenuItem.Name = "sAVEToolStripMenuItem";
            sAVEToolStripMenuItem.Size = new Size(238, 32);
            sAVEToolStripMenuItem.Text = "SAVE";
            // 
            // fILEToolStripMenuItem2
            // 
            fILEToolStripMenuItem2.Image = Properties.Resources.google_docs;
            fILEToolStripMenuItem2.Name = "fILEToolStripMenuItem2";
            fILEToolStripMenuItem2.Size = new Size(135, 32);
            fILEToolStripMenuItem2.Text = "FILE...";
            // 
            // aLLToolStripMenuItem
            // 
            aLLToolStripMenuItem.Image = Properties.Resources.save;
            aLLToolStripMenuItem.Name = "aLLToolStripMenuItem";
            aLLToolStripMenuItem.Size = new Size(135, 32);
            aLLToolStripMenuItem.Text = "ALL...";
            // 
            // aSToolStripMenuItem
            // 
            aSToolStripMenuItem.Image = Properties.Resources.saveas;
            aSToolStripMenuItem.Name = "aSToolStripMenuItem";
            aSToolStripMenuItem.Size = new Size(135, 32);
            aSToolStripMenuItem.Text = "AS...";
            // 
            // eXITToolStripMenuItem
            // 
            eXITToolStripMenuItem.Image = Properties.Resources.exit_full_screen;
            eXITToolStripMenuItem.Name = "eXITToolStripMenuItem";
            eXITToolStripMenuItem.Size = new Size(238, 32);
            eXITToolStripMenuItem.Text = "EXIT";
            // 
            // toolStripDropDownButton2
            // 
            toolStripDropDownButton2.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripDropDownButton2.DropDownItems.AddRange(new ToolStripItem[] { fINDANDREPLACEToolStripMenuItem, uNDOToolStripMenuItem, rEDOToolStripMenuItem, cUTToolStripMenuItem, cOPYToolStripMenuItem, pASTToolStripMenuItem, sToolStripMenuItem });
            toolStripDropDownButton2.Image = (Image)resources.GetObject("toolStripDropDownButton2.Image");
            toolStripDropDownButton2.ImageTransparentColor = Color.Magenta;
            toolStripDropDownButton2.Name = "toolStripDropDownButton2";
            toolStripDropDownButton2.Size = new Size(57, 32);
            toolStripDropDownButton2.Text = "EDIT";
            // 
            // fINDANDREPLACEToolStripMenuItem
            // 
            fINDANDREPLACEToolStripMenuItem.Image = Properties.Resources.replace;
            fINDANDREPLACEToolStripMenuItem.Name = "fINDANDREPLACEToolStripMenuItem";
            fINDANDREPLACEToolStripMenuItem.Size = new Size(230, 32);
            fINDANDREPLACEToolStripMenuItem.Text = "FIND AND REPLACE";
            // 
            // uNDOToolStripMenuItem
            // 
            uNDOToolStripMenuItem.Image = Properties.Resources.undo;
            uNDOToolStripMenuItem.Name = "uNDOToolStripMenuItem";
            uNDOToolStripMenuItem.Size = new Size(230, 32);
            uNDOToolStripMenuItem.Text = "UNDO";
            // 
            // rEDOToolStripMenuItem
            // 
            rEDOToolStripMenuItem.Image = Properties.Resources.redo;
            rEDOToolStripMenuItem.Name = "rEDOToolStripMenuItem";
            rEDOToolStripMenuItem.Size = new Size(230, 32);
            rEDOToolStripMenuItem.Text = "REDO";
            // 
            // cUTToolStripMenuItem
            // 
            cUTToolStripMenuItem.Image = Properties.Resources.scissors;
            cUTToolStripMenuItem.Name = "cUTToolStripMenuItem";
            cUTToolStripMenuItem.Size = new Size(230, 32);
            cUTToolStripMenuItem.Text = "CUT";
            // 
            // cOPYToolStripMenuItem
            // 
            cOPYToolStripMenuItem.Image = Properties.Resources.copy;
            cOPYToolStripMenuItem.Name = "cOPYToolStripMenuItem";
            cOPYToolStripMenuItem.Size = new Size(230, 32);
            cOPYToolStripMenuItem.Text = "COPY";
            // 
            // pASTToolStripMenuItem
            // 
            pASTToolStripMenuItem.Image = Properties.Resources.paste;
            pASTToolStripMenuItem.Name = "pASTToolStripMenuItem";
            pASTToolStripMenuItem.Size = new Size(230, 32);
            pASTToolStripMenuItem.Text = "PASTE";
            // 
            // sToolStripMenuItem
            // 
            sToolStripMenuItem.Image = Properties.Resources.google_docs;
            sToolStripMenuItem.Name = "sToolStripMenuItem";
            sToolStripMenuItem.Size = new Size(230, 32);
            sToolStripMenuItem.Text = "SELECTED ALL";
            // 
            // toolStripDropDownButton3
            // 
            toolStripDropDownButton3.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripDropDownButton3.Image = (Image)resources.GetObject("toolStripDropDownButton3.Image");
            toolStripDropDownButton3.ImageTransparentColor = Color.Magenta;
            toolStripDropDownButton3.Name = "toolStripDropDownButton3";
            toolStripDropDownButton3.Size = new Size(63, 32);
            toolStripDropDownButton3.Text = "VIEW";
            // 
            // toolStripDropDownButton4
            // 
            toolStripDropDownButton4.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripDropDownButton4.DropDownItems.AddRange(new ToolStripItem[] { cLONEREPOSITORYToolStripMenuItem1, cREATEREPOSITORYToolStripMenuItem, cOMMITToolStripMenuItem, sETTINGSToolStripMenuItem });
            toolStripDropDownButton4.Image = (Image)resources.GetObject("toolStripDropDownButton4.Image");
            toolStripDropDownButton4.ImageTransparentColor = Color.Magenta;
            toolStripDropDownButton4.Name = "toolStripDropDownButton4";
            toolStripDropDownButton4.Size = new Size(50, 32);
            toolStripDropDownButton4.Text = "GIT";
            // 
            // cLONEREPOSITORYToolStripMenuItem1
            // 
            cLONEREPOSITORYToolStripMenuItem1.Name = "cLONEREPOSITORYToolStripMenuItem1";
            cLONEREPOSITORYToolStripMenuItem1.Size = new Size(248, 32);
            cLONEREPOSITORYToolStripMenuItem1.Text = "CLONE REPOSITORY";
            // 
            // cREATEREPOSITORYToolStripMenuItem
            // 
            cREATEREPOSITORYToolStripMenuItem.Name = "cREATEREPOSITORYToolStripMenuItem";
            cREATEREPOSITORYToolStripMenuItem.Size = new Size(248, 32);
            cREATEREPOSITORYToolStripMenuItem.Text = "CREATE REPOSITORY";
            // 
            // cOMMITToolStripMenuItem
            // 
            cOMMITToolStripMenuItem.Name = "cOMMITToolStripMenuItem";
            cOMMITToolStripMenuItem.Size = new Size(248, 32);
            cOMMITToolStripMenuItem.Text = "COMMIT";
            // 
            // sETTINGSToolStripMenuItem
            // 
            sETTINGSToolStripMenuItem.Name = "sETTINGSToolStripMenuItem";
            sETTINGSToolStripMenuItem.Size = new Size(248, 32);
            sETTINGSToolStripMenuItem.Text = "SETTINGS";
            // 
            // toolStripDropDownButton5
            // 
            toolStripDropDownButton5.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripDropDownButton5.Image = (Image)resources.GetObject("toolStripDropDownButton5.Image");
            toolStripDropDownButton5.ImageTransparentColor = Color.Magenta;
            toolStripDropDownButton5.Name = "toolStripDropDownButton5";
            toolStripDropDownButton5.Size = new Size(93, 32);
            toolStripDropDownButton5.Text = "PROJECT";
            // 
            // toolStripDropDownButton6
            // 
            toolStripDropDownButton6.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripDropDownButton6.Image = (Image)resources.GetObject("toolStripDropDownButton6.Image");
            toolStripDropDownButton6.ImageTransparentColor = Color.Magenta;
            toolStripDropDownButton6.Name = "toolStripDropDownButton6";
            toolStripDropDownButton6.Size = new Size(67, 32);
            toolStripDropDownButton6.Text = "BUILD";
            // 
            // toolStripDropDownButton7
            // 
            toolStripDropDownButton7.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripDropDownButton7.Image = (Image)resources.GetObject("toolStripDropDownButton7.Image");
            toolStripDropDownButton7.ImageTransparentColor = Color.Magenta;
            toolStripDropDownButton7.Name = "toolStripDropDownButton7";
            toolStripDropDownButton7.Size = new Size(73, 32);
            toolStripDropDownButton7.Text = "DEBUG";
            // 
            // toolStripDropDownButton8
            // 
            toolStripDropDownButton8.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripDropDownButton8.Image = (Image)resources.GetObject("toolStripDropDownButton8.Image");
            toolStripDropDownButton8.ImageTransparentColor = Color.Magenta;
            toolStripDropDownButton8.Name = "toolStripDropDownButton8";
            toolStripDropDownButton8.Size = new Size(63, 32);
            toolStripDropDownButton8.Text = "TEST";
            // 
            // toolStripDropDownButton9
            // 
            toolStripDropDownButton9.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripDropDownButton9.Image = (Image)resources.GetObject("toolStripDropDownButton9.Image");
            toolStripDropDownButton9.ImageTransparentColor = Color.Magenta;
            toolStripDropDownButton9.Name = "toolStripDropDownButton9";
            toolStripDropDownButton9.Size = new Size(89, 32);
            toolStripDropDownButton9.Text = "ANALYZE";
            // 
            // toolStripDropDownButton10
            // 
            toolStripDropDownButton10.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripDropDownButton10.Image = (Image)resources.GetObject("toolStripDropDownButton10.Image");
            toolStripDropDownButton10.ImageTransparentColor = Color.Magenta;
            toolStripDropDownButton10.Name = "toolStripDropDownButton10";
            toolStripDropDownButton10.Size = new Size(73, 32);
            toolStripDropDownButton10.Text = "TOOLS";
            // 
            // toolStripDropDownButton11
            // 
            toolStripDropDownButton11.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripDropDownButton11.Image = (Image)resources.GetObject("toolStripDropDownButton11.Image");
            toolStripDropDownButton11.ImageTransparentColor = Color.Magenta;
            toolStripDropDownButton11.Name = "toolStripDropDownButton11";
            toolStripDropDownButton11.Size = new Size(114, 32);
            toolStripDropDownButton11.Text = "EXTENSIONS";
            // 
            // toolStripDropDownButton12
            // 
            toolStripDropDownButton12.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripDropDownButton12.Image = (Image)resources.GetObject("toolStripDropDownButton12.Image");
            toolStripDropDownButton12.ImageTransparentColor = Color.Magenta;
            toolStripDropDownButton12.Name = "toolStripDropDownButton12";
            toolStripDropDownButton12.Size = new Size(92, 32);
            toolStripDropDownButton12.Text = "WINDOW";
            // 
            // toolStripDropDownButton13
            // 
            toolStripDropDownButton13.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripDropDownButton13.Image = (Image)resources.GetObject("toolStripDropDownButton13.Image");
            toolStripDropDownButton13.ImageTransparentColor = Color.Magenta;
            toolStripDropDownButton13.Name = "toolStripDropDownButton13";
            toolStripDropDownButton13.Size = new Size(60, 32);
            toolStripDropDownButton13.Text = "HELP";
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(6, 35);
            // 
            // toolStripDropDownButton14
            // 
            toolStripDropDownButton14.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripDropDownButton14.Image = (Image)resources.GetObject("toolStripDropDownButton14.Image");
            toolStripDropDownButton14.ImageTransparentColor = Color.Magenta;
            toolStripDropDownButton14.Name = "toolStripDropDownButton14";
            toolStripDropDownButton14.Size = new Size(83, 32);
            toolStripDropDownButton14.Text = "SEARCH";
            // 
            // toolStrip2
            // 
            toolStrip2.Font = new Font("Agency FB", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            toolStrip2.ImageScalingSize = new Size(20, 20);
            toolStrip2.Items.AddRange(new ToolStripItem[] { UndoBttn, RedoBttn, toolStripSeparator2, NewProjectBttn, OpenBttn, SaveBttn, SaveAllBttn, toolStripSeparator3, toolStripComboBox1, toolStripComboBox2, DebugWithoutDebuggingBttn, DebugBttn, toolStripSeparator4 });
            toolStrip2.Location = new Point(0, 35);
            toolStrip2.Name = "toolStrip2";
            toolStrip2.Size = new Size(1272, 30);
            toolStrip2.TabIndex = 2;
            toolStrip2.Text = "toolStrip2";
            // 
            // UndoBttn
            // 
            UndoBttn.DisplayStyle = ToolStripItemDisplayStyle.Image;
            UndoBttn.Image = Properties.Resources.undo;
            UndoBttn.ImageTransparentColor = Color.Magenta;
            UndoBttn.Name = "UndoBttn";
            UndoBttn.Size = new Size(29, 27);
            UndoBttn.Text = "toolStripButton1";
            // 
            // RedoBttn
            // 
            RedoBttn.DisplayStyle = ToolStripItemDisplayStyle.Image;
            RedoBttn.Image = Properties.Resources.redo;
            RedoBttn.ImageTransparentColor = Color.Magenta;
            RedoBttn.Name = "RedoBttn";
            RedoBttn.Size = new Size(29, 27);
            RedoBttn.Text = "toolStripButton2";
            // 
            // toolStripSeparator2
            // 
            toolStripSeparator2.Name = "toolStripSeparator2";
            toolStripSeparator2.Size = new Size(6, 30);
            // 
            // NewProjectBttn
            // 
            NewProjectBttn.DisplayStyle = ToolStripItemDisplayStyle.Image;
            NewProjectBttn.Image = Properties.Resources.new_folder;
            NewProjectBttn.ImageTransparentColor = Color.Magenta;
            NewProjectBttn.Name = "NewProjectBttn";
            NewProjectBttn.Size = new Size(29, 27);
            NewProjectBttn.Text = "toolStripButton1";
            // 
            // OpenBttn
            // 
            OpenBttn.DisplayStyle = ToolStripItemDisplayStyle.Image;
            OpenBttn.Image = Properties.Resources.open_folder;
            OpenBttn.ImageTransparentColor = Color.Magenta;
            OpenBttn.Name = "OpenBttn";
            OpenBttn.Size = new Size(29, 27);
            OpenBttn.Text = "toolStripButton2";
            // 
            // SaveBttn
            // 
            SaveBttn.DisplayStyle = ToolStripItemDisplayStyle.Image;
            SaveBttn.Image = Properties.Resources.save;
            SaveBttn.ImageTransparentColor = Color.Magenta;
            SaveBttn.Name = "SaveBttn";
            SaveBttn.Size = new Size(29, 27);
            SaveBttn.Text = "toolStripButton3";
            // 
            // SaveAllBttn
            // 
            SaveAllBttn.DisplayStyle = ToolStripItemDisplayStyle.Image;
            SaveAllBttn.Image = Properties.Resources.data_storage;
            SaveAllBttn.ImageTransparentColor = Color.Magenta;
            SaveAllBttn.Name = "SaveAllBttn";
            SaveAllBttn.Size = new Size(29, 27);
            SaveAllBttn.Text = "toolStripButton4";
            // 
            // toolStripSeparator3
            // 
            toolStripSeparator3.Name = "toolStripSeparator3";
            toolStripSeparator3.Size = new Size(6, 30);
            // 
            // toolStripComboBox1
            // 
            toolStripComboBox1.Font = new Font("Agency FB", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            toolStripComboBox1.Items.AddRange(new object[] { "DEBUG", "RELEASE" });
            toolStripComboBox1.Name = "toolStripComboBox1";
            toolStripComboBox1.RightToLeft = RightToLeft.No;
            toolStripComboBox1.Size = new Size(121, 30);
            toolStripComboBox1.Text = "DEBUG";
            // 
            // toolStripComboBox2
            // 
            toolStripComboBox2.Font = new Font("Agency FB", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            toolStripComboBox2.Name = "toolStripComboBox2";
            toolStripComboBox2.Size = new Size(121, 30);
            toolStripComboBox2.Text = "ANY CPU";
            // 
            // DebugWithoutDebuggingBttn
            // 
            DebugWithoutDebuggingBttn.DisplayStyle = ToolStripItemDisplayStyle.Image;
            DebugWithoutDebuggingBttn.Image = Properties.Resources.play;
            DebugWithoutDebuggingBttn.ImageTransparentColor = Color.Magenta;
            DebugWithoutDebuggingBttn.Name = "DebugWithoutDebuggingBttn";
            DebugWithoutDebuggingBttn.Size = new Size(29, 27);
            DebugWithoutDebuggingBttn.Text = "toolStripButton1";
            DebugWithoutDebuggingBttn.Click += DebugWithoutDebuggingBttn_Click;
            // 
            // DebugBttn
            // 
            DebugBttn.DisplayStyle = ToolStripItemDisplayStyle.Image;
            DebugBttn.Image = Properties.Resources.bug;
            DebugBttn.ImageTransparentColor = Color.Magenta;
            DebugBttn.Name = "DebugBttn";
            DebugBttn.Size = new Size(29, 27);
            DebugBttn.Text = "toolStripButton2";
            // 
            // toolStripSeparator4
            // 
            toolStripSeparator4.Name = "toolStripSeparator4";
            toolStripSeparator4.Size = new Size(6, 30);
            // 
            // CodeBox
            // 
            CodeBox.Font = new Font("Agency FB", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            CodeBox.Location = new Point(12, 68);
            CodeBox.Name = "CodeBox";
            CodeBox.Size = new Size(877, 508);
            CodeBox.TabIndex = 5;
            CodeBox.Text = "";
            // 
            // OuputText
            // 
            OutputText.BackColor = Color.Black;
            OutputText.Font = new Font("Agency FB", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            OutputText.ForeColor = Color.Lime;
            OutputText.Location = new Point(12, 586);
            OutputText.Name = "OuputText";
            OutputText.Size = new Size(1248, 185);
            OutputText.TabIndex = 6;
            OutputText.Text = "";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1272, 783);
            Controls.Add(OutputText);
            Controls.Add(CodeBox);
            Controls.Add(toolStrip2);
            Controls.Add(toolStrip1);
            Controls.Add(FolderList);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "Form1";
            Text = "Form1";
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            toolStrip2.ResumeLayout(false);
            toolStrip2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox FolderList;
        private ToolStrip toolStrip1;
        private ToolStripDropDownButton toolStripDropDownButton1;
        private ToolStripMenuItem nEWToolStripMenuItem;
        private ToolStripMenuItem pROJECTToolStripMenuItem;
        private ToolStripMenuItem oPENToolStripMenuItem;
        private ToolStripMenuItem rEPOSIToolStripMenuItem;
        private ToolStripMenuItem fILEToolStripMenuItem;
        private ToolStripMenuItem pROJECTToolStripMenuItem1;
        private ToolStripMenuItem fOLDERToolStripMenuItem;
        private ToolStripMenuItem fILEToolStripMenuItem1;
        private ToolStripMenuItem cLONEREPOSITORYToolStripMenuItem;
        private ToolStripMenuItem sAVEToolStripMenuItem;
        private ToolStripMenuItem fILEToolStripMenuItem2;
        private ToolStripMenuItem aLLToolStripMenuItem;
        private ToolStripMenuItem aSToolStripMenuItem;
        private ToolStripMenuItem eXITToolStripMenuItem;
        private ToolStripDropDownButton toolStripDropDownButton2;
        private ToolStripMenuItem fINDANDREPLACEToolStripMenuItem;
        private ToolStripMenuItem uNDOToolStripMenuItem;
        private ToolStripMenuItem rEDOToolStripMenuItem;
        private ToolStripMenuItem cUTToolStripMenuItem;
        private ToolStripMenuItem cOPYToolStripMenuItem;
        private ToolStripMenuItem pASTToolStripMenuItem;
        private ToolStripMenuItem sToolStripMenuItem;
        private ToolStripDropDownButton toolStripDropDownButton3;
        private ToolStripDropDownButton toolStripDropDownButton4;
        private ToolStripMenuItem cLONEREPOSITORYToolStripMenuItem1;
        private ToolStripMenuItem cREATEREPOSITORYToolStripMenuItem;
        private ToolStripMenuItem cOMMITToolStripMenuItem;
        private ToolStripMenuItem sETTINGSToolStripMenuItem;
        private ToolStripDropDownButton toolStripDropDownButton5;
        private ToolStripDropDownButton toolStripDropDownButton6;
        private ToolStripDropDownButton toolStripDropDownButton7;
        private ToolStripDropDownButton toolStripDropDownButton8;
        private ToolStripDropDownButton toolStripDropDownButton9;
        private ToolStripDropDownButton toolStripDropDownButton10;
        private ToolStripDropDownButton toolStripDropDownButton11;
        private ToolStripDropDownButton toolStripDropDownButton12;
        private ToolStripDropDownButton toolStripDropDownButton13;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripDropDownButton toolStripDropDownButton14;
        private ToolStrip toolStrip2;
        private ToolStripButton UndoBttn;
        private ToolStripButton RedoBttn;
        private ToolStripSeparator toolStripSeparator2;
        private ToolStripButton OpenBttn;
        private ToolStripButton SaveBttn;
        private ToolStripButton SaveAllBttn;
        private ToolStripSeparator toolStripSeparator3;
        private ToolStripComboBox toolStripComboBox1;
        private ToolStripComboBox toolStripComboBox2;
        private ToolStripButton DebugWithoutDebuggingBttn;
        private ToolStripButton DebugBttn;
        private ToolStripSeparator toolStripSeparator4;
        private ToolStripButton NewProjectBttn;
        private RichTextBox CodeBox;
        private RichTextBox OutputText;
    }
}
