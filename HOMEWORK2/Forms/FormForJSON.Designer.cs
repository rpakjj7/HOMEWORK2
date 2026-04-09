namespace JSONForm
{
    partial class FormForJSON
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            MainGrid = new DataGridView();
            Loadbtn = new Button();
            pictureBox1 = new PictureBox();
            MainTree = new TreeView();
            Backbtn = new Button();
            panel1 = new Panel();
            ((System.ComponentModel.ISupportInitialize)MainGrid).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // MainGrid
            // 
            MainGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            MainGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            MainGrid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            MainGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Window;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            MainGrid.DefaultCellStyle = dataGridViewCellStyle1;
            MainGrid.Location = new Point(408, 2);
            MainGrid.Name = "MainGrid";
            MainGrid.ReadOnly = true;
            MainGrid.RowHeadersWidth = 51;
            MainGrid.Size = new Size(392, 447);
            MainGrid.TabIndex = 0;
            // 
            // Loadbtn
            // 
            Loadbtn.Location = new Point(198, 12);
            Loadbtn.Name = "Loadbtn";
            Loadbtn.Size = new Size(180, 119);
            Loadbtn.TabIndex = 2;
            Loadbtn.Text = "Загрузить файл";
            Loadbtn.UseVisualStyleBackColor = true;
            Loadbtn.Click += Loadbtn_Click_1;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = HOMEWORK2.Properties.Resources.hN0KlGUIijPzRiksK9sFbBNg7JV3W7ODwbbAqFtVOlIYFU_kdx0maFvtJDw_UfKid4mxLC7w8LOjCI_SbgAeaKhj;
            pictureBox1.Location = new Point(12, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(180, 119);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 6;
            pictureBox1.TabStop = false;
            // 
            // MainTree
            // 
            MainTree.Location = new Point(12, 137);
            MainTree.Name = "MainTree";
            MainTree.Size = new Size(180, 121);
            MainTree.TabIndex = 7;
            MainTree.AfterSelect += MainTree_AfterSelect_1;
            // 
            // Backbtn
            // 
            Backbtn.Location = new Point(198, 137);
            Backbtn.Name = "Backbtn";
            Backbtn.Size = new Size(180, 119);
            Backbtn.TabIndex = 8;
            Backbtn.Text = "Назад";
            Backbtn.UseVisualStyleBackColor = true;
            Backbtn.Click += Backbtn_Click_1;
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            panel1.BackColor = SystemColors.Highlight;
            panel1.Location = new Point(384, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(10, 467);
            panel1.TabIndex = 9;
            // 
            // FormForJSON
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(panel1);
            Controls.Add(Backbtn);
            Controls.Add(MainTree);
            Controls.Add(pictureBox1);
            Controls.Add(Loadbtn);
            Controls.Add(MainGrid);
            Name = "FormForJSON";
            Text = "Работа с JSON файлом";
            WindowState = FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)MainGrid).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView MainGrid;
        private Button Loadbtn;
        private PictureBox pictureBox1;
        private TreeView MainTree;
        private Button Backbtn;
        private Panel panel1;
    }
}