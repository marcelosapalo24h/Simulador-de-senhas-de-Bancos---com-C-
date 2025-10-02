using System;
using System.Drawing;
using System.Windows.Forms;

namespace SenhaBancoSimulador
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        private ListBox lstFilaNormal;
        private ListBox lstFilaPref;
        private ListBox lstFilaPrior;
        private Button btnEmitirNormal;
        private Button btnEmitirPref;
        private Button btnEmitirPrior;
        private Button btnAtenderBalcao1;
        private Button btnAtenderBalcao2;
        private Button btnAtenderBalcao3;
        private ListBox lstHistorico;
        private CheckBox chkAudio;
        private Button btnLimparHistorico;
        private Button btnReset;

        protected override void Dispose (bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.Text = "Simulador de Senhas - Banco";
            this.ClientSize = new Size(1000, 640);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);

            // Emissão de Senhas - GroupBox
            GroupBox pnlEmissao = new GroupBox { Text = "Emissão de Senhas", Location = new Point(12, 12), Size = new Size(320, 200) };
            this.btnEmitirNormal = new Button { Name = "btnEmitirNormal", Text = "Emitir Serviço A", Location = new Point(18, 30), Size = new Size(280, 40) };
            this.btnEmitirPref = new Button { Name = "btnEmitirPref", Text = "Emitir Serviço B", Location = new Point(18, 80), Size = new Size(280, 40) };
            this.btnEmitirPrior = new Button { Name = "btnEmitirPrior", Text = "Emitir Serviço C", Location = new Point(18, 130), Size = new Size(280, 40) };
            this.btnEmitirNormal.Click += new EventHandler(this.btnEmitirNormal_Click);
            this.btnEmitirPref.Click += new EventHandler(this.btnEmitirPref_Click);
            this.btnEmitirPrior.Click += new EventHandler(this.btnEmitirPrior_Click);
            pnlEmissao.Controls.AddRange(new Control[] { this.btnEmitirNormal, this.btnEmitirPref, this.btnEmitirPrior });
            this.Controls.Add(pnlEmissao);

            // Filas - GroupBox
            GroupBox pnlFilas = new GroupBox { Text = "Filas (próximos)", Location = new Point(340, 12), Size = new Size(320, 460) };
            Label lblN = new Label { Text = "Normal", Location = new Point(10, 24) };
            this.lstFilaNormal = new ListBox { Location = new Point(10, 44), Size = new Size(290, 120) };
            Label lblP = new Label { Text = "Preferencial", Location = new Point(10, 174) };
            this.lstFilaPref = new ListBox { Location = new Point(10, 194), Size = new Size(290, 120) };
            Label lblR = new Label { Text = "Prioritária", Location = new Point(10, 324) };
            this.lstFilaPrior = new ListBox { Location = new Point(10, 344), Size = new Size(290, 100) };
            pnlFilas.Controls.AddRange(new Control[] { lblN, this.lstFilaNormal, lblP, this.lstFilaPref, lblR, this.lstFilaPrior });
            this.Controls.Add(pnlFilas);

            // Atendentes - GroupBox
            GroupBox pnlAtendentes = new GroupBox { Text = "Atendentes / Balcões", Location = new Point(12, 230), Size = new Size(320, 242) };
            this.btnAtenderBalcao1 = new Button { Name = "btnAtenderBalcao1", Text = "Chamar Próximo - Balcão 1", Location = new Point(18, 30), Size = new Size(280, 40) };
            this.btnAtenderBalcao2 = new Button { Name = "btnAtenderBalcao2", Text = "Chamar Próximo - Balcão 2", Location = new Point(18, 80), Size = new Size(280, 40) };
            this.btnAtenderBalcao3 = new Button { Name = "btnAtenderBalcao3", Text = "Chamar Próximo - Balcão 3", Location = new Point(18, 80), Size = new Size(280, 20) };
            this.btnAtenderBalcao1.Click += new EventHandler(this.btnAtenderBalcao1_Click);
            this.btnAtenderBalcao2.Click += new EventHandler(this.btnAtenderBalcao2_Click);
            this.btnAtenderBalcao3.Click += new EventHandler(this.btnAtenderBalcao3_Click);
            pnlAtendentes.Controls.AddRange(new Control[] { this.btnAtenderBalcao1, this.btnAtenderBalcao2, this.btnAtenderBalcao3 });
            this.Controls.Add(pnlAtendentes);

            // Histórico - GroupBox
            GroupBox pnlHistorico = new GroupBox { Text = "Histórico de Chamadas", Location = new Point(680, 12), Size = new Size(320, 460) };
            this.lstHistorico = new ListBox { Location = new Point(10, 24), Size = new Size(300, 420) };
            pnlHistorico.Controls.Add(this.lstHistorico);
            this.Controls.Add(pnlHistorico);

            // Checkbox áudio
            this.chkAudio = new CheckBox { Name = "chkAudio", Text = "Áudio (TTS) ativado", Location = new Point(12, 490), Checked = true, AutoSize = true };
            this.Controls.Add(this.chkAudio);
            

            // Botões limpar e reset
            this.btnLimparHistorico = new Button { Name = "btnLimparHistorico", Text = "Limpar Histórico", Location = new Point(12, 520), Size = new Size(140, 36) };
            this.btnLimparHistorico.Click += new EventHandler(this.btnLimparHistorico_Click);
            this.Controls.Add(this.btnLimparHistorico);

            this.btnReset = new Button { Name = "btnReset", Text = "Resetar Contadores", Location = new Point(170, 520), Size = new Size(162, 36) };
            this.btnReset.Click += new EventHandler(this.btnReset_Click);
            this.Controls.Add(this.btnReset);
        }
    }
}