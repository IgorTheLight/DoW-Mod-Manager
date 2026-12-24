using System;

namespace DoW_DE_Nod_Manager
{
    partial class ModManagerForm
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
            this.currentDirTextBox = new System.Windows.Forms.TextBox();
            this.currentDirectoryLabel = new System.Windows.Forms.Label();
            this.installedModsLabel = new System.Windows.Forms.Label();
            this.requiredModsLabel = new System.Windows.Forms.Label();
            this.installedModsListBox = new System.Windows.Forms.ListBox();
            this.requiredModsList = new System.Windows.Forms.ListBox();
            this.startModButton = new System.Windows.Forms.Button();
            this.authorLabel = new System.Windows.Forms.Label();
            this.advancedStartOptionsLabel = new System.Windows.Forms.Label();
            this.devCheckBox = new System.Windows.Forms.CheckBox();
            this.nomoviesCheckBox = new System.Windows.Forms.CheckBox();
            this.loadUNI_EXTDLLCheckBox = new System.Windows.Forms.CheckBox();
            this.mergeButton = new System.Windows.Forms.Button();
            this.startVanillaButton = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.open_folder_button = new System.Windows.Forms.Button();
            this.fileSystemWatcher1 = new System.IO.FileSystemWatcher();
            this.downloadButton = new System.Windows.Forms.Button();
            this.settingsButton = new System.Windows.Forms.Button();
            this.AboutkLabel = new System.Windows.Forms.LinkLabel();
            this.fixMissingModButton = new System.Windows.Forms.Button();
            this.checkForErrorsButton = new System.Windows.Forms.Button();
            this.noFogCheckbox = new System.Windows.Forms.CheckBox();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.noprecachemodelsCheckBox = new System.Windows.Forms.CheckBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.dgVoodoo2Button = new System.Windows.Forms.Button();
            this.cameraButton = new System.Windows.Forms.Button();
            this.dxvkButton = new System.Windows.Forms.Button();
            this.GOGRadioButton = new System.Windows.Forms.RadioButton();
            this.SteamRadioButton = new System.Windows.Forms.RadioButton();
            this.flowLayoutPanel2 = new System.Windows.Forms.FlowLayoutPanel();
            this.pictureBox = new System.Windows.Forms.PictureBox();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.SoulstormTextBox = new System.Windows.Forms.TextBox();
            this.soulstormLabel = new System.Windows.Forms.Label();
            this.SoulstormButton = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.fullscreenCheckBox = new System.Windows.Forms.CheckBox();
            this.panel3 = new System.Windows.Forms.Panel();
            this.startExpansionbutton = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fileSystemWatcher1)).BeginInit();
            this.flowLayoutPanel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.flowLayoutPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox)).BeginInit();
            this.tableLayoutPanel1.SuspendLayout();
            this.panel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // currentDirTextBox
            // 
            this.currentDirTextBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.currentDirTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.currentDirTextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.currentDirTextBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.currentDirTextBox.Location = new System.Drawing.Point(140, 0);
            this.currentDirTextBox.Margin = new System.Windows.Forms.Padding(0, 0, 3, 0);
            this.currentDirTextBox.Name = "currentDirTextBox";
            this.currentDirTextBox.ReadOnly = true;
            this.currentDirTextBox.Size = new System.Drawing.Size(758, 20);
            this.currentDirTextBox.TabIndex = 0;
            // 
            // currentDirectoryLabel
            // 
            this.currentDirectoryLabel.AutoSize = true;
            this.currentDirectoryLabel.Dock = System.Windows.Forms.DockStyle.Top;
            this.currentDirectoryLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.currentDirectoryLabel.Location = new System.Drawing.Point(0, 3);
            this.currentDirectoryLabel.Margin = new System.Windows.Forms.Padding(0, 3, 3, 0);
            this.currentDirectoryLabel.Name = "currentDirectoryLabel";
            this.currentDirectoryLabel.Size = new System.Drawing.Size(137, 13);
            this.currentDirectoryLabel.TabIndex = 1;
            this.currentDirectoryLabel.Text = "Your current game directory";
            // 
            // installedModsLabel
            // 
            this.installedModsLabel.AutoSize = true;
            this.installedModsLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.installedModsLabel.Location = new System.Drawing.Point(4, 3);
            this.installedModsLabel.Name = "installedModsLabel";
            this.installedModsLabel.Size = new System.Drawing.Size(119, 13);
            this.installedModsLabel.TabIndex = 2;
            this.installedModsLabel.Text = "Currently Installed Mods";
            // 
            // requiredModsLabel
            // 
            this.requiredModsLabel.AutoSize = true;
            this.requiredModsLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.requiredModsLabel.Location = new System.Drawing.Point(5, 3);
            this.requiredModsLabel.Margin = new System.Windows.Forms.Padding(10);
            this.requiredModsLabel.Name = "requiredModsLabel";
            this.requiredModsLabel.Size = new System.Drawing.Size(79, 13);
            this.requiredModsLabel.TabIndex = 3;
            this.requiredModsLabel.Text = "Required Mods";
            // 
            // installedModsListBox
            // 
            this.installedModsListBox.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.installedModsListBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.installedModsListBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.installedModsListBox.FormattingEnabled = true;
            this.installedModsListBox.Location = new System.Drawing.Point(6, 23);
            this.installedModsListBox.Margin = new System.Windows.Forms.Padding(0);
            this.installedModsListBox.Name = "installedModsListBox";
            this.installedModsListBox.ScrollAlwaysVisible = true;
            this.installedModsListBox.Size = new System.Drawing.Size(447, 329);
            this.installedModsListBox.TabIndex = 4;
            this.installedModsListBox.SelectedIndexChanged += new System.EventHandler(this.InstalledModsList_SelectedIndexChanged);
            // 
            // requiredModsList
            // 
            this.requiredModsList.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.requiredModsList.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.requiredModsList.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.requiredModsList.FormattingEnabled = true;
            this.requiredModsList.Location = new System.Drawing.Point(8, 23);
            this.requiredModsList.Margin = new System.Windows.Forms.Padding(0);
            this.requiredModsList.Name = "requiredModsList";
            this.requiredModsList.ScrollAlwaysVisible = true;
            this.requiredModsList.Size = new System.Drawing.Size(427, 329);
            this.requiredModsList.TabIndex = 5;
            this.requiredModsList.SelectedIndexChanged += new System.EventHandler(this.RequiredModsList_SelectedIndexChanged);
            // 
            // startModButton
            // 
            this.startModButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.startModButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(90)))), ((int)(((byte)(90)))));
            this.startModButton.Enabled = false;
            this.startModButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.startModButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.startModButton.Location = new System.Drawing.Point(130, 3);
            this.startModButton.Name = "startModButton";
            this.startModButton.Size = new System.Drawing.Size(121, 48);
            this.startModButton.TabIndex = 6;
            this.startModButton.Text = "START MOD";
            this.startModButton.UseVisualStyleBackColor = false;
            this.startModButton.Click += new System.EventHandler(this.StartButton_Click);
            // 
            // authorLabel
            // 
            this.authorLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.authorLabel.AutoSize = true;
            this.authorLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.authorLabel.Location = new System.Drawing.Point(16, 613);
            this.authorLabel.Name = "authorLabel";
            this.authorLabel.Size = new System.Drawing.Size(198, 13);
            this.authorLabel.TabIndex = 8;
            this.authorLabel.Text = "Created by FragJacker and IgorTheLight";
            // 
            // advancedStartOptionsLabel
            // 
            this.advancedStartOptionsLabel.AutoSize = true;
            this.advancedStartOptionsLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.advancedStartOptionsLabel.Location = new System.Drawing.Point(0, 0);
            this.advancedStartOptionsLabel.Margin = new System.Windows.Forms.Padding(0);
            this.advancedStartOptionsLabel.Name = "advancedStartOptionsLabel";
            this.advancedStartOptionsLabel.Size = new System.Drawing.Size(123, 13);
            this.advancedStartOptionsLabel.TabIndex = 9;
            this.advancedStartOptionsLabel.Text = "Advanced Start Options:";
            // 
            // devCheckBox
            // 
            this.devCheckBox.AutoSize = true;
            this.devCheckBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.devCheckBox.Location = new System.Drawing.Point(5, 18);
            this.devCheckBox.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.devCheckBox.Name = "devCheckBox";
            this.devCheckBox.Size = new System.Drawing.Size(136, 17);
            this.devCheckBox.TabIndex = 10;
            this.devCheckBox.Text = "-dev: Developers mode";
            this.devCheckBox.UseVisualStyleBackColor = true;
            // 
            // nomoviesCheckBox
            // 
            this.nomoviesCheckBox.AutoSize = true;
            this.nomoviesCheckBox.Checked = true;
            this.nomoviesCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
            this.nomoviesCheckBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.nomoviesCheckBox.Location = new System.Drawing.Point(5, 35);
            this.nomoviesCheckBox.Margin = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.nomoviesCheckBox.Name = "nomoviesCheckBox";
            this.nomoviesCheckBox.Size = new System.Drawing.Size(154, 17);
            this.nomoviesCheckBox.TabIndex = 11;
            this.nomoviesCheckBox.Text = "-nomovies: No Intro movies";
            this.nomoviesCheckBox.UseVisualStyleBackColor = true;
            // 
            // loadUNI_EXTDLLCheckBox
            // 
            this.loadUNI_EXTDLLCheckBox.AutoSize = true;
            this.loadUNI_EXTDLLCheckBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.loadUNI_EXTDLLCheckBox.Location = new System.Drawing.Point(5, 52);
            this.loadUNI_EXTDLLCheckBox.Margin = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.loadUNI_EXTDLLCheckBox.Name = "loadUNI_EXTDLLCheckBox";
            this.loadUNI_EXTDLLCheckBox.Size = new System.Drawing.Size(307, 17);
            this.loadUNI_EXTDLLCheckBox.TabIndex = 12;
            this.loadUNI_EXTDLLCheckBox.Text = "UNI EXT DLL: Load library to improve Unification Campaign";
            this.loadUNI_EXTDLLCheckBox.UseVisualStyleBackColor = true;
            // 
            // mergeButton
            // 
            this.mergeButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.mergeButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(90)))), ((int)(((byte)(90)))));
            this.mergeButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.mergeButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.mergeButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.mergeButton.Location = new System.Drawing.Point(451, 29);
            this.mergeButton.Name = "mergeButton";
            this.mergeButton.Size = new System.Drawing.Size(104, 31);
            this.mergeButton.TabIndex = 14;
            this.mergeButton.Text = "Merge Mods...";
            this.mergeButton.UseVisualStyleBackColor = false;
            this.mergeButton.Click += new System.EventHandler(this.ModMergeButton_Click);
            // 
            // startVanillaButton
            // 
            this.startVanillaButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.startVanillaButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(90)))), ((int)(((byte)(90)))));
            this.startVanillaButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.startVanillaButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.startVanillaButton.Location = new System.Drawing.Point(3, 3);
            this.startVanillaButton.Name = "startVanillaButton";
            this.startVanillaButton.Size = new System.Drawing.Size(121, 48);
            this.startVanillaButton.TabIndex = 15;
            this.startVanillaButton.Text = "START BASE GAME";
            this.startVanillaButton.UseVisualStyleBackColor = false;
            this.startVanillaButton.Click += new System.EventHandler(this.StartVanillaGameButton_Click);
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel1.Controls.Add(this.splitContainer1);
            this.panel1.Location = new System.Drawing.Point(12, 244);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(901, 366);
            this.panel1.TabIndex = 18;
            // 
            // splitContainer1
            // 
            this.splitContainer1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.splitContainer1.Location = new System.Drawing.Point(0, 3);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.open_folder_button);
            this.splitContainer1.Panel1.Controls.Add(this.installedModsLabel);
            this.splitContainer1.Panel1.Controls.Add(this.installedModsListBox);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.requiredModsLabel);
            this.splitContainer1.Panel2.Controls.Add(this.requiredModsList);
            this.splitContainer1.Size = new System.Drawing.Size(898, 360);
            this.splitContainer1.SplitterDistance = 455;
            this.splitContainer1.TabIndex = 19;
            // 
            // open_folder_button
            // 
            this.open_folder_button.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.open_folder_button.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(90)))), ((int)(((byte)(90)))));
            this.open_folder_button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.open_folder_button.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.open_folder_button.Location = new System.Drawing.Point(362, 0);
            this.open_folder_button.Name = "open_folder_button";
            this.open_folder_button.Size = new System.Drawing.Size(91, 23);
            this.open_folder_button.TabIndex = 5;
            this.open_folder_button.Text = "Open Folder...";
            this.open_folder_button.UseVisualStyleBackColor = false;
            this.open_folder_button.Click += new System.EventHandler(this.OpenFolderButton_Click);
            // 
            // fileSystemWatcher1
            // 
            this.fileSystemWatcher1.EnableRaisingEvents = true;
            this.fileSystemWatcher1.SynchronizingObject = this;
            // 
            // downloadButton
            // 
            this.downloadButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.downloadButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(90)))), ((int)(((byte)(90)))));
            this.downloadButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.downloadButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.downloadButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.downloadButton.Location = new System.Drawing.Point(3, 59);
            this.downloadButton.Name = "downloadButton";
            this.downloadButton.Size = new System.Drawing.Size(121, 43);
            this.downloadButton.TabIndex = 21;
            this.downloadButton.Text = "Download Mod...";
            this.downloadButton.UseVisualStyleBackColor = false;
            this.downloadButton.Click += new System.EventHandler(this.DownloadButton_Click);
            // 
            // settingsButton
            // 
            this.settingsButton.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.settingsButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(90)))), ((int)(((byte)(90)))));
            this.settingsButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.settingsButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.settingsButton.Location = new System.Drawing.Point(11, 3);
            this.settingsButton.Name = "settingsButton";
            this.settingsButton.Size = new System.Drawing.Size(104, 31);
            this.settingsButton.TabIndex = 22;
            this.settingsButton.Text = "SETTINGS";
            this.settingsButton.UseVisualStyleBackColor = false;
            this.settingsButton.Click += new System.EventHandler(this.SettingsButton_Click);
            // 
            // AboutkLabel
            // 
            this.AboutkLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.AboutkLabel.AutoSize = true;
            this.AboutkLabel.LinkColor = System.Drawing.Color.DodgerBlue;
            this.AboutkLabel.Location = new System.Drawing.Point(818, 613);
            this.AboutkLabel.Name = "AboutkLabel";
            this.AboutkLabel.Size = new System.Drawing.Size(99, 13);
            this.AboutkLabel.TabIndex = 23;
            this.AboutkLabel.TabStop = true;
            this.AboutkLabel.Text = "About and Updates";
            this.AboutkLabel.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.HomePageLinkLabel_LinkClicked);
            // 
            // fixMissingModButton
            // 
            this.fixMissingModButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.fixMissingModButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(90)))), ((int)(((byte)(90)))));
            this.fixMissingModButton.Enabled = false;
            this.fixMissingModButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.fixMissingModButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.fixMissingModButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.fixMissingModButton.Location = new System.Drawing.Point(130, 59);
            this.fixMissingModButton.Name = "fixMissingModButton";
            this.fixMissingModButton.Size = new System.Drawing.Size(121, 43);
            this.fixMissingModButton.TabIndex = 24;
            this.fixMissingModButton.Text = "Find MISSING";
            this.fixMissingModButton.UseVisualStyleBackColor = false;
            this.fixMissingModButton.Click += new System.EventHandler(this.FixMissingModButton_Click);
            // 
            // checkForErrorsButton
            // 
            this.checkForErrorsButton.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.checkForErrorsButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(90)))), ((int)(((byte)(90)))));
            this.checkForErrorsButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.checkForErrorsButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.checkForErrorsButton.Location = new System.Drawing.Point(125, 3);
            this.checkForErrorsButton.Name = "checkForErrorsButton";
            this.checkForErrorsButton.Size = new System.Drawing.Size(104, 31);
            this.checkForErrorsButton.TabIndex = 25;
            this.checkForErrorsButton.Text = "Check for errors";
            this.checkForErrorsButton.UseVisualStyleBackColor = false;
            this.checkForErrorsButton.Click += new System.EventHandler(this.CheckForErrorsButton_Click);
            // 
            // noFogCheckbox
            // 
            this.noFogCheckbox.AutoSize = true;
            this.noFogCheckbox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.noFogCheckbox.Location = new System.Drawing.Point(5, 55);
            this.noFogCheckbox.Margin = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.noFogCheckbox.Name = "noFogCheckbox";
            this.noFogCheckbox.Size = new System.Drawing.Size(235, 17);
            this.noFogCheckbox.TabIndex = 27;
            this.noFogCheckbox.Text = "Disable Fog: Removes the map ambient fog.";
            this.noFogCheckbox.UseVisualStyleBackColor = true;
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.flowLayoutPanel1.Controls.Add(this.advancedStartOptionsLabel);
            this.flowLayoutPanel1.Controls.Add(this.devCheckBox);
            this.flowLayoutPanel1.Controls.Add(this.nomoviesCheckBox);
            this.flowLayoutPanel1.Controls.Add(this.loadUNI_EXTDLLCheckBox);
            this.flowLayoutPanel1.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowLayoutPanel1.Location = new System.Drawing.Point(12, 53);
            this.flowLayoutPanel1.Margin = new System.Windows.Forms.Padding(0);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(328, 112);
            this.flowLayoutPanel1.TabIndex = 28;
            // 
            // noprecachemodelsCheckBox
            // 
            this.noprecachemodelsCheckBox.AutoSize = true;
            this.noprecachemodelsCheckBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.noprecachemodelsCheckBox.Location = new System.Drawing.Point(5, 21);
            this.noprecachemodelsCheckBox.Margin = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.noprecachemodelsCheckBox.Name = "noprecachemodelsCheckBox";
            this.noprecachemodelsCheckBox.Size = new System.Drawing.Size(237, 17);
            this.noprecachemodelsCheckBox.TabIndex = 28;
            this.noprecachemodelsCheckBox.Text = "-noprecachemodels:  Don\'t precache models";
            this.noprecachemodelsCheckBox.UseVisualStyleBackColor = true;
            // 
            // panel2
            // 
            this.panel2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel2.AutoSize = true;
            this.panel2.Controls.Add(this.dgVoodoo2Button);
            this.panel2.Controls.Add(this.cameraButton);
            this.panel2.Controls.Add(this.checkForErrorsButton);
            this.panel2.Controls.Add(this.settingsButton);
            this.panel2.Controls.Add(this.dxvkButton);
            this.panel2.Location = new System.Drawing.Point(341, 53);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(245, 112);
            this.panel2.TabIndex = 29;
            // 
            // dgVoodoo2Button
            // 
            this.dgVoodoo2Button.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.dgVoodoo2Button.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(90)))), ((int)(((byte)(90)))));
            this.dgVoodoo2Button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.dgVoodoo2Button.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.dgVoodoo2Button.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.dgVoodoo2Button.Location = new System.Drawing.Point(11, 41);
            this.dgVoodoo2Button.Name = "dgVoodoo2Button";
            this.dgVoodoo2Button.Size = new System.Drawing.Size(104, 31);
            this.dgVoodoo2Button.TabIndex = 27;
            this.dgVoodoo2Button.Text = "Install dgVoodoo2";
            this.dgVoodoo2Button.UseVisualStyleBackColor = false;
            this.dgVoodoo2Button.Click += new System.EventHandler(this.DgVoodoo2Button_Click);
            // 
            // cameraButton
            // 
            this.cameraButton.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.cameraButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(90)))), ((int)(((byte)(90)))));
            this.cameraButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cameraButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.cameraButton.Location = new System.Drawing.Point(11, 78);
            this.cameraButton.Name = "cameraButton";
            this.cameraButton.Size = new System.Drawing.Size(218, 31);
            this.cameraButton.TabIndex = 26;
            this.cameraButton.Text = "Install a better camera";
            this.cameraButton.UseVisualStyleBackColor = false;
            this.cameraButton.Click += new System.EventHandler(this.CameraButton_Click);
            // 
            // dxvkButton
            // 
            this.dxvkButton.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.dxvkButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(90)))), ((int)(((byte)(90)))));
            this.dxvkButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.dxvkButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.dxvkButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.dxvkButton.Location = new System.Drawing.Point(125, 41);
            this.dxvkButton.Name = "dxvkButton";
            this.dxvkButton.Size = new System.Drawing.Size(104, 31);
            this.dxvkButton.TabIndex = 25;
            this.dxvkButton.Text = "Install DXVK";
            this.dxvkButton.UseVisualStyleBackColor = false;
            this.dxvkButton.Click += new System.EventHandler(this.DxvkButton_Click);
            // 
            // GOGRadioButton
            // 
            this.GOGRadioButton.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.GOGRadioButton.AutoSize = true;
            this.GOGRadioButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.GOGRadioButton.Location = new System.Drawing.Point(101, 108);
            this.GOGRadioButton.Name = "GOGRadioButton";
            this.GOGRadioButton.Size = new System.Drawing.Size(86, 17);
            this.GOGRadioButton.TabIndex = 27;
            this.GOGRadioButton.Text = "GOG version";
            this.GOGRadioButton.UseVisualStyleBackColor = true;
            this.GOGRadioButton.CheckedChanged += new System.EventHandler(this.GOGRadioButton_CheckedChanged);
            // 
            // SteamRadioButton
            // 
            this.SteamRadioButton.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.SteamRadioButton.AutoSize = true;
            this.SteamRadioButton.Checked = true;
            this.SteamRadioButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.SteamRadioButton.Location = new System.Drawing.Point(3, 108);
            this.SteamRadioButton.Name = "SteamRadioButton";
            this.SteamRadioButton.Size = new System.Drawing.Size(92, 17);
            this.SteamRadioButton.TabIndex = 26;
            this.SteamRadioButton.TabStop = true;
            this.SteamRadioButton.Text = "Steam version";
            this.SteamRadioButton.UseVisualStyleBackColor = true;
            this.SteamRadioButton.CheckedChanged += new System.EventHandler(this.SteamRadioButton_CheckedChanged);
            // 
            // flowLayoutPanel2
            // 
            this.flowLayoutPanel2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.flowLayoutPanel2.Controls.Add(this.startVanillaButton);
            this.flowLayoutPanel2.Controls.Add(this.startModButton);
            this.flowLayoutPanel2.Controls.Add(this.pictureBox);
            this.flowLayoutPanel2.Controls.Add(this.downloadButton);
            this.flowLayoutPanel2.Controls.Add(this.fixMissingModButton);
            this.flowLayoutPanel2.Controls.Add(this.SteamRadioButton);
            this.flowLayoutPanel2.Controls.Add(this.GOGRadioButton);
            this.flowLayoutPanel2.Location = new System.Drawing.Point(592, 53);
            this.flowLayoutPanel2.Name = "flowLayoutPanel2";
            this.flowLayoutPanel2.Size = new System.Drawing.Size(314, 136);
            this.flowLayoutPanel2.TabIndex = 30;
            // 
            // pictureBox
            // 
            this.pictureBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pictureBox.ErrorImage = null;
            this.pictureBox.InitialImage = null;
            this.pictureBox.Location = new System.Drawing.Point(257, 3);
            this.pictureBox.Name = "pictureBox";
            this.pictureBox.Size = new System.Drawing.Size(50, 50);
            this.pictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox.TabIndex = 7;
            this.pictureBox.TabStop = false;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.SoulstormTextBox, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.soulstormLabel, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.currentDirTextBox, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.currentDirectoryLabel, 0, 0);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(12, 2);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(901, 45);
            this.tableLayoutPanel1.TabIndex = 31;
            // 
            // SoulstormTextBox
            // 
            this.SoulstormTextBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.SoulstormTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.SoulstormTextBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.SoulstormTextBox.Location = new System.Drawing.Point(140, 25);
            this.SoulstormTextBox.Margin = new System.Windows.Forms.Padding(0, 0, 3, 0);
            this.SoulstormTextBox.Name = "SoulstormTextBox";
            this.SoulstormTextBox.ReadOnly = true;
            this.SoulstormTextBox.Size = new System.Drawing.Size(659, 20);
            this.SoulstormTextBox.TabIndex = 3;
            // 
            // soulstormLabel
            // 
            this.soulstormLabel.AutoSize = true;
            this.soulstormLabel.Dock = System.Windows.Forms.DockStyle.Top;
            this.soulstormLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.soulstormLabel.Location = new System.Drawing.Point(0, 28);
            this.soulstormLabel.Margin = new System.Windows.Forms.Padding(0, 3, 3, 0);
            this.soulstormLabel.Name = "soulstormLabel";
            this.soulstormLabel.Size = new System.Drawing.Size(137, 13);
            this.soulstormLabel.TabIndex = 2;
            this.soulstormLabel.Text = "Your Soulstorm directory";
            // 
            // SoulstormButton
            // 
            this.SoulstormButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.SoulstormButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(90)))), ((int)(((byte)(90)))));
            this.SoulstormButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.SoulstormButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.SoulstormButton.Location = new System.Drawing.Point(822, 25);
            this.SoulstormButton.Name = "SoulstormButton";
            this.SoulstormButton.Size = new System.Drawing.Size(91, 23);
            this.SoulstormButton.TabIndex = 6;
            this.SoulstormButton.Text = "Browse";
            this.SoulstormButton.UseVisualStyleBackColor = false;
            this.SoulstormButton.Click += new System.EventHandler(this.SoulstormButton_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.Orange;
            this.label1.Location = new System.Drawing.Point(163, 5);
            this.label1.Margin = new System.Windows.Forms.Padding(0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(237, 13);
            this.label1.TabIndex = 9;
            this.label1.Text = "Experimental features: use them at your own risk!";
            // 
            // fullscreenCheckBox
            // 
            this.fullscreenCheckBox.AutoSize = true;
            this.fullscreenCheckBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.fullscreenCheckBox.Location = new System.Drawing.Point(5, 38);
            this.fullscreenCheckBox.Margin = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.fullscreenCheckBox.Name = "fullscreenCheckBox";
            this.fullscreenCheckBox.Size = new System.Drawing.Size(246, 17);
            this.fullscreenCheckBox.TabIndex = 29;
            this.fullscreenCheckBox.Text = "-fullscreen: Enables Exclusive Fullscreen mode";
            this.fullscreenCheckBox.UseVisualStyleBackColor = true;
            // 
            // panel3
            // 
            this.panel3.AutoSize = true;
            this.panel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.panel3.Controls.Add(this.startExpansionbutton);
            this.panel3.Controls.Add(this.noFogCheckbox);
            this.panel3.Controls.Add(this.fullscreenCheckBox);
            this.panel3.Controls.Add(this.noprecachemodelsCheckBox);
            this.panel3.Controls.Add(this.mergeButton);
            this.panel3.Controls.Add(this.label1);
            this.panel3.Location = new System.Drawing.Point(15, 168);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(574, 72);
            this.panel3.TabIndex = 30;
            // 
            // startExpansionbutton
            // 
            this.startExpansionbutton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.startExpansionbutton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(90)))), ((int)(((byte)(90)))));
            this.startExpansionbutton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.startExpansionbutton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.startExpansionbutton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.startExpansionbutton.Location = new System.Drawing.Point(337, 29);
            this.startExpansionbutton.Name = "startExpansionbutton";
            this.startExpansionbutton.Size = new System.Drawing.Size(104, 31);
            this.startExpansionbutton.TabIndex = 30;
            this.startExpansionbutton.Text = "Start expansion";
            this.startExpansionbutton.UseVisualStyleBackColor = false;
            this.startExpansionbutton.Click += new System.EventHandler(this.StartExpansionbutton_Click);
            // 
            // ModManagerForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.ClientSize = new System.Drawing.Size(925, 631);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.SoulstormButton);
            this.Controls.Add(this.flowLayoutPanel2);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.flowLayoutPanel1);
            this.Controls.Add(this.AboutkLabel);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.authorLabel);
            this.MinimumSize = new System.Drawing.Size(941, 670);
            this.Name = "ModManagerForm";
            this.Text = "DoW Mod Manager";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.ModManagerForm_Closing);
            this.panel1.ResumeLayout(false);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel1.PerformLayout();
            this.splitContainer1.Panel2.ResumeLayout(false);
            this.splitContainer1.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.fileSystemWatcher1)).EndInit();
            this.flowLayoutPanel1.ResumeLayout(false);
            this.flowLayoutPanel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.flowLayoutPanel2.ResumeLayout(false);
            this.flowLayoutPanel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox)).EndInit();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox currentDirTextBox;
        private System.Windows.Forms.Label currentDirectoryLabel;
        private System.Windows.Forms.Label installedModsLabel;
        private System.Windows.Forms.Label requiredModsLabel;
        private System.Windows.Forms.ListBox requiredModsList;
        private System.Windows.Forms.Button startModButton;
        private System.Windows.Forms.Label authorLabel;
        private System.Windows.Forms.Label advancedStartOptionsLabel;
        private System.Windows.Forms.CheckBox devCheckBox;
        private System.Windows.Forms.CheckBox nomoviesCheckBox;
        private System.Windows.Forms.CheckBox loadUNI_EXTDLLCheckBox;
        private System.Windows.Forms.Button mergeButton;
        private System.Windows.Forms.ListBox installedModsListBox;
        private System.Windows.Forms.Button startVanillaButton;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.IO.FileSystemWatcher fileSystemWatcher1;
        private System.Windows.Forms.Button downloadButton;
        private System.Windows.Forms.Button settingsButton;
        private System.Windows.Forms.LinkLabel AboutkLabel;
        private System.Windows.Forms.Button fixMissingModButton;
        private System.Windows.Forms.Button checkForErrorsButton;
        private System.Windows.Forms.CheckBox noFogCheckbox;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel2;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button open_folder_button;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.RadioButton GOGRadioButton;
        private System.Windows.Forms.RadioButton SteamRadioButton;
        private System.Windows.Forms.CheckBox noprecachemodelsCheckBox;
        private System.Windows.Forms.Button dxvkButton;
        private System.Windows.Forms.Label soulstormLabel;
        private System.Windows.Forms.Button SoulstormButton;
        private System.Windows.Forms.TextBox SoulstormTextBox;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.CheckBox fullscreenCheckBox;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.PictureBox pictureBox;
        private System.Windows.Forms.Button startExpansionbutton;
        private System.Windows.Forms.Button cameraButton;
        private System.Windows.Forms.Button dgVoodoo2Button;
    }
}