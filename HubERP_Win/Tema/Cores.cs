using System.Drawing;
using System.Windows.Forms;

namespace HubERP_Win.Tema
{
    public static class Cores
    {
        public static readonly Color Fundo        = Color.FromArgb(10,  14,  20);
        public static readonly Color FundoCard    = Color.FromArgb(18,  24,  34);
        public static readonly Color FundoSidebar = Color.FromArgb(14,  18,  26);
        public static readonly Color FundoHeader  = Color.FromArgb(16,  22,  32);
        public static readonly Color Borda        = Color.FromArgb(40,  50,  68);

        public static readonly Color Azul       = Color.FromArgb(30,  136, 229);
        public static readonly Color AzulEscuro = Color.FromArgb(13,   71, 161);
        public static readonly Color AzulClaro  = Color.FromArgb(100, 181, 246);
        public static readonly Color Verde      = Color.FromArgb(0,   200, 117);
        public static readonly Color Vermelho   = Color.FromArgb(229,  57,  53);
        public static readonly Color Amarelo    = Color.FromArgb(255, 180,   0);
        public static readonly Color Roxo       = Color.FromArgb(124,  58, 237);

        public static readonly Color TextoPrimario   = Color.White;
        public static readonly Color TextoSecundario = Color.FromArgb(120, 144, 170);

        public static Font FonteTitulo    => new Font("Segoe UI", 22, FontStyle.Bold);
        public static Font FonteSubtitulo => new Font("Segoe UI", 10);
        public static Font FonteLabel     => new Font("Segoe UI", 10, FontStyle.Bold);
        public static Font FonteInput     => new Font("Segoe UI", 11);
        public static Font FonteBotao     => new Font("Segoe UI", 10, FontStyle.Bold);
        public static Font FonteNav       => new Font("Segoe UI", 11, FontStyle.Bold);
        public static Font FonteGrid      => new Font("Segoe UI", 10);
        public static Font FonteGridHead  => new Font("Segoe UI", 10, FontStyle.Bold);

        public static void AplicarTemaGrid(DataGridView grid)
        {
            grid.BackgroundColor = Fundo;
            grid.GridColor       = Borda;
            grid.BorderStyle     = BorderStyle.None;

            grid.EnableHeadersVisualStyles   = false;
            grid.ColumnHeadersBorderStyle    = DataGridViewHeaderBorderStyle.None;
            grid.ColumnHeadersDefaultCellStyle.BackColor = FundoCard;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = AzulClaro;
            grid.ColumnHeadersDefaultCellStyle.Font      = FonteGridHead;
            grid.ColumnHeadersDefaultCellStyle.Padding   = new Padding(12, 0, 0, 0);
            grid.ColumnHeadersHeight                     = 48;
            grid.ColumnHeadersHeightSizeMode             = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            grid.DefaultCellStyle.BackColor          = Fundo;
            grid.DefaultCellStyle.ForeColor          = TextoPrimario;
            grid.DefaultCellStyle.SelectionBackColor = AzulEscuro;
            grid.DefaultCellStyle.SelectionForeColor = Color.White;
            grid.DefaultCellStyle.Font               = FonteGrid;
            grid.DefaultCellStyle.Padding            = new Padding(12, 0, 0, 0);
            grid.RowTemplate.Height                  = 44;

            grid.AlternatingRowsDefaultCellStyle.BackColor          = FundoCard;
            grid.AlternatingRowsDefaultCellStyle.ForeColor          = TextoPrimario;
            grid.AlternatingRowsDefaultCellStyle.SelectionBackColor = AzulEscuro;

            grid.CellBorderStyle     = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.RowHeadersVisible   = false;
            grid.SelectionMode       = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.AllowUserToAddRows    = false;
            grid.AllowUserToDeleteRows = false;
            grid.ReadOnly              = true;
        }

        public static void AplicarTemaTextBox(TextBox tb)
        {
            tb.BackColor   = FundoCard;
            tb.ForeColor   = TextoPrimario;
            tb.BorderStyle = BorderStyle.FixedSingle;
            tb.Font        = FonteInput;
        }

        public static void AplicarTemaComboBox(ComboBox cb)
        {
            cb.BackColor = FundoCard;
            cb.ForeColor = TextoPrimario;
            cb.FlatStyle = FlatStyle.Flat;
            cb.Font      = FonteInput;
        }

        public static void AplicarTemaDatePicker(DateTimePicker dtp)
        {
            dtp.CalendarMonthBackground = FundoCard;
            dtp.CalendarForeColor       = TextoPrimario;
            dtp.CalendarTitleBackColor  = AzulEscuro;
            dtp.CalendarTitleForeColor  = Color.White;
            dtp.Font = FonteInput;
        }

        public static void AplicarTemaBotao(Button btn, Color corFundo, Color corTexto = default)
        {
            if (corTexto == default) corTexto = Color.White;
            btn.BackColor                         = corFundo;
            btn.ForeColor                         = corTexto;
            btn.FlatStyle                         = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize         = 0;
            btn.FlatAppearance.MouseOverBackColor = ControlPaint.Light(corFundo, 0.2f);
            btn.Font   = FonteBotao;
            btn.Cursor = Cursors.Hand;
        }
    }
}
