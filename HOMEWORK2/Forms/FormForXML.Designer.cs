namespace XMLForm
{
    partial class FormForXML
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
            components = new System.ComponentModel.Container();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormForXML));
            MainGrid = new DataGridView();
            Loadbtn = new Button();
            Backbtn = new Button();
            imageList1 = new ImageList(components);
            MainTree = new TreeView();
            pictureBox1 = new PictureBox();
            pnl = new Panel();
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
            MainGrid.Location = new Point(393, 0);
            MainGrid.Name = "MainGrid";
            MainGrid.ReadOnly = true;
            MainGrid.RowHeadersWidth = 51;
            MainGrid.Size = new Size(408, 450);
            MainGrid.TabIndex = 0;
            // 
            // Loadbtn
            // 
            Loadbtn.Location = new Point(187, 0);
            Loadbtn.Name = "Loadbtn";
            Loadbtn.Size = new Size(180, 119);
            Loadbtn.TabIndex = 1;
            Loadbtn.Text = "Загрузить файл";
            Loadbtn.UseVisualStyleBackColor = true;
            Loadbtn.Click += Loadbtn_Click;
            // 
            // Backbtn
            // 
            Backbtn.Location = new Point(187, 125);
            Backbtn.Name = "Backbtn";
            Backbtn.Size = new Size(180, 119);
            Backbtn.TabIndex = 2;
            Backbtn.Text = "Назад";
            Backbtn.UseVisualStyleBackColor = true;
            Backbtn.Click += Backbtn_Click;
            // 
            // imageList1
            // 
            imageList1.ColorDepth = ColorDepth.Depth32Bit;
            imageList1.ImageStream = (ImageListStreamer)resources.GetObject("imageList1.ImageStream");
            imageList1.TransparentColor = Color.Transparent;
            imageList1.Images.SetKeyName(0, "hN0KlGUIijPzRiksK9sFbBNg7JV3W7ODwbbAqFtVOlIYFU_kdx0maFvtJDw_UfKid4mxLC7w8LOjCI-SbgAeaKhj.jpg");
            // 
            // MainTree
            // 
            MainTree.ImageIndex = 0;
            MainTree.ImageList = imageList1;
            MainTree.Location = new Point(1, 125);
            MainTree.Name = "MainTree";
            MainTree.SelectedImageIndex = 0;
            MainTree.Size = new Size(180, 121);
            MainTree.TabIndex = 4;
            MainTree.AfterSelect += MainTree_AfterSelect;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = HOMEWORK2.Properties.Resources.hN0KlGUIijPzRiksK9sFbBNg7JV3W7ODwbbAqFtVOlIYFU_kdx0maFvtJDw_UfKid4mxLC7w8LOjCI_SbgAeaKhj;
            pictureBox1.Location = new Point(1, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(180, 119);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 5;
            pictureBox1.TabStop = false;
            // 
            // pnl
            // 
            pnl.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            pnl.BackColor = SystemColors.MenuHighlight;
            pnl.Location = new Point(377, 0);
            pnl.Name = "pnl";
            pnl.Size = new Size(10, 461);
            pnl.TabIndex = 6;
            // 
            // FormForXML
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(pnl);
            Controls.Add(MainGrid);
            Controls.Add(MainTree);
            Controls.Add(Loadbtn);
            Controls.Add(Backbtn);
            Controls.Add(pictureBox1);
            Name = "FormForXML";
            Text = "Работа с XML файлом";
            WindowState = FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)MainGrid).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView MainGrid;
        private Button Loadbtn;
        private Button Backbtn;
        private TreeView treeView;
        private ImageList imageList1;
        private TreeView MainTree;
        private PictureBox pictureBox1;
        private Panel pnl;
    }
}