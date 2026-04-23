namespace PochitaScript
{
    partial class FormPochita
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
            splitContainerInterfaz = new SplitContainer();
            buttonLimpiar = new Button();
            buttonCompilar = new Button();
            richTextBoxCodigoFuente = new RichTextBox();
            tabControlTEA = new TabControl();
            tabPage1 = new TabPage();
            dataGridViewTokens = new DataGridView();
            tabPage2 = new TabPage();
            dataGridViewErrores = new DataGridView();
            tabPageTEA = new TabPage();
            treeViewArbol = new TreeView();
            ((System.ComponentModel.ISupportInitialize)splitContainerInterfaz).BeginInit();
            splitContainerInterfaz.Panel1.SuspendLayout();
            splitContainerInterfaz.Panel2.SuspendLayout();
            splitContainerInterfaz.SuspendLayout();
            tabControlTEA.SuspendLayout();
            tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewTokens).BeginInit();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewErrores).BeginInit();
            tabPageTEA.SuspendLayout();
            SuspendLayout();
            // 
            // splitContainerInterfaz
            // 
            splitContainerInterfaz.Dock = DockStyle.Fill;
            splitContainerInterfaz.Location = new Point(0, 0);
            splitContainerInterfaz.Name = "splitContainerInterfaz";
            splitContainerInterfaz.Orientation = Orientation.Horizontal;
            // 
            // splitContainerInterfaz.Panel1
            // 
            splitContainerInterfaz.Panel1.Controls.Add(buttonLimpiar);
            splitContainerInterfaz.Panel1.Controls.Add(buttonCompilar);
            splitContainerInterfaz.Panel1.Controls.Add(richTextBoxCodigoFuente);
            // 
            // splitContainerInterfaz.Panel2
            // 
            splitContainerInterfaz.Panel2.Controls.Add(tabControlTEA);
            splitContainerInterfaz.Size = new Size(1400, 727);
            splitContainerInterfaz.SplitterDistance = 429;
            splitContainerInterfaz.TabIndex = 0;
            // 
            // buttonLimpiar
            // 
            buttonLimpiar.Location = new Point(112, 22);
            buttonLimpiar.Name = "buttonLimpiar";
            buttonLimpiar.Size = new Size(94, 29);
            buttonLimpiar.TabIndex = 2;
            buttonLimpiar.Text = "Limpiar";
            buttonLimpiar.UseVisualStyleBackColor = true;
            // 
            // buttonCompilar
            // 
            buttonCompilar.Location = new Point(12, 22);
            buttonCompilar.Name = "buttonCompilar";
            buttonCompilar.Size = new Size(94, 29);
            buttonCompilar.TabIndex = 1;
            buttonCompilar.Text = "Compilar";
            buttonCompilar.UseVisualStyleBackColor = true;
            // 
            // richTextBoxCodigoFuente
            // 
            richTextBoxCodigoFuente.Dock = DockStyle.Bottom;
            richTextBoxCodigoFuente.Location = new Point(0, 57);
            richTextBoxCodigoFuente.Name = "richTextBoxCodigoFuente";
            richTextBoxCodigoFuente.Size = new Size(1400, 372);
            richTextBoxCodigoFuente.TabIndex = 0;
            richTextBoxCodigoFuente.Text = "";
            // 
            // tabControlTEA
            // 
            tabControlTEA.Controls.Add(tabPage1);
            tabControlTEA.Controls.Add(tabPage2);
            tabControlTEA.Controls.Add(tabPageTEA);
            tabControlTEA.Dock = DockStyle.Fill;
            tabControlTEA.Location = new Point(0, 0);
            tabControlTEA.Name = "tabControlTEA";
            tabControlTEA.SelectedIndex = 0;
            tabControlTEA.Size = new Size(1400, 294);
            tabControlTEA.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(dataGridViewTokens);
            tabPage1.Location = new Point(4, 29);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(1392, 261);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Tokens";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // dataGridViewTokens
            // 
            dataGridViewTokens.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewTokens.Dock = DockStyle.Fill;
            dataGridViewTokens.Location = new Point(3, 3);
            dataGridViewTokens.Name = "dataGridViewTokens";
            dataGridViewTokens.RowHeadersWidth = 51;
            dataGridViewTokens.Size = new Size(1386, 255);
            dataGridViewTokens.TabIndex = 0;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(dataGridViewErrores);
            tabPage2.Location = new Point(4, 29);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(1392, 261);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Errores";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // dataGridViewErrores
            // 
            dataGridViewErrores.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewErrores.Dock = DockStyle.Fill;
            dataGridViewErrores.Location = new Point(3, 3);
            dataGridViewErrores.Name = "dataGridViewErrores";
            dataGridViewErrores.RowHeadersWidth = 51;
            dataGridViewErrores.Size = new Size(1386, 255);
            dataGridViewErrores.TabIndex = 0;
            // 
            // tabPageTEA
            // 
            tabPageTEA.Controls.Add(treeViewArbol);
            tabPageTEA.Location = new Point(4, 29);
            tabPageTEA.Name = "tabPageTEA";
            tabPageTEA.Padding = new Padding(3);
            tabPageTEA.Size = new Size(1392, 261);
            tabPageTEA.TabIndex = 2;
            tabPageTEA.Text = "Arbol";
            tabPageTEA.UseVisualStyleBackColor = true;
            // 
            // treeViewArbol
            // 
            treeViewArbol.Dock = DockStyle.Fill;
            treeViewArbol.Location = new Point(3, 3);
            treeViewArbol.Name = "treeViewArbol";
            treeViewArbol.Size = new Size(1386, 255);
            treeViewArbol.TabIndex = 0;
            // 
            // FormPochita
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1400, 727);
            Controls.Add(splitContainerInterfaz);
            Name = "FormPochita";
            Text = "PochitaScript";
            Load += FormPochita_Load;
            splitContainerInterfaz.Panel1.ResumeLayout(false);
            splitContainerInterfaz.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainerInterfaz).EndInit();
            splitContainerInterfaz.ResumeLayout(false);
            tabControlTEA.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewTokens).EndInit();
            tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewErrores).EndInit();
            tabPageTEA.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private SplitContainer splitContainerInterfaz;
        private RichTextBox richTextBoxCodigoFuente;
        private TabControl tabControlTEA;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private TabPage tabPageTEA;
        private Button buttonLimpiar;
        private Button buttonCompilar;
        private DataGridView dataGridViewTokens;
        private DataGridView dataGridViewErrores;
        private TreeView treeViewArbol;
    }
}
