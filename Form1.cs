namespace Calculo_logaritmo
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            double numero = double.Parse(txtA.Text);
            double baseLog = double.Parse(txtB.Text);

            // Cálculo usando mudança de base
            double logNumero = Math.Log(numero);
            double logBase = Math.Log(baseLog);
            double resultado = logNumero / logBase;

            // Mostrar os passos
            rtbPassos.Clear();
            rtbPassos.AppendText($"Passo 1: Calcular logaritmo natural de {numero}\n");
            rtbPassos.AppendText($"         ln({numero}) = {logNumero:F4}\n");
            rtbPassos.AppendText($"Passo 2: Calcular logaritmo natural da base {baseLog}\n");
            rtbPassos.AppendText($"         ln({baseLog}) = {logBase:F4}\n");
            rtbPassos.AppendText($"Passo 3: Dividir os dois valores\n");
            rtbPassos.AppendText($"         {logNumero:F4} / {logBase:F4} = {resultado:F4}\n");
        }
    }
}
