using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.IO;
using System.Text;

namespace practica1
{
    public partial class Form1 : Form
    {
        string archivo = null;
        string archivoback, elemento;
        StreamWriter Escribir;
        StreamReader Leer;
        int i_caracter, N_error, Numero_linea;
        string token;

        readonly List<string> P_Res_Tipo = new List<string>
        {
            "char", "double", "float", "int", "long", "short", "signed", "unsigned", "void", "bool"
        };

        readonly List<string> P_Reservadas = new List<string>
        {
            "auto", "break", "case", "char", "const", "continue", "default", "do",
            "double", "else", "enum", "extern", "float", "for", "goto", "if",
            "int", "long", "register", "return", "short", "signed", "sizeof", "static",
            "struct", "switch", "typedef", "union", "unsigned", "void", "volatile", "while",
            "include", "define", "main", "bool"
        };

        readonly Dictionary<string, string> Equivalencias = new Dictionary<string, string>
        {
            { "int", "ENTERO" }, { "float", "DECIMAL" }, { "double", "DECIMAL" }, { "char", "CARACTER" },
            { "bool", "LOGICO" }, { "void", "VACIO" }, { "if", "SI" }, { "else", "SINO" },
            { "while", "MIENTRAS" }, { "do", "HACER" }, { "for", "PARA" }, { "switch", "SEGUN" },
            { "case", "CASO" }, { "default", "OTRO" }, { "break", "ROMPER" }, { "return", "RETORNAR" },
            { "printf", "IMPRIMIR" }, { "scanf", "LEER" }, { "main", "PRINCIPAL" }, { "include", "INCLUIR" },
            { "define", "DEFINIR" }
        };

        public Form1()
        {
            InitializeComponent();
            compilarToolStripMenuItem.Enabled = false;
        }

        private void nuevoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (richTextBox1.Text != "" &&
                MessageBox.Show("¿Desea guardar el archivo?", "Confirmación", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                guardar();
            }
            richTextBox1.Clear();
            richTextBox2.Clear();
            archivo = null;
            Text = "Mi Compilador";
            compilarToolStripMenuItem.Enabled = false;
        }

        private void abrirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog VentanaAbrir = new OpenFileDialog();
            VentanaAbrir.Filter = "Archivos C (*.c)|*.c";

            if (VentanaAbrir.ShowDialog() == DialogResult.OK)
            {
                archivo = VentanaAbrir.FileName;
                using (StreamReader Leer = new StreamReader(archivo))
                {
                    richTextBox1.Text = Leer.ReadToEnd();
                }
                Text = "Mi Compilador - " + archivo;
                compilarToolStripMenuItem.Enabled = true;
            }
        }

        private void guardar()
        {
            if (archivo != null)
            {
                using (StreamWriter Escribir = new StreamWriter(archivo))
                {
                    Escribir.Write(richTextBox1.Text);
                }
            }
            else
            {
                guardarComo();
            }
        }

        private void guardarComo()
        {
            SaveFileDialog VentanaGuardar = new SaveFileDialog();
            VentanaGuardar.Filter = "Archivos C (*.c)|*.c";
            VentanaGuardar.DefaultExt = "c";

            if (VentanaGuardar.ShowDialog() == DialogResult.OK)
            {
                archivo = VentanaGuardar.FileName;
                using (StreamWriter Escribir = new StreamWriter(archivo))
                {
                    Escribir.Write(richTextBox1.Text);
                }
                Text = "Mi Compilador - " + archivo;
                compilarToolStripMenuItem.Enabled = true;
            }
        }

        private void guardarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            guardar();
        }

        private void guardarComoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            guardarComo();
        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {
            compilarToolStripMenuItem.Enabled = true;
        }

        private char Tipo_caracter(int caracter)
        {
            if (caracter >= 65 && caracter <= 90 || caracter >= 97 && caracter <= 122) return 'l';
            if (caracter >= 48 && caracter <= 57) return 'd';

            switch (caracter)
            {
                case 10: return 'n';
                case 34: return '"';
                case 39: return 'c';
                case 32:
                case 9:
                case 13: return 'e';
                case 47: return '/';
                default: return 's';
            }
        }

        private void Simbolo()
        {
            if (i_caracter == 33 ||
                i_caracter >= 35 && i_caracter <= 38 ||
                i_caracter >= 40 && i_caracter <= 45 ||
                i_caracter >= 58 && i_caracter <= 62 ||
                i_caracter == 91 ||
                i_caracter == 93 ||
                i_caracter == 94 ||
                i_caracter >= 123 && i_caracter <= 125)
            {
                elemento = (char)i_caracter + "\n";
            }
            else
            {
                Error(i_caracter);
            }
        }

        private void Cadena()
        {
            do
            {
                i_caracter = Leer.Read();
                if (i_caracter == 10) Numero_linea++;
            } while (i_caracter != 34 && i_caracter != -1);

            if (i_caracter == -1) Error(34);
        }

        private void Caracter()
        {
            i_caracter = Leer.Read();
            if (i_caracter == 92) i_caracter = Leer.Read();
            i_caracter = Leer.Read();
            if (i_caracter != 39) Error(39);
        }

        private void Archivo_Libreria()
        {
            i_caracter = Leer.Read();
            if (i_caracter == 'h')
            {
                elemento = "libreria\n";
                i_caracter = Leer.Read();
            }
            else
            {
                Error(i_caracter);
            }
        }

        private bool Palabra_Reservada()
        {
            return P_Reservadas.Contains(elemento);
        }

        private void Identificador()
        {
            do
            {
                elemento += (char)i_caracter;
                i_caracter = Leer.Read();
            } while (Tipo_caracter(i_caracter) == 'l' || Tipo_caracter(i_caracter) == 'd');

            if (Palabra_Reservada())
            {
                elemento += "\n";
            }
            else
            {
                switch (i_caracter)
                {
                    case '.': Archivo_Libreria(); break;
                    case '(': elemento = "funcion\n"; break;
                    default: elemento = "identificador\n"; break;
                }
            }
        }

        private bool Comentario()
        {
            i_caracter = Leer.Read();
            switch (i_caracter)
            {
                case 47:
                    do
                    {
                        i_caracter = Leer.Read();
                    } while (i_caracter != 10 && i_caracter != -1);
                    return true;

                case 42:
                    do
                    {
                        do
                        {
                            i_caracter = Leer.Read();
                            if (i_caracter == 10) { Numero_linea++; Escribir.Write("LF\n"); }
                        } while (i_caracter != 42 && i_caracter != -1);

                        if (i_caracter != -1) i_caracter = Leer.Read();
                        if (i_caracter == 10) { Numero_linea++; Escribir.Write("LF\n"); }
                    } while (i_caracter != 47 && i_caracter != -1);

                    if (i_caracter == -1) Error(42);
                    else i_caracter = Leer.Read();
                    return true;

                default:
                    return false;
            }
        }

        private void Numero()
        {
            do
            {
                i_caracter = Leer.Read();
            } while (Tipo_caracter(i_caracter) == 'd');

            if (i_caracter == '.')
            {
                do
                {
                    i_caracter = Leer.Read();
                } while (Tipo_caracter(i_caracter) == 'd');
                elemento = "numero_real\n";
            }
            else
            {
                elemento = "numero_entero\n";
            }
        }

        private void Error(int caracter)
        {
            richTextBox2.AppendText("Error léxico '" + (char)caracter + "', línea " + Numero_linea + "\n");
            N_error++;
            Escribir.Write("error\n");
        }

        private void analizarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox2.Text = "Analizando...\n";
            guardar();
            if (archivo == null)
            {
                richTextBox2.AppendText("Guarda el archivo antes de analizarlo.\n");
                return;
            }

            N_error = 0;
            Numero_linea = 1;
            archivoback = Path.ChangeExtension(archivo, ".back");
            Escribir = new StreamWriter(archivoback);
            Leer = new StreamReader(archivo);

            i_caracter = Leer.Read();
            while (i_caracter != -1)
            {
                elemento = "";
                switch (Tipo_caracter(i_caracter))
                {
                    case 'l': Identificador(); Escribir.Write(elemento); break;
                    case 'd': Numero(); Escribir.Write(elemento); break;
                    case 's': Simbolo(); Escribir.Write(elemento); i_caracter = Leer.Read(); break;
                    case '"': Cadena(); Escribir.Write("cadena\n"); i_caracter = Leer.Read(); break;
                    case 'c': Caracter(); Escribir.Write("caracter\n"); i_caracter = Leer.Read(); break;
                    case '/':
                        if (Comentario()) Escribir.Write("comentario\n");
                        else Escribir.Write("/\n");
                        break;
                    case 'n': Escribir.Write("LF\n"); Numero_linea++; i_caracter = Leer.Read(); break;
                    case 'e': i_caracter = Leer.Read(); break;
                }
            }

            Escribir.Write("Fin");
            Escribir.Close();
            Leer.Close();

            richTextBox2.AppendText("Errores léxicos: " + N_error + "\n");
            if (N_error == 0) A_Sintactico();
        }

        private void traducirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (richTextBox1.Text.Trim() == "")
            {
                richTextBox2.Text = "No hay código para traducir.\n";
                return;
            }

            string traduccion = Traducir(richTextBox1.Text);
            richTextBox2.Text = traduccion;

            guardar();
            if (archivo != null)
            {
                File.WriteAllText(Path.ChangeExtension(archivo, ".trad"), traduccion.Replace("\n", "\r\n"));
            }
        }

        private string Traducir(string codigo)
        {
            StringBuilder salida = new StringBuilder();
            int i = 0, parentesis = 0, llavesArreglo = 0;
            bool enComentario = false;

            while (i < codigo.Length)
            {
                char c = codigo[i];
                if (enComentario)
                {
                    if (c == '*' && i + 1 < codigo.Length && codigo[i + 1] == '/')
                    {
                        salida.Append("*/");
                        enComentario = false;
                        i += 2;
                    }
                    else
                    {
                        salida.Append(c);
                        i++;
                    }
                }
                else if (c == '/' && i + 1 < codigo.Length && codigo[i + 1] == '*')
                {
                    salida.Append("/*");
                    enComentario = true;
                    i += 2;
                }
                else if (c == '/' && i + 1 < codigo.Length && codigo[i + 1] == '/')
                {
                    int fin = codigo.IndexOf('\n', i);
                    if (fin == -1) fin = codigo.Length;
                    salida.Append(codigo, i, fin - i);
                    i = fin;
                }
                else if (c == '"' || c == '\'')
                {
                    int j = i + 1;
                    while (j < codigo.Length && codigo[j] != c && codigo[j] != '\n')
                    {
                        if (codigo[j] == '\\') j++;
                        j++;
                    }
                    if (j < codigo.Length && codigo[j] == c) j++;
                    if (j > codigo.Length) j = codigo.Length;
                    salida.Append(codigo, i, j - i);
                    i = j;
                }
                else if (char.IsLetter(c) || c == '_')
                {
                    int j = i;
                    while (j < codigo.Length && (char.IsLetterOrDigit(codigo[j]) || codigo[j] == '_')) j++;
                    string palabra = codigo.Substring(i, j - i);
                    salida.Append(Equivalencias.ContainsKey(palabra) ? Equivalencias[palabra] : palabra);
                    i = j;
                }
                else
                {
                    if (c == '(') parentesis++;
                    if (c == ')' && parentesis > 0) parentesis--;

                    if (c == '{' && (llavesArreglo > 0 || Anterior(codigo, i) == '='))
                    {
                        llavesArreglo++;
                        salida.Append(c);
                    }
                    else if (c == '}' && llavesArreglo > 0)
                    {
                        llavesArreglo--;
                        salida.Append(c);
                    }
                    else if (c == '{') Agregar_Palabra(salida, codigo, i, "INICIO");
                    else if (c == '}') Agregar_Palabra(salida, codigo, i, "FIN");
                    else if (c == ';' && parentesis == 0) { }
                    else if (c == '#') { }
                    else salida.Append(c);
                    i++;
                }
            }
            return salida.ToString();
        }

        private char Anterior(string codigo, int i)
        {
            i--;
            while (i >= 0 && char.IsWhiteSpace(codigo[i])) i--;
            return i >= 0 ? codigo[i] : ' ';
        }

        private void Agregar_Palabra(StringBuilder salida, string codigo, int i, string palabra)
        {
            if (salida.Length > 0 && !char.IsWhiteSpace(salida[salida.Length - 1])) salida.Append(' ');
            salida.Append(palabra);
            if (i + 1 < codigo.Length && !char.IsWhiteSpace(codigo[i + 1])) salida.Append(' ');
        }

        private void A_Sintactico()
        {
            richTextBox2.AppendText("\nAnalizando sintaxis...\n");
            N_error = 0;
            Numero_linea = 1;
            Leer = new StreamReader(archivoback);

            if (Cabecera())
            {
                F_Main();
                if (token != "Fin") Definicion_funcion();
            }
            else
            {
                ErrorS(token, "función main()");
            }

            richTextBox2.AppendText("Errores sintácticos: " + N_error + "\n");
            Leer.Close();
        }

        private string Siguiente()
        {
            return Leer.ReadLine() ?? "Fin";
        }

        private bool Cabecera()
        {
            token = Siguiente();
            do
            {
                if (P_Res_Tipo.Contains(token)) token = "tipo";
                switch (token)
                {
                    case "#": Directriz(); break;
                    case "tipo":
                        token = Siguiente();
                        if (token == "main") return true;
                        Declaracion();
                        break;
                    case "": token = Siguiente(); break;
                    case "LF": Numero_linea++; token = Siguiente(); break;
                    default: token = Siguiente(); break;
                }
            } while (token != "Fin" && token != "main");
            return false;
        }

        private void Directriz()
        {
            token = Siguiente();
            switch (token)
            {
                case "include": Include(); break;
                case "define":
                case "if":
                    Saltar_linea();
                    break;
                default: ErrorS(token, "directriz de procesador"); break;
            }
        }

        private void Include()
        {
            token = Siguiente();
            switch (token)
            {
                case "<":
                    token = Siguiente();
                    if (token == "libreria")
                    {
                        token = Siguiente();
                        if (token == ">") token = Siguiente();
                        else ErrorS(token, ">");
                    }
                    else
                    {
                        ErrorS(token, "nombre de archivo librería");
                    }
                    break;
                case "cadena": token = Siguiente(); break;
                default: ErrorS(token, "inclusión válida"); break;
            }
        }

        private void Saltar_linea()
        {
            do
            {
                token = Siguiente();
            } while (token != "LF" && token != "Fin");
        }

        private void Declaracion()
        {
            switch (token)
            {
                case "identificador": Dec_VGlobal(); break;
                case "funcion": Dec_Funcion(); break;
                default: ErrorS(token, "declaración global válida"); break;
            }
        }

        private void Dec_VGlobal()
        {
            while (true)
            {
                token = Siguiente();
                if (token == "[")
                {
                    D_Arreglos();
                    return;
                }
                if (token == "=")
                {
                    if (Constante() == 0)
                    {
                        ErrorS(token, "inicialización global válida");
                        return;
                    }
                    token = Siguiente();
                }
                if (token == ",")
                {
                    token = Siguiente();
                    if (token != "identificador")
                    {
                        ErrorS(token, "identificador");
                        return;
                    }
                    continue;
                }
                break;
            }
            if (token == ";") token = Siguiente();
            else ErrorS(token, ";");
        }

        private int Constante()
        {
            token = Siguiente();
            switch (token)
            {
                case "-":
                    token = Siguiente();
                    if (token == "numero_real" || token == "numero_entero" || token == "identificador") return 1;
                    else return 0;
                case "numero_real": return 1;
                case "numero_entero": return 1;
                case "caracter": return 1;
                case "identificador": return 1;
                default: return 0;
            }
        }

        private void D_Arreglos()
        {
            do
            {
                token = Siguiente();
                if (token != "numero_entero")
                {
                    ErrorS(token, "tamaño del arreglo");
                    return;
                }
                token = Siguiente();
                if (token != "]")
                {
                    ErrorS(token, "]");
                    return;
                }
                token = Siguiente();
            } while (token == "[");

            switch (token)
            {
                case ";": token = Siguiente(); break;
                case "=":
                    token = Siguiente();
                    if (token != "{")
                    {
                        ErrorS(token, "{");
                        return;
                    }
                    if (!Lista_Valores()) return;
                    token = Siguiente();
                    if (token == ";") token = Siguiente();
                    else ErrorS(token, ";");
                    break;
                default: ErrorS(token, ";"); break;
            }
        }

        private bool Lista_Valores()
        {
            do
            {
                if (Constante() == 0)
                {
                    if (token != "{")
                    {
                        ErrorS(token, "valor constante");
                        return false;
                    }
                    if (!Lista_Valores()) return false;
                }
                token = Siguiente();
            } while (token == ",");

            if (token == "}") return true;
            ErrorS(token, "}");
            return false;
        }

        private void Dec_Funcion()
        {
            int errores = N_error;
            token = Siguiente();
            if (token != "(")
            {
                ErrorS(token, "(");
                while (token != "LF" && token != "Fin") token = Siguiente();
                return;
            }
            token = Siguiente();
            if (token != ")")
            {
                while (true)
                {
                    if (!P_Res_Tipo.Contains(token))
                    {
                        ErrorS(token, "tipo de parámetro");
                        break;
                    }
                    token = Siguiente();
                    if (token != "identificador")
                    {
                        ErrorS(token, "identificador");
                        break;
                    }
                    token = Siguiente();
                    if (token == ",")
                    {
                        token = Siguiente();
                        continue;
                    }
                    break;
                }
            }

            if (N_error == errores)
            {
                if (token != ")") ErrorS(token, ") o ,");
                else
                {
                    token = Siguiente();
                    if (token == ";") token = Siguiente();
                    else ErrorS(token, ";");
                }
            }

            if (N_error > errores)
            {
                while (token != "LF" && token != "Fin") token = Siguiente();
            }
        }

        private void F_Main()
        {
            token = Siguiente();
            if (token != "(")
            {
                ErrorS(token, "(");
                return;
            }
            token = Siguiente();
            if (token != ")")
            {
                ErrorS(token, ")");
                return;
            }
            token = Siguiente();
            Bloque_Sentencias();
        }

        private void Bloque_Sentencias()
        {
            Saltar_Vacios();
            if (token != "{")
            {
                ErrorS(token, "{");
                return;
            }
            token = Siguiente();
            Saltar_Vacios();
            while (token != "}" && token != "Fin")
            {
                int errores = N_error;
                bool esEstructura = token == "if" || token == "switch" || token == "while" || token == "do" || token == "for";
                Sentencia();
                if (N_error > errores && !esEstructura) Saltar_Sentencia();
                Saltar_Vacios();
            }
            if (token == "}") token = Siguiente();
            else ErrorS(token, "}");
        }

        private void Sentencia()
        {
            if (P_Res_Tipo.Contains(token)) Declaracion_Local();
            else if (token == "identificador") Asignacion();
            else if (token == "if") Sentencia_If();
            else if (token == "return") Sentencia_Return();
            else if (token == "break") Sentencia_Break();
            else if (token == "switch") Sentencia_Switch();
            else if (token == "while") Sentencia_While();
            else if (token == "do") Sentencia_Do();
            else if (token == "for") Sentencia_For();
            else ErrorS(token, "sentencia válida");
        }

        private void Sentencia_If()
        {
            int errores = N_error;
            token = Siguiente();
            if (token != "(") ErrorS(token, "(");
            else if (Constante() == 0) ErrorS(token, "condición");
            else
            {
                token = Siguiente();
                if (token == ")") token = Siguiente();
                else ErrorS(token, ")");
            }

            if (N_error > errores)
            {
                while (token != "{" && token != "LF" && token != "Fin")
                {
                    token = Siguiente();
                }
            }

            Bloque_Sentencias();
            Saltar_Vacios();
            if (token == "else")
            {
                token = Siguiente();
                Bloque_Sentencias();
            }
        }

        private void Sentencia_Return()
        {
            token = Siguiente();
            if (token != ";")
            {
                if (token == "-") token = Siguiente();
                if (token != "numero_entero" && token != "numero_real" && token != "identificador" && token != "caracter")
                {
                    ErrorS(token, "valor o ;");
                    return;
                }
                token = Siguiente();
            }
            if (token == ";") token = Siguiente();
            else ErrorS(token, ";");
        }

        private void Sentencia_Break()
        {
            token = Siguiente();
            if (token == ";") token = Siguiente();
            else ErrorS(token, ";");
        }

        private void Sentencia_Switch()
        {
            int errores = N_error;
            token = Siguiente();
            if (token != "(") ErrorS(token, "(");
            else if (Constante() == 0) ErrorS(token, "expresión");
            else
            {
                token = Siguiente();
                if (token == ")") token = Siguiente();
                else ErrorS(token, ")");
            }

            if (N_error > errores)
            {
                while (token != "{" && token != "LF" && token != "Fin")
                {
                    token = Siguiente();
                }
            }

            Saltar_Vacios();
            if (token != "{")
            {
                ErrorS(token, "{");
                return;
            }
            token = Siguiente();
            Saltar_Vacios();

            while (token != "}" && token != "Fin")
            {
                errores = N_error;
                if (token == "case")
                {
                    if (Constante() == 0) ErrorS(token, "valor constante");
                    else
                    {
                        token = Siguiente();
                        if (token == ":") token = Siguiente();
                        else ErrorS(token, ":");
                    }
                }
                else if (token == "default")
                {
                    token = Siguiente();
                    if (token == ":") token = Siguiente();
                    else ErrorS(token, ":");
                }
                else
                {
                    ErrorS(token, "case o default");
                }

                if (N_error > errores) Saltar_Sentencia();
                Sentencias_Caso();
            }

            if (token == "}") token = Siguiente();
            else ErrorS(token, "}");
        }

        private void Sentencias_Caso()
        {
            Saltar_Vacios();
            while (token != "case" && token != "default" && token != "}" && token != "Fin")
            {
                int errores = N_error;
                bool esEstructura = token == "if" || token == "switch" || token == "while" || token == "do" || token == "for";
                Sentencia();
                if (N_error > errores && !esEstructura) Saltar_Sentencia();
                Saltar_Vacios();
            }
        }

        private void Sentencia_While()
        {
            int errores = N_error;
            token = Siguiente();
            if (token != "(") ErrorS(token, "(");
            else if (Constante() == 0) ErrorS(token, "condición");
            else
            {
                token = Siguiente();
                if (token == ")") token = Siguiente();
                else ErrorS(token, ")");
            }

            if (N_error > errores)
            {
                while (token != "{" && token != "LF" && token != "Fin")
                {
                    token = Siguiente();
                }
            }

            Bloque_Sentencias();
        }

        private void Sentencia_Do()
        {
            token = Siguiente();
            Bloque_Sentencias();
            Saltar_Vacios();

            int errores = N_error;
            if (token != "while") ErrorS(token, "while");
            else
            {
                token = Siguiente();
                if (token != "(") ErrorS(token, "(");
                else if (Constante() == 0) ErrorS(token, "condición");
                else
                {
                    token = Siguiente();
                    if (token != ")") ErrorS(token, ")");
                    else
                    {
                        token = Siguiente();
                        if (token == ";") token = Siguiente();
                        else ErrorS(token, ";");
                    }
                }
            }

            if (N_error > errores) Saltar_Sentencia();
        }

        private void Sentencia_For()
        {
            int errores = N_error;
            token = Siguiente();
            if (token != "(") ErrorS(token, "(");
            else if (!Inicio_For()) { }
            else if (token != ";") ErrorS(token, ";");
            else if (!Condicion_For()) { }
            else if (token != ";") ErrorS(token, ";");
            else if (!Incremento_For()) { }
            else if (token != ")") ErrorS(token, ")");
            else token = Siguiente();

            if (N_error > errores)
            {
                while (token != "{" && token != "LF" && token != "Fin")
                {
                    token = Siguiente();
                }
            }

            Bloque_Sentencias();
        }

        private bool Inicio_For()
        {
            token = Siguiente();
            if (token != "identificador")
            {
                ErrorS(token, "identificador");
                return false;
            }
            token = Siguiente();
            if (token != "=")
            {
                ErrorS(token, "=");
                return false;
            }
            token = Siguiente();
            if (token == "=") token = Siguiente();
            if (!Valor())
            {
                ErrorS(token, "valor");
                return false;
            }
            token = Siguiente();
            return true;
        }

        private bool Condicion_For()
        {
            token = Siguiente();
            if (!Valor())
            {
                ErrorS(token, "valor");
                return false;
            }
            token = Siguiente();
            if (token == "<" || token == ">")
            {
                token = Siguiente();
                if (token == "=") token = Siguiente();
            }
            else if (token == "=" || token == "!")
            {
                token = Siguiente();
                if (token != "=")
                {
                    ErrorS(token, "=");
                    return false;
                }
                token = Siguiente();
            }
            else
            {
                ErrorS(token, "operador relacional");
                return false;
            }
            if (!Valor())
            {
                ErrorS(token, "valor");
                return false;
            }
            token = Siguiente();
            return true;
        }

        private bool Incremento_For()
        {
            token = Siguiente();
            if (token != "identificador")
            {
                ErrorS(token, "identificador");
                return false;
            }
            token = Siguiente();
            if (token != "+" && token != "-")
            {
                ErrorS(token, "++ o --");
                return false;
            }
            string operador = token;
            token = Siguiente();
            if (token != operador)
            {
                ErrorS(token, operador);
                return false;
            }
            token = Siguiente();
            return true;
        }

        private bool Valor()
        {
            if (token == "-") token = Siguiente();
            return token == "numero_entero" || token == "numero_real" || token == "identificador" || token == "caracter";
        }

        private void Declaracion_Local()
        {
            do
            {
                token = Siguiente();
                if (token != "identificador")
                {
                    ErrorS(token, "identificador");
                    return;
                }
                token = Siguiente();
                if (token == "[")
                {
                    D_Arreglos();
                    return;
                }
                if (token == "=")
                {
                    if (Constante() == 0)
                    {
                        ErrorS(token, "valor constante");
                        return;
                    }
                    token = Siguiente();
                }
            } while (token == ",");

            if (token == ";") token = Siguiente();
            else ErrorS(token, ";");
        }

        private void Asignacion()
        {
            token = Siguiente();
            while (token == "[")
            {
                token = Siguiente();
                if (token != "numero_entero" && token != "identificador")
                {
                    ErrorS(token, "índice del arreglo");
                    return;
                }
                token = Siguiente();
                if (token != "]")
                {
                    ErrorS(token, "]");
                    return;
                }
                token = Siguiente();
            }

            if (token != "=")
            {
                ErrorS(token, "=");
                return;
            }
            if (Constante() == 0)
            {
                ErrorS(token, "valor constante");
                return;
            }
            token = Siguiente();
            if (token == ";") token = Siguiente();
            else ErrorS(token, ";");
        }

        private void Saltar_Sentencia()
        {
            while (token != ";" && token != "LF" && token != "}" && token != "Fin")
            {
                token = Siguiente();
            }
            if (token == ";") token = Siguiente();
        }

        private void Saltar_Vacios()
        {
            while (token == "LF" || token == "comentario" || token == "")
            {
                if (token == "LF") Numero_linea++;
                token = Siguiente();
            }
        }

        private void Definicion_funcion()
        {
        }

        private void ErrorS(string e, string s)
        {
            if (e == "LF") e = "salto de línea";
            richTextBox2.AppendText("Línea " + Numero_linea + ": error de sintaxis '" + e + "', se esperaba " + s + "\n");
            N_error++;
            if (token != "LF") token = "";
        }
    }
}