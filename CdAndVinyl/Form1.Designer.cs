namespace CdAndVinyl
{
    partial class CdAndVinyl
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CdAndVinyl));
            txtInputType = new TextBox();
            txtInputArtist = new TextBox();
            txtInputTitle = new TextBox();
            txtTitle = new Label();
            txtArtist = new Label();
            txtType = new Label();
            btInput = new Button();
            DataGridCvUi = new DataGridView();
            titleDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            artistDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            typeDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            mediumBindingSource = new BindingSource(components);
            txtNotice = new Label();
            delete_bt = new Button();
            ((System.ComponentModel.ISupportInitialize)DataGridCvUi).BeginInit();
            ((System.ComponentModel.ISupportInitialize)mediumBindingSource).BeginInit();
            SuspendLayout();
            // 
            // txtInputType
            // 
            txtInputType.Location = new Point(172, 531);
            txtInputType.Name = "txtInputType";
            txtInputType.Size = new Size(311, 23);
            txtInputType.TabIndex = 0;
            // 
            // txtInputArtist
            // 
            txtInputArtist.Location = new Point(172, 502);
            txtInputArtist.Name = "txtInputArtist";
            txtInputArtist.Size = new Size(311, 23);
            txtInputArtist.TabIndex = 1;
            // 
            // txtInputTitle
            // 
            txtInputTitle.Location = new Point(172, 473);
            txtInputTitle.Name = "txtInputTitle";
            txtInputTitle.Size = new Size(311, 23);
            txtInputTitle.TabIndex = 3;
            // 
            // txtTitle
            // 
            txtTitle.AutoSize = true;
            txtTitle.Font = new Font("Verdana", 9F, FontStyle.Bold);
            txtTitle.Location = new Point(52, 476);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(77, 14);
            txtTitle.TabIndex = 4;
            txtTitle.Text = "Input-Title";
            // 
            // txtArtist
            // 
            txtArtist.AutoSize = true;
            txtArtist.Font = new Font("Verdana", 9F, FontStyle.Bold);
            txtArtist.Location = new Point(48, 505);
            txtArtist.Name = "txtArtist";
            txtArtist.Size = new Size(84, 14);
            txtArtist.TabIndex = 5;
            txtArtist.Text = "Input-Artist";
            // 
            // txtType
            // 
            txtType.AutoSize = true;
            txtType.Font = new Font("Verdana", 9F, FontStyle.Bold);
            txtType.Location = new Point(20, 534);
            txtType.Name = "txtType";
            txtType.Size = new Size(137, 14);
            txtType.TabIndex = 6;
            txtType.Text = "Input-Medium-Type";
            // 
            // btInput
            // 
            btInput.Location = new Point(501, 505);
            btInput.Name = "btInput";
            btInput.Size = new Size(85, 23);
            btInput.TabIndex = 7;
            btInput.Text = "Input choice";
            btInput.UseVisualStyleBackColor = true;
            btInput.Click += btInput_Click;
            // 
            // DataGridCvUi
            // 
            DataGridCvUi.AutoGenerateColumns = false;
            DataGridCvUi.BackgroundColor = SystemColors.ActiveCaption;
            DataGridCvUi.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DataGridCvUi.Columns.AddRange(new DataGridViewColumn[] { titleDataGridViewTextBoxColumn, artistDataGridViewTextBoxColumn, typeDataGridViewTextBoxColumn });
            DataGridCvUi.DataSource = mediumBindingSource;
            DataGridCvUi.Location = new Point(101, 12);
            DataGridCvUi.Name = "DataGridCvUi";
            DataGridCvUi.Size = new Size(403, 420);
            DataGridCvUi.TabIndex = 8;
            // 
            // titleDataGridViewTextBoxColumn
            // 
            titleDataGridViewTextBoxColumn.DataPropertyName = "Title";
            titleDataGridViewTextBoxColumn.HeaderText = "Title";
            titleDataGridViewTextBoxColumn.Name = "titleDataGridViewTextBoxColumn";
            titleDataGridViewTextBoxColumn.Width = 120;
            // 
            // artistDataGridViewTextBoxColumn
            // 
            artistDataGridViewTextBoxColumn.DataPropertyName = "Artist";
            artistDataGridViewTextBoxColumn.HeaderText = "Artist";
            artistDataGridViewTextBoxColumn.Name = "artistDataGridViewTextBoxColumn";
            artistDataGridViewTextBoxColumn.Width = 120;
            // 
            // typeDataGridViewTextBoxColumn
            // 
            typeDataGridViewTextBoxColumn.DataPropertyName = "Type";
            typeDataGridViewTextBoxColumn.HeaderText = "Type";
            typeDataGridViewTextBoxColumn.Name = "typeDataGridViewTextBoxColumn";
            typeDataGridViewTextBoxColumn.Width = 120;
            // 
            // mediumBindingSource
            // 
            mediumBindingSource.DataSource = typeof(Medium);
            // 
            // txtNotice
            // 
            txtNotice.AutoSize = true;
            txtNotice.Font = new Font("Verdana", 9F, FontStyle.Italic);
            txtNotice.ForeColor = Color.Red;
            txtNotice.Location = new Point(266, 446);
            txtNotice.Name = "txtNotice";
            txtNotice.Size = new Size(0, 14);
            txtNotice.TabIndex = 9;
            // 
            // delete_bt
            // 
            delete_bt.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            delete_bt.ForeColor = Color.Red;
            delete_bt.Location = new Point(526, 23);
            delete_bt.Name = "delete_bt";
            delete_bt.Size = new Size(75, 53);
            delete_bt.TabIndex = 10;
            delete_bt.Text = "DELETE LIBARY";
            delete_bt.UseVisualStyleBackColor = true;
            delete_bt.Click += delete_bt_Click;
            // 
            // CdAndVinyl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            BackColor = SystemColors.Highlight;
            ClientSize = new Size(613, 586);
            Controls.Add(delete_bt);
            Controls.Add(txtNotice);
            Controls.Add(DataGridCvUi);
            Controls.Add(btInput);
            Controls.Add(txtType);
            Controls.Add(txtArtist);
            Controls.Add(txtTitle);
            Controls.Add(txtInputTitle);
            Controls.Add(txtInputArtist);
            Controls.Add(txtInputType);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "CdAndVinyl";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)DataGridCvUi).EndInit();
            ((System.ComponentModel.ISupportInitialize)mediumBindingSource).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtInputType;
        private TextBox txtInputArtist;
        private TextBox txtInputTitle;
        private Label txtArtist;
        private Label txtTitle;
        private Label txtType;
        private Button btInput;
        private DataGridView DataGridCvUi;
        private BindingSource mediumBindingSource;
        private DataGridViewTextBoxColumn titleDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn artistDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn typeDataGridViewTextBoxColumn;
        private Label txtNotice;
        private Button delete_bt;
    }
}
