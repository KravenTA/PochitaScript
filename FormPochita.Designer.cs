namespace PochitaScript
{
    partial class FormPochita
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
            splitContainerInterfaz = new SplitContainer();
            tableLayoutPanelEditor = new TableLayoutPanel();
            panelBotones = new Panel();
            buttonCompilar = new Button();
            buttonLimpiar = new Button();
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
            tableLayoutPanelEditor.SuspendLayout();
            panelBotones.SuspendLayout();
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
            splitContainerInterfaz.BackColor = Color.FromArgb(58, 26, 26);
            splitContainerInterfaz.Dock = DockStyle.Fill;
            splitContainerInterfaz.Location = new Point(0, 0);
            splitContainerInterfaz.Name = "splitContainerInterfaz";
            // 
            // splitContainerInterfaz.Panel1
            // 
            splitContainerInterfaz.Panel1.BackColor = Color.FromArgb(26, 16, 16);
            splitContainerInterfaz.Panel1.Controls.Add(tableLayoutPanelEditor);
            // 
            // splitContainerInterfaz.Panel2
            // 
            splitContainerInterfaz.Panel2.BackColor = Color.FromArgb(26, 16, 16);
            splitContainerInterfaz.Panel2.Controls.Add(tabControlTEA);
            splitContainerInterfaz.Size = new Size(1400, 727);
            splitContainerInterfaz.SplitterDistance = 354;
            splitContainerInterfaz.TabIndex = 0;
            // 
            // tableLayoutPanelEditor
            // 
            tableLayoutPanelEditor.BackColor = Color.FromArgb(26, 16, 16);
            tableLayoutPanelEditor.ColumnCount = 1;
            tableLayoutPanelEditor.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanelEditor.Controls.Add(panelBotones, 0, 0);
            tableLayoutPanelEditor.Controls.Add(richTextBoxCodigoFuente, 0, 1);
            tableLayoutPanelEditor.Dock = DockStyle.Fill;
            tableLayoutPanelEditor.Location = new Point(0, 0);
            tableLayoutPanelEditor.Name = "tableLayoutPanelEditor";
            tableLayoutPanelEditor.RowCount = 2;
            tableLayoutPanelEditor.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tableLayoutPanelEditor.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanelEditor.Size = new Size(354, 727);
            tableLayoutPanelEditor.TabIndex = 4;
            // 
            // panelBotones
            // 
            panelBotones.BackColor = Color.FromArgb(44, 21, 21);
            panelBotones.Controls.Add(buttonCompilar);
            panelBotones.Controls.Add(buttonLimpiar);
            panelBotones.Dock = DockStyle.Fill;
            panelBotones.Location = new Point(3, 3);
            panelBotones.Name = "panelBotones";
            panelBotones.Size = new Size(348, 34);
            panelBotones.TabIndex = 3;
            // 
            // buttonCompilar
            // 
            buttonCompilar.BackColor = Color.FromArgb(204, 34, 0);
            buttonCompilar.FlatAppearance.BorderColor = Color.FromArgb(122, 16, 0);
            buttonCompilar.FlatAppearance.MouseOverBackColor = Color.FromArgb(180, 30, 0);
            buttonCompilar.FlatStyle = FlatStyle.Flat;
            buttonCompilar.Font = new Font("Consolas", 9F, FontStyle.Bold);
            buttonCompilar.ForeColor = Color.White;
            buttonCompilar.Location = new Point(3, 3);
            buttonCompilar.Name = "buttonCompilar";
            buttonCompilar.Size = new Size(94, 29);
            buttonCompilar.TabIndex = 1;
            buttonCompilar.Text = "Compilar";
            buttonCompilar.UseVisualStyleBackColor = false;
            // 
            // buttonLimpiar
            // 
            buttonLimpiar.BackColor = Color.FromArgb(122, 16, 0);
            buttonLimpiar.FlatAppearance.BorderColor = Color.FromArgb(58, 26, 26);
            buttonLimpiar.FlatAppearance.MouseOverBackColor = Color.FromArgb(100, 12, 0);
            buttonLimpiar.FlatStyle = FlatStyle.Flat;
            buttonLimpiar.Font = new Font("Consolas", 9F);
            buttonLimpiar.ForeColor = Color.FromArgb(240, 230, 211);
            buttonLimpiar.Location = new Point(103, 3);
            buttonLimpiar.Name = "buttonLimpiar";
            buttonLimpiar.Size = new Size(94, 29);
            buttonLimpiar.TabIndex = 2;
            buttonLimpiar.Text = "Limpiar";
            buttonLimpiar.UseVisualStyleBackColor = false;
            // 
            // richTextBoxCodigoFuente
            // 
            richTextBoxCodigoFuente.BackColor = Color.FromArgb(26, 16, 16);
            richTextBoxCodigoFuente.BorderStyle = BorderStyle.None;
            richTextBoxCodigoFuente.Dock = DockStyle.Fill;
            richTextBoxCodigoFuente.Font = new Font("Consolas", 11F);
            richTextBoxCodigoFuente.ForeColor = Color.FromArgb(240, 230, 211);
            richTextBoxCodigoFuente.Location = new Point(3, 43);
            richTextBoxCodigoFuente.Name = "richTextBoxCodigoFuente";
            richTextBoxCodigoFuente.Size = new Size(348, 681);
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
            tabControlTEA.Size = new Size(1042, 727);
            tabControlTEA.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.BackColor = Color.FromArgb(44, 21, 21);
            tabPage1.Controls.Add(dataGridViewTokens);
            tabPage1.ForeColor = Color.FromArgb(240, 230, 211);
            tabPage1.Location = new Point(4, 29);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(1034, 694);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Tokens";
            // 
            // dataGridViewTokens
            // 
            dataGridViewCellStyle1.BackColor = Color.FromArgb(34, 18, 18);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(240, 230, 211);
            dataGridViewTokens.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewTokens.BackgroundColor = Color.FromArgb(26, 16, 16);
            dataGridViewTokens.BorderStyle = BorderStyle.None;
            dataGridViewTokens.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(122, 16, 0);
            dataGridViewCellStyle2.Font = new Font("Consolas", 10F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dataGridViewTokens.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dataGridViewTokens.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(26, 16, 16);
            dataGridViewCellStyle3.Font = new Font("Consolas", 10F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(240, 230, 211);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(204, 34, 0);
            dataGridViewCellStyle3.SelectionForeColor = Color.White;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dataGridViewTokens.DefaultCellStyle = dataGridViewCellStyle3;
            dataGridViewTokens.Dock = DockStyle.Fill;
            dataGridViewTokens.EnableHeadersVisualStyles = false;
            dataGridViewTokens.GridColor = Color.FromArgb(58, 26, 26);
            dataGridViewTokens.Location = new Point(3, 3);
            dataGridViewTokens.Name = "dataGridViewTokens";
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = Color.FromArgb(44, 21, 21);
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle4.ForeColor = Color.FromArgb(160, 144, 128);
            dataGridViewCellStyle4.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            dataGridViewTokens.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            dataGridViewTokens.RowHeadersWidth = 51;
            dataGridViewTokens.Size = new Size(1028, 688);
            dataGridViewTokens.TabIndex = 0;
            // 
            // tabPage2
            // 
            tabPage2.BackColor = Color.FromArgb(44, 21, 21);
            tabPage2.Controls.Add(dataGridViewErrores);
            tabPage2.ForeColor = Color.FromArgb(240, 230, 211);
            tabPage2.Location = new Point(4, 29);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(1034, 694);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Errores";
            // 
            // dataGridViewErrores
            // 
            dataGridViewCellStyle5.BackColor = Color.FromArgb(34, 18, 18);
            dataGridViewCellStyle5.ForeColor = Color.FromArgb(240, 230, 211);
            dataGridViewErrores.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle5;
            dataGridViewErrores.BackgroundColor = Color.FromArgb(26, 16, 16);
            dataGridViewErrores.BorderStyle = BorderStyle.None;
            dataGridViewErrores.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = Color.FromArgb(122, 16, 0);
            dataGridViewCellStyle6.Font = new Font("Consolas", 10F, FontStyle.Bold);
            dataGridViewCellStyle6.ForeColor = Color.White;
            dataGridViewCellStyle6.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle6.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.True;
            dataGridViewErrores.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle6;
            dataGridViewErrores.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = Color.FromArgb(26, 16, 16);
            dataGridViewCellStyle7.Font = new Font("Consolas", 10F);
            dataGridViewCellStyle7.ForeColor = Color.FromArgb(240, 230, 211);
            dataGridViewCellStyle7.SelectionBackColor = Color.FromArgb(204, 34, 0);
            dataGridViewCellStyle7.SelectionForeColor = Color.White;
            dataGridViewCellStyle7.WrapMode = DataGridViewTriState.False;
            dataGridViewErrores.DefaultCellStyle = dataGridViewCellStyle7;
            dataGridViewErrores.Dock = DockStyle.Fill;
            dataGridViewErrores.EnableHeadersVisualStyles = false;
            dataGridViewErrores.GridColor = Color.FromArgb(58, 26, 26);
            dataGridViewErrores.Location = new Point(3, 3);
            dataGridViewErrores.Name = "dataGridViewErrores";
            dataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = Color.FromArgb(44, 21, 21);
            dataGridViewCellStyle8.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle8.ForeColor = Color.FromArgb(160, 144, 128);
            dataGridViewCellStyle8.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle8.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = DataGridViewTriState.True;
            dataGridViewErrores.RowHeadersDefaultCellStyle = dataGridViewCellStyle8;
            dataGridViewErrores.RowHeadersWidth = 51;
            dataGridViewErrores.Size = new Size(1028, 688);
            dataGridViewErrores.TabIndex = 0;
            // 
            // tabPageTEA
            // 
            tabPageTEA.BackColor = Color.FromArgb(44, 21, 21);
            tabPageTEA.Controls.Add(treeViewArbol);
            tabPageTEA.ForeColor = Color.FromArgb(240, 230, 211);
            tabPageTEA.Location = new Point(4, 29);
            tabPageTEA.Name = "tabPageTEA";
            tabPageTEA.Padding = new Padding(3);
            tabPageTEA.Size = new Size(1034, 694);
            tabPageTEA.TabIndex = 2;
            tabPageTEA.Text = "Arbol";
            // 
            // treeViewArbol
            // 
            treeViewArbol.BackColor = Color.FromArgb(26, 16, 16);
            treeViewArbol.BorderStyle = BorderStyle.None;
            treeViewArbol.Dock = DockStyle.Fill;
            treeViewArbol.Font = new Font("Consolas", 10F);
            treeViewArbol.ForeColor = Color.FromArgb(240, 230, 211);
            treeViewArbol.LineColor = Color.FromArgb(122, 16, 0);
            treeViewArbol.Location = new Point(3, 3);
            treeViewArbol.Name = "treeViewArbol";
            treeViewArbol.Size = new Size(1028, 688);
            treeViewArbol.TabIndex = 0;
            // 
            // FormPochita
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(26, 16, 16);
            ClientSize = new Size(1400, 727);
            Controls.Add(splitContainerInterfaz);
            ForeColor = Color.FromArgb(240, 230, 211);
            Name = "FormPochita";
            Text = "PochitaScript";
            Load += FormPochita_Load;
            splitContainerInterfaz.Panel1.ResumeLayout(false);
            splitContainerInterfaz.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainerInterfaz).EndInit();
            splitContainerInterfaz.ResumeLayout(false);
            tableLayoutPanelEditor.ResumeLayout(false);
            panelBotones.ResumeLayout(false);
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
        private TableLayoutPanel tableLayoutPanelEditor;
        private Panel panelBotones;
        private DataGridViewTextBoxColumn Prueba;
    }
}