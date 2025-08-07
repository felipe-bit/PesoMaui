namespace PesoMaui
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }
        private void Button_Clicked(object sender, EventArgs e)
        {
            double peso = Convert.ToDouble(PesoEntry.Text);
            double altura = Convert.ToDouble(AlturaEntry.Text);

            if (peso > 0 && altura > 0)
            {
                double imc = peso / (altura * altura);
                string classificacao = ClassificarImc(imc);

                ResultadoLabel.Text = $"IMC: {imc}\nClassificação: {classificacao}";
                ResultadoLabel.TextColor = Colors.DarkGreen;
            }
            else
            {
                ResultadoLabel.Text = "Por favor, insira valores válidos para peso e altura.";
                ResultadoLabel.TextColor = Colors.DarkRed;
            }
        }

        private string ClassificarImc(double imc)
        {
            if (imc < 18.5)
                return "Abaixo do peso";
            else if (imc < 25)
                return "Peso normal";
            else if (imc < 30)
                return "Sobrepeso";
            else if (imc < 35)
                return "Obesidade grau I";
            else if (imc < 40)
                return "Obesidade grau II";
            else
                return "Obesidade grau III (mórbida)";
        }


    }
}
