using Antlr4.Runtime;
using Antlr4.Runtime.Tree;
using System.Data;

namespace PochitaScript
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            buttonCompilar.Click += buttonCompilar_Click;
            buttonLimpiar.Click += buttonLimpiar_Click;

            ConfigurarTablas();
        }

        private void ConfigurarTablas()
        {
            dataGridViewTokens.Columns.Clear();
            dataGridViewTokens.Columns.Add("Lexema", "Lexema");
            dataGridViewTokens.Columns.Add("Token", "Token");
            dataGridViewTokens.Columns.Add("Linea", "Línea");
            dataGridViewTokens.Columns.Add("Columna", "Columna");

            dataGridViewErrores.Columns.Clear();
            dataGridViewErrores.Columns.Add("Tipo", "Tipo");
            dataGridViewErrores.Columns.Add("Linea", "Línea");
            dataGridViewErrores.Columns.Add("Columna", "Columna");
            dataGridViewErrores.Columns.Add("Descripcion", "Descripción");

            dataGridViewTokens.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewErrores.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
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

                if (dataGridViewErrores.Rows.Count == 0)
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
            foreach (IToken token in tokenStream.GetTokens())
            {
                if (token.Type == TokenConstants.EOF)
                    continue;

                string nombreToken = lexer.Vocabulary.GetSymbolicName(token.Type);

                if (string.IsNullOrEmpty(nombreToken))
                    nombreToken = lexer.Vocabulary.GetLiteralName(token.Type);

                dataGridViewTokens.Rows.Add(
                    token.Text,
                    nombreToken,
                    token.Line,
                    token.Column + 1
                );

                if (nombreToken == "ERROR")
                {
                    dataGridViewErrores.Rows.Add(
                        "Léxico",
                        token.Line,
                        token.Column + 1,
                        $"Carácter o símbolo no reconocido: {token.Text}"
                    );
                }
            }
        }

        private void MostrarErroresSintacticos(ManejadorErrores manejadorErrores)
        {
            foreach (var error in manejadorErrores.Errores)
            {
                dataGridViewErrores.Rows.Add(
                    "Sintáctico",
                    error.Linea,
                    error.Columna,
                    error.Descripcion
                );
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