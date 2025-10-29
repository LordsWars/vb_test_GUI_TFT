namespace WinFormsApp1 // <-- Замените на имя вашего проекта
{
    partial class Form1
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
            splitContainer1 = new SplitContainer();
            splitContainer3 = new SplitContainer();
            treeView1 = new TreeView();
            label1 = new Label();
            propertyGrid1 = new PropertyGrid();
            label4 = new Label();
            splitContainer2 = new SplitContainer();
            button3 = new Button();
            button2 = new Button();
            button1 = new Button();
            label2 = new Label();
            label3 = new Label();
            menuStrip1 = new MenuStrip();
            файлToolStripMenuItem = new ToolStripMenuItem();
            сохранитьсToolStripMenuItem = new ToolStripMenuItem();
            загрузитьсToolStripMenuItem = new ToolStripMenuItem();
            gUIToolStripMenuItem = new ToolStripMenuItem();
            создатьНовыйЭкранToolStripMenuItem = new ToolStripMenuItem();
            создатьНовоеОкноToolStripMenuItem = new ToolStripMenuItem();
            помощьToolStripMenuItem = new ToolStripMenuItem();
            помощьGUIToolStripMenuItem = new ToolStripMenuItem();
            оПрограммеToolStripMenuItem = new ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer3).BeginInit();
            splitContainer3.Panel1.SuspendLayout();
            splitContainer3.Panel2.SuspendLayout();
            splitContainer3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer2).BeginInit();
            splitContainer2.Panel1.SuspendLayout();
            splitContainer2.Panel2.SuspendLayout();
            splitContainer2.SuspendLayout();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 24);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(splitContainer3);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(splitContainer2);
            splitContainer1.Size = new Size(933, 639);
            splitContainer1.SplitterDistance = 311;
            splitContainer1.TabIndex = 0;
            // 
            // splitContainer3
            // 
            splitContainer3.Dock = DockStyle.Fill;
            splitContainer3.Location = new Point(0, 0);
            splitContainer3.Name = "splitContainer3";
            splitContainer3.Orientation = Orientation.Horizontal;
            // 
            // splitContainer3.Panel1
            // 
            splitContainer3.Panel1.Controls.Add(treeView1);
            splitContainer3.Panel1.Controls.Add(label1);
            // 
            // splitContainer3.Panel2
            // 
            splitContainer3.Panel2.Controls.Add(propertyGrid1);
            splitContainer3.Panel2.Controls.Add(label4);
            splitContainer3.Size = new Size(311, 639);
            splitContainer3.SplitterDistance = 321;
            splitContainer3.TabIndex = 0;
            // 
            // treeView1
            // 
            treeView1.Location = new Point(0, 22);
            treeView1.Name = "treeView1";
            treeView1.Size = new Size(303, 296);
            treeView1.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 4);
            label1.Name = "label1";
            label1.Size = new Size(76, 15);
            label1.TabIndex = 0;
            label1.Text = "Дерево GUI";
            // 
            // propertyGrid1
            // 
            propertyGrid1.Location = new Point(0, 22);
            propertyGrid1.Name = "propertyGrid1";
            propertyGrid1.Size = new Size(308, 228);
            propertyGrid1.TabIndex = 1;
            propertyGrid1.Click += propertyGrid1_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(4, 4);
            label4.Name = "label4";
            label4.Size = new Size(60, 15);
            label4.TabIndex = 0;
            label4.Text = "Свойства";
            // 
            // splitContainer2
            // 
            splitContainer2.Dock = DockStyle.Fill;
            splitContainer2.Location = new Point(0, 0);
            splitContainer2.Name = "splitContainer2";
            // 
            // splitContainer2.Panel1
            // 
            splitContainer2.Panel1.Controls.Add(button3);
            splitContainer2.Panel1.Controls.Add(button2);
            splitContainer2.Panel1.Controls.Add(button1);
            splitContainer2.Panel1.Controls.Add(label2);
            // 
            // splitContainer2.Panel2
            // 
            splitContainer2.Panel2.Controls.Add(label3);
            splitContainer2.Size = new Size(618, 639);
            splitContainer2.SplitterDistance = 414;
            splitContainer2.TabIndex = 0;
            // 
            // button3
            // 
            button3.Location = new Point(336, 613);
            button3.Name = "button3";
            button3.Size = new Size(75, 23);
            button3.TabIndex = 3;
            button3.Text = "1:10";
            button3.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.Location = new Point(161, 613);
            button2.Name = "button2";
            button2.Size = new Size(75, 23);
            button2.TabIndex = 2;
            button2.Text = "1:5";
            button2.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            button1.Location = new Point(5, 613);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 1;
            button1.Text = "1:1";
            button1.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(5, 4);
            label2.Name = "label2";
            label2.Size = new Size(66, 15);
            label2.TabIndex = 0;
            label2.Text = "Экран GUI";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(5, 4);
            label3.Name = "label3";
            label3.Size = new Size(91, 15);
            label3.TabIndex = 0;
            label3.Text = "Элементы GUI";
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { файлToolStripMenuItem, gUIToolStripMenuItem, помощьToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(933, 24);
            menuStrip1.TabIndex = 2;
            menuStrip1.Text = "menuStrip1";
            // 
            // файлToolStripMenuItem
            // 
            файлToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { сохранитьсToolStripMenuItem, загрузитьсToolStripMenuItem });
            файлToolStripMenuItem.Name = "файлToolStripMenuItem";
            файлToolStripMenuItem.Size = new Size(50, 20);
            файлToolStripMenuItem.Text = "Файл";
            // 
            // сохранитьсToolStripMenuItem
            // 
            сохранитьсToolStripMenuItem.Name = "сохранитьсToolStripMenuItem";
            сохранитьсToolStripMenuItem.Size = new Size(180, 22);
            сохранитьсToolStripMenuItem.Text = "Сохранить *.с";
            // 
            // загрузитьсToolStripMenuItem
            // 
            загрузитьсToolStripMenuItem.Name = "загрузитьсToolStripMenuItem";
            загрузитьсToolStripMenuItem.Size = new Size(180, 22);
            загрузитьсToolStripMenuItem.Text = "Загрузить *.с";
            // 
            // gUIToolStripMenuItem
            // 
            gUIToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { создатьНовыйЭкранToolStripMenuItem, создатьНовоеОкноToolStripMenuItem });
            gUIToolStripMenuItem.Name = "gUIToolStripMenuItem";
            gUIToolStripMenuItem.Size = new Size(41, 20);
            gUIToolStripMenuItem.Text = "GUI";
            // 
            // создатьНовыйЭкранToolStripMenuItem
            // 
            создатьНовыйЭкранToolStripMenuItem.Name = "создатьНовыйЭкранToolStripMenuItem";
            создатьНовыйЭкранToolStripMenuItem.Size = new Size(197, 22);
            создатьНовыйЭкранToolStripMenuItem.Text = "Создать новый экран";
            // 
            // создатьНовоеОкноToolStripMenuItem
            // 
            создатьНовоеОкноToolStripMenuItem.Name = "создатьНовоеОкноToolStripMenuItem";
            создатьНовоеОкноToolStripMenuItem.Size = new Size(197, 22);
            создатьНовоеОкноToolStripMenuItem.Text = "Создать новое Окно";
            // 
            // помощьToolStripMenuItem
            // 
            помощьToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { помощьGUIToolStripMenuItem, оПрограммеToolStripMenuItem });
            помощьToolStripMenuItem.Name = "помощьToolStripMenuItem";
            помощьToolStripMenuItem.Size = new Size(69, 20);
            помощьToolStripMenuItem.Text = "Помощь";
            // 
            // помощьGUIToolStripMenuItem
            // 
            помощьGUIToolStripMenuItem.Name = "помощьGUIToolStripMenuItem";
            помощьGUIToolStripMenuItem.Size = new Size(180, 22);
            помощьGUIToolStripMenuItem.Text = "Помощь GUI";
            // 
            // оПрограммеToolStripMenuItem
            // 
            оПрограммеToolStripMenuItem.Name = "оПрограммеToolStripMenuItem";
            оПрограммеToolStripMenuItem.Size = new Size(180, 22);
            оПрограммеToolStripMenuItem.Text = "О программе";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(933, 663);
            Controls.Add(splitContainer1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Margin = new Padding(4, 3, 4, 3);
            Name = "Form1";
            Text = "Form1";
            WindowState = FormWindowState.Maximized;
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            splitContainer3.Panel1.ResumeLayout(false);
            splitContainer3.Panel1.PerformLayout();
            splitContainer3.Panel2.ResumeLayout(false);
            splitContainer3.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer3).EndInit();
            splitContainer3.ResumeLayout(false);
            splitContainer2.Panel1.ResumeLayout(false);
            splitContainer2.Panel1.PerformLayout();
            splitContainer2.Panel2.ResumeLayout(false);
            splitContainer2.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer2).EndInit();
            splitContainer2.ResumeLayout(false);
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion
        private MenuStrip menuStrip1;
        private SplitContainer splitContainer1;
        private SplitContainer splitContainer3;
        private SplitContainer splitContainer2;
        private TreeView treeView1;
        private Label label1;
        private PropertyGrid propertyGrid1;
        private Label label4;
        private Label label2;
        private Label label3;
        private Button button3;
        private Button button2;
        private Button button1;
        
        private ToolStripMenuItem файлToolStripMenuItem;
        private ToolStripMenuItem сохранитьсToolStripMenuItem;
        private ToolStripMenuItem загрузитьсToolStripMenuItem;
        private ToolStripMenuItem gUIToolStripMenuItem;
        private ToolStripMenuItem создатьНовыйЭкранToolStripMenuItem;
        private ToolStripMenuItem создатьНовоеОкноToolStripMenuItem;
        private ToolStripMenuItem помощьToolStripMenuItem;
        private ToolStripMenuItem помощьGUIToolStripMenuItem;
        private ToolStripMenuItem оПрограммеToolStripMenuItem;
    }
}
