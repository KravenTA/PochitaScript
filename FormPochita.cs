using Antlr4.Runtime;
using Antlr4.Runtime.Tree;
using System.Data;
using System.Linq;

namespace PochitaScript
{
    public partial class FormPochita : Form
    {
        public FormPochita()
        {
            InitializeComponent();

            buttonCompilar.Click += buttonCompilar_Click;
            buttonLimpiar.Click += buttonLimpiar_Click;

            ConfigurarTablas();
        }

        private void ConfigurarTablas()
        {

            dataGridViewTokens.Columns.Clear();
            dataGridViewTokens.Columns.Add("Identificador", "Identificador");
            dataGridViewTokens.Columns.Add("Tipo", "Tipo");
            dataGridViewTokens.Columns.Add("Valor", "Valor");
            dataGridViewTokens.Columns.Add("Linea", "Línea");
            dataGridViewTokens.Columns.Add("Columna", "Columna");

            dataGridViewTokens.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

            dataGridViewTokens.Columns["Identificador"].Width = 180;
            dataGridViewTokens.Columns["Tipo"].Width = 120;
            dataGridViewTokens.Columns["Linea"].Width = 80;
            dataGridViewTokens.Columns["Columna"].Width = 90;

            dataGridViewTokens.Columns["Valor"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewTokens.Columns["Valor"].MinimumWidth = 250;

            dataGridViewTokens.Columns["Valor"].DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dataGridViewTokens.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            dataGridViewTokens.ShowCellToolTips = true;

            dataGridViewTokens.AllowUserToAddRows = false;
            dataGridViewTokens.ReadOnly = true;
            dataGridViewTokens.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewTokens.RowHeadersVisible = false;

            dataGridViewErrores.Columns.Clear();
            dataGridViewErrores.Columns.Add("Tipo", "Tipo");
            dataGridViewErrores.Columns.Add("Linea", "Línea");
            dataGridViewErrores.Columns.Add("Columna", "Columna");
            dataGridViewErrores.Columns.Add("Descripcion", "Descripción");

            dataGridViewErrores.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

            dataGridViewErrores.Columns["Tipo"].Width = 130;
            dataGridViewErrores.Columns["Linea"].Width = 80;
            dataGridViewErrores.Columns["Columna"].Width = 90;

            dataGridViewErrores.Columns["Descripcion"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewErrores.Columns["Descripcion"].MinimumWidth = 500;

            dataGridViewErrores.Columns["Descripcion"].DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dataGridViewErrores.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            dataGridViewErrores.ShowCellToolTips = true;

            dataGridViewErrores.AllowUserToAddRows = false;
            dataGridViewErrores.ReadOnly = true;
            dataGridViewErrores.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewErrores.RowHeadersVisible = false;
        }

        private void buttonCompilar_Click(object sender, EventArgs e)
        {
            dataGridViewTokens.Rows.Clear();
            dataGridViewErrores.Rows.Clear();
            treeViewArbol.Nodes.Clear();

            string codigo = richTextBoxCodigoFuente.Text;

            if (string.IsNullOrWhiteSpace(codigo))
            {
                MessageBox.Show("Debe escribir código fuente para compilar.", "Advertencia",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                AntlrInputStream inputStream = new AntlrInputStream(codigo);
                PochitaScriptLexer lexer = new PochitaScriptLexer(inputStream);

                CommonTokenStream tokenStream = new CommonTokenStream(lexer);
                tokenStream.Fill();

                MostrarTokens(tokenStream, lexer);

                tokenStream.Seek(0);

                PochitaScriptParser parser = new PochitaScriptParser(tokenStream);

                parser.RemoveErrorListeners();

                ManejadorErrores manejadorErrores = new ManejadorErrores();
                parser.AddErrorListener(manejadorErrores);

                IParseTree arbol = parser.programa();

                MostrarErroresSintacticos(manejadorErrores);
                MostrarArbol(arbol, parser);

                int cantidadErrores = dataGridViewErrores.Rows
                    .Cast<DataGridViewRow>()
                    .Count(fila => !fila.IsNewRow);

                if (cantidadErrores == 0)
                {
                    MessageBox.Show("Compilación finalizada correctamente.", "PochitaScript",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Compilación finalizada con errores.", "PochitaScript",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocurrió un error durante la compilación:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MostrarTokens(CommonTokenStream tokenStream, PochitaScriptLexer lexer)
        {
            var tokens = tokenStream.GetTokens().ToList();

            for (int i = 0; i < tokens.Count; i++)
            {
                IToken token = tokens[i];

                if (token.Type == TokenConstants.EOF)
                    continue;

                string nombreToken = lexer.Vocabulary.GetSymbolicName(token.Type) ?? "";

                if (nombreToken == "ERROR")
                {
                    string descripcionError = $"Carácter o símbolo no reconocido: {token.Text}";

                    int fila = dataGridViewErrores.Rows.Add(
                        "Léxico",
                        token.Line,
                        token.Column + 1,
                        descripcionError
                    );

                    dataGridViewErrores.Rows[fila].Cells["Descripcion"].ToolTipText = descripcionError;

                    continue;
                }

                if (EsTipoDato(nombreToken))
                {
                    if (i + 1 < tokens.Count)
                    {
                        IToken tokenIdentificador = tokens[i + 1];
                        string tokenSiguiente = lexer.Vocabulary.GetSymbolicName(tokenIdentificador.Type) ?? "";

                        if (tokenSiguiente == "ID")
                        {
                            string identificador = tokenIdentificador.Text ?? "";
                            string tipo = token.Text ?? "";
                            string valor = ObtenerValorDeclarado(tokens, i + 2, lexer);

                            int fila = dataGridViewTokens.Rows.Add(
                                identificador,
                                tipo,
                                valor,
                                tokenIdentificador.Line,
                                tokenIdentificador.Column + 1
                            );

                            dataGridViewTokens.Rows[fila].Cells["Identificador"].ToolTipText = identificador;
                            dataGridViewTokens.Rows[fila].Cells["Tipo"].ToolTipText = tipo;
                            dataGridViewTokens.Rows[fila].Cells["Valor"].ToolTipText = valor;
                        }
                    }
                }
            }
        }

        private bool EsTipoDato(string nombreToken)
        {
            return nombreToken == "DENJI"
                || nombreToken == "MAKIMA"
                || nombreToken == "NAYUTA"
                || nombreToken == "DEVIL";
        }

        private string ObtenerValorDeclarado(List<IToken> tokens, int posicionInicial, PochitaScriptLexer lexer)
        {
            if (posicionInicial >= tokens.Count)
                return "";

            string tokenAsignacion = lexer.Vocabulary.GetSymbolicName(tokens[posicionInicial].Type) ?? "";

            if (tokenAsignacion != "ASIGNACION")
                return "";

            List<string> partesValor = new List<string>();

            for (int i = posicionInicial + 1; i < tokens.Count; i++)
            {
                string nombreToken = lexer.Vocabulary.GetSymbolicName(tokens[i].Type) ?? "";

                if (nombreToken == "PUNTO_COMA" || tokens[i].Type == TokenConstants.EOF)
                    break;

                partesValor.Add(tokens[i].Text ?? "");
            }

            return string.Join(" ", partesValor);
        }

        private void MostrarErroresSintacticos(ManejadorErrores manejadorErrores)
        {
            foreach (var error in manejadorErrores.Errores)
            {
                int fila = dataGridViewErrores.Rows.Add(
                    "Sintáctico",
                    error.Linea,
                    error.Columna,
                    error.Descripcion
                );

                dataGridViewErrores.Rows[fila].Cells["Descripcion"].ToolTipText = error.Descripcion;
            }
        }

        private void MostrarArbol(IParseTree arbol, Parser parser)
        {
            TreeNode nodoRaiz = CrearNodoArbol(arbol, parser);
            treeViewArbol.Nodes.Add(nodoRaiz);
            treeViewArbol.ExpandAll();
        }

        private TreeNode CrearNodoArbol(IParseTree arbol, Parser parser)
        {
            string textoNodo = Trees.GetNodeText(arbol, parser);
            TreeNode nodo = new TreeNode(textoNodo);

            for (int i = 0; i < arbol.ChildCount; i++)
            {
                nodo.Nodes.Add(CrearNodoArbol(arbol.GetChild(i), parser));
            }

            return nodo;
        }

        private void buttonLimpiar_Click(object sender, EventArgs e)
        {
            richTextBoxCodigoFuente.Clear();
            dataGridViewTokens.Rows.Clear();
            dataGridViewErrores.Rows.Clear();
            treeViewArbol.Nodes.Clear();
        }

        private void FormPochita_Load(object sender, EventArgs e)
        {
        }
    }

    public class ManejadorErrores : BaseErrorListener
    {
        public List<ErrorSintactico> Errores { get; } = new List<ErrorSintactico>();

        public override void SyntaxError(
            TextWriter output,
            IRecognizer recognizer,
            IToken offendingSymbol,
            int line,
            int charPositionInLine,
            string msg,
            RecognitionException e)
        {
            Errores.Add(new ErrorSintactico
            {
                Linea = line,
                Columna = charPositionInLine + 1,
                Descripcion = "Error de sintaxis cerca de '" + offendingSymbol.Text + "': " + msg
            });
        }
    }

    public class ErrorSintactico
    {
        public int Linea { get; set; }
        public int Columna { get; set; }
        public string Descripcion { get; set; }
    }
}