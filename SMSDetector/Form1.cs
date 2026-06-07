namespace SMSDetector
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnProveri_Click(object sender, EventArgs e)
        {
           
            if (txtPoruka.Text != string.Empty)
            {
               
                var podataciZaAnalizu = new MLModel1.ModelInput()
                {
                    Col0 = txtPoruka.Text
                };

               
                var rezultat = MLModel1.Predict(podataciZaAnalizu);

                
                if (rezultat.PredictedLabel == 1)
                {
                    lblRezultat.Text = "UPOZORENJE: Ova poruka je SPAM (Prevara)!";
                    lblRezultat.ForeColor = Color.Red; 
                }
                else
                {
                    lblRezultat.Text = "Poruka je bezbedna (Legitimna).";
                    lblRezultat.ForeColor = Color.Green; 
                }
            }
            else
            {
                MessageBox.Show("Molimo vas ukucajte tekst poruke za proveru.", "Greska");
            }
        }
    }
}
