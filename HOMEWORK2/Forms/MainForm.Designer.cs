namespace MajorForm
{
    partial class MainForm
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
            lblForMainMenu = new Label();
            btnForXml = new Button();
            btnForJson = new Button();
            SuspendLayout();
            // 
            // lblForMainMenu
            // 
            lblForMainMenu.Anchor = AnchorStyles.Top;
            lblForMainMenu.AutoSize = true;
            lblForMainMenu.Font = new Font("Times New Roman", 36F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lblForMainMenu.Location = new Point(200, 9);
            lblForMainMenu.Name = "lblForMainMenu";
            lblForMainMenu.Size = new Size(391, 68);
            lblForMainMenu.TabIndex = 0;
            lblForMainMenu.Text = "Главное меню";
            // 
            // btnForXml
            // 
            btnForXml.Anchor = AnchorStyles.None;
            btnForXml.AutoSize = true;
            btnForXml.Location = new Point(300, 206);
            btnForXml.Name = "btnForXml";
            btnForXml.Size = new Size(193, 110);
            btnForXml.TabIndex = 1;
            btnForXml.Text = "Перейти к работе с XML";
            btnForXml.UseVisualStyleBackColor = true;
            btnForXml.Click += btnForXml_Click;
            // 
            // btnForJson
            // 
            btnForJson.Anchor = AnchorStyles.None;
            btnForJson.AutoSize = true;
            btnForJson.Location = new Point(300, 90);
            btnForJson.Name = "btnForJson";
            btnForJson.Size = new Size(193, 110);
            btnForJson.TabIndex = 2;
            btnForJson.Text = "Перейти к работе с JSON";
            btnForJson.UseVisualStyleBackColor = true;
            btnForJson.Click += btnForJson_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnForJson);
            Controls.Add(btnForXml);
            Controls.Add(lblForMainMenu);
            Name = "MainForm";
            Text = "Гланое меню";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblForMainMenu;
        private Button btnForXml;
        private Button btnForJson;
    }
}
