using System.Windows.Forms;

namespace Conta_tempo
{
	public partial class Form1 : Form
	{
		private int tempoTotal;
		private bool emContagem = false;

		public Form1()
		{
			InitializeComponent();
		}

		private void btn_iniciar_Click(object sender, EventArgs e)
		{
			
			if ((!emContagem) && (Convert.ToInt32(txb_tempoEscolhido.Text+0) > 0))
			{
				tempoTotal = Convert.ToInt32(txb_tempoEscolhido.Text);
				btn_iniciar.Text = "Parar";
				emContagem = true;

				Thread thread = new Thread(new ThreadStart(this.ContarTempo));
				thread.Start();
			}
			else if ((!emContagem) && ((Convert.ToInt32(txb_tempoEscolhido.Text + 0) <= 0) || (txb_tempoEscolhido.Text == "")))
			{
				MessageBox.Show("Incira algum valor");
			}
			else
			{
				emContagem = false;
				btn_iniciar.Text = "Iniciar";
			}
		}

		private void ContarTempo()
		{

			while (tempoTotal > 0)
			{
				tempoTotal--;

				AtualizarTempoRestante(tempoTotal);

				// Espera 1 segundo antes de atualizar novamente
				Thread.Sleep(1000);

				if (!emContagem)
				{
					break; // Se o botão "Parar" for pressionado, sai do loop
				}
			}

			if (emContagem)
			{
				emContagem = false;
				MostrarMensagemSobreposta("Tempo acabou!");
				this.Invoke((MethodInvoker)delegate
				{
					btn_iniciar.Text = "Iniciar";
				});
			}
		}

		private void AtualizarTempoRestante(int segundos)
		{
			TimeSpan tempo = TimeSpan.FromSeconds(segundos);
			this.Invoke((MethodInvoker)delegate
			{
				labelTempo.Text = "Tempo Restante: " + tempo.ToString(@"hh\:mm\:ss");
			});
		}

		private void MostrarMensagemSobreposta(string mensagem)
		{
			MessageBox.Show(mensagem, "Alerta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
		}
	}
}
