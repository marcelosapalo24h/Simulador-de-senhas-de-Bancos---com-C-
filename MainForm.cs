using System;
using System.Collections.Generic;
using System.Speech.Synthesis;
using System.Windows.Forms; 

namespace SenhaBancoSimulador
{
    public enum TicketType 
    { Normal, Preferencial, Prioritaria
    
    }
    public class Ticket
    {
        public int Numero { get; }
        public TicketType Tipo { get; }
        public DateTime EmitidoEm { get; }

        public Ticket (int numero, TicketType tipo)
        {
            Numero = numero;
            Tipo = tipo;
            EmitidoEm = DateTime.Now;
        }
        public override string ToString() => $"{GetPrefix(Tipo)} {Numero:0} ({Tipo})";

        private static string GetPrefix(TicketType tipo) => tipo switch
        {
            TicketType.Normal => "A",
            TicketType.Preferencial => "B",
            TicketType.Prioritaria => "C", 
            _ => "?"
        };
        
    }

    public partial class MainForm : Form
    {
        private readonly Queue<Ticket> filaNormal = new Queue<Ticket>();
        private readonly Queue<Ticket> filaPreferencial = new Queue<Ticket>();
        private readonly Queue<Ticket> filaPrioritaria = new Queue<Ticket>();

        private int contadorNormal = 0;
        private int contadorPreferencial = 0;
        private int contadorPrioritaria = 0;

        private SpeechSynthesizer synthesizer;
        public MainForm()
        {
            InitializeComponent();
            synthesizer = new SpeechSynthesizer();
            synthesizer.SelectVoice("Microsoft Maria Desktop");

           
        }

        private void EmitirSenha(TicketType tipo)
        {
            Ticket ticket;
            switch (tipo)
            {
                case TicketType.Normal:
                    contadorNormal++;
                    ticket = new Ticket(contadorNormal, tipo);
                    filaNormal.Enqueue(ticket);
                    break;

                case TicketType.Preferencial:
                    contadorPreferencial++;
                    ticket = new Ticket(contadorPreferencial, tipo);
                    filaPreferencial.Enqueue(ticket);
                    break;

                case TicketType.Prioritaria:
                    contadorPrioritaria++;
                    ticket = new Ticket(contadorPrioritaria, tipo);
                    filaPrioritaria.Enqueue(ticket);
                    break;
                default:
                    return;
            }
            AtualizarListas();
            lstHistorico.Items.Insert(0, $"Emitida: {ticket} às  {ticket.EmitidoEm:HH:mm:ss}");
        }

        private void AtualizarListas()
        {
            lstFilaNormal.Items.Clear();
            foreach ( var t in filaNormal)
            {
                lstFilaNormal.Items.Add(t.ToString());
            }
            lstFilaPref.Items.Clear();
            foreach (var t in filaPreferencial)
            {
                lstFilaPref.Items.Add(t.ToString());
            }
            lstFilaPrior.Items.Clear();
            foreach (var t in filaPrioritaria)
            {
                lstFilaPrior.Items.Add(t.ToString());
            }
        }

        private void AtenderProximo (int balcao)
        {
            Ticket chamado = null;
            if (filaPrioritaria.Count > 0)
            {
                chamado = filaPrioritaria.Dequeue();
            }
            else if (filaPreferencial.Count > 0)
            {
                 chamado=filaPreferencial.Dequeue();
            }
            else if (filaNormal.Count > 0)
            {
                chamado = filaNormal.Dequeue();
            }

            if (chamado== null)
            {
                lstHistorico.Items.Insert(0, "Balcão" + balcao + ": " +
                "sem clientes na fila às" + DateTime.Now.ToString("HH:mm:ss"));
                return;
            }

            AtualizarListas();
            lstHistorico.Items.Insert(0, DateTime.Now.ToString("HH:mm:ss") 
            + " - Balcão" + balcao + " Chamou " + chamado);

            if (chkAudio.Checked)
            {
                string tipoTexto;
                switch (chamado.Tipo)
                {
                    case TicketType.Normal:
                        tipoTexto = "Serviço A ";
                        break;
                    case TicketType.Preferencial:
                        tipoTexto = "Serviço B";
                        break;
                    case TicketType.Prioritaria:
                        tipoTexto = "Serviço C";
                        break;
                        default:
                        tipoTexto = "senha";
                        break;
                }

                string fala = "Balcão" + balcao + ". " + tipoTexto + 
                " " + chamado.Numero.ToString("0");
                synthesizer.SpeakAsync(fala);
            }
        }

        // events handlers (Ligados no Designer)
        private void btnEmitirNormal_Click(object sender, EventArgs e)
            => EmitirSenha(TicketType.Normal);
        private void btnEmitirPref_Click(object sender, EventArgs e)
            => EmitirSenha(TicketType.Preferencial);
        private void btnEmitirPrior_Click(object sender, EventArgs e)
            => EmitirSenha(TicketType.Prioritaria);

        private void btnAtenderBalcao1_Click(object sender, EventArgs e)
            => AtenderProximo(1);
        private void btnAtenderBalcao2_Click(object sender, EventArgs e)
            => AtenderProximo(2);
        private void btnAtenderBalcao3_Click(object sender, EventArgs e)
            => AtenderProximo(3);

        private void btnLimparHistorico_Click(object sender, EventArgs e)
        {
            lstHistorico.Items.Clear();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            contadorNormal = 0;
            contadorPreferencial = 0;
            contadorPrioritaria = 0;

            filaNormal.Clear();
            filaPreferencial.Clear();
            filaPrioritaria.Clear();

            AtualizarListas();

            lstHistorico.Items.Insert(0, "Contadores reiniciados às" + DateTime.Now.ToString("HH:mm:ss"));
        }


        private void MainForm_Load(object sender, EventArgs e)
        {

        }
    }
}
