namespace Decorator
{
    partial class S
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
            CurveGeneration = new Button();
            VisualizationScheme1 = new Panel();
            VisualizationScheme2 = new Panel();
            SavePanel1 = new Button();
            SavePanel2 = new Button();
            label1 = new Label();
            label2 = new Label();
            Change = new Button();
            Undo = new Button();
            SuspendLayout();
            // 
            // CurveGeneration
            // 
            CurveGeneration.Location = new System.Drawing.Point(516, 5);
            CurveGeneration.Name = "CurveGeneration";
            CurveGeneration.Size = new Size(250, 50);
            CurveGeneration.TabIndex = 2;
            CurveGeneration.Text = "Генерация кривых";
            CurveGeneration.UseVisualStyleBackColor = true;
            CurveGeneration.Click += CurveGeneration_Click;
            // 
            // VisualizationScheme1
            // 
            VisualizationScheme1.Location = new System.Drawing.Point(2, 61);
            VisualizationScheme1.Name = "VisualizationScheme1";
            VisualizationScheme1.Size = new Size(623, 357);
            VisualizationScheme1.TabIndex = 3;
            // 
            // VisualizationScheme2
            // 
            VisualizationScheme2.Location = new System.Drawing.Point(631, 61);
            VisualizationScheme2.Name = "VisualizationScheme2";
            VisualizationScheme2.Size = new Size(632, 357);
            VisualizationScheme2.TabIndex = 4;
            // 
            // SavePanel1
            // 
            SavePanel1.Location = new System.Drawing.Point(12, 424);
            SavePanel1.Name = "SavePanel1";
            SavePanel1.Size = new Size(250, 50);
            SavePanel1.TabIndex = 5;
            SavePanel1.Text = "Сохранить в SVG-файле";
            SavePanel1.UseVisualStyleBackColor = true;
            SavePanel1.Click += SavePanel1_Click;
            // 
            // SavePanel2
            // 
            SavePanel2.Location = new System.Drawing.Point(982, 424);
            SavePanel2.Name = "SavePanel2";
            SavePanel2.Size = new Size(250, 50);
            SavePanel2.TabIndex = 6;
            SavePanel2.Text = "Сохранить в SVG-файле";
            SavePanel2.UseVisualStyleBackColor = true;
            SavePanel2.Click += SavePanel2_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new System.Drawing.Point(200, 26);
            label1.Name = "label1";
            label1.Size = new Size(166, 20);
            label1.TabIndex = 7;
            label1.Text = "Схема визуализации 1";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new System.Drawing.Point(913, 26);
            label2.Name = "label2";
            label2.Size = new Size(166, 20);
            label2.TabIndex = 8;
            label2.Text = "Схема визуализации 2";
            // 
            // Change
            // 
            Change.Location = new System.Drawing.Point(315, 424);
            Change.Name = "Change";
            Change.Size = new Size(250, 50);
            Change.TabIndex = 9;
            Change.Text = "Изменить";
            Change.UseVisualStyleBackColor = true;
            Change.Click += Change_Click;
            // 
            // Undo
            // 
            Undo.Location = new System.Drawing.Point(670, 424);
            Undo.Name = "Undo";
            Undo.Size = new Size(250, 50);
            Undo.TabIndex = 10;
            Undo.Text = "Отменить";
            Undo.UseVisualStyleBackColor = true;
            Undo.Click += Undo_Click;
            // 
            // S
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1263, 490);
            Controls.Add(Undo);
            Controls.Add(Change);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(SavePanel2);
            Controls.Add(SavePanel1);
            Controls.Add(VisualizationScheme2);
            Controls.Add(VisualizationScheme1);
            Controls.Add(CurveGeneration);
            Name = "S";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button CurveGeneration;
        private Panel VisualizationScheme1;
        private Panel VisualizationScheme2;
        private Button SavePanel1;
        private Button SavePanel2;
        private Label label1;
        private Label label2;
        private Button Change;
        private Button Undo;
    }
}
