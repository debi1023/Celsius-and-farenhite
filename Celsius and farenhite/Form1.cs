namespace Celsius_and_farenhite
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            textBox2.Text = CelsiusToFahrenheitWithStrings(textBox1.Text);
            textBox4.Text = CelsiusToFahrenheitWithStrings(textBox3.Text);
            textBox6.Text = CelsiusToFahrenheitWithStrings(textBox5.Text);

        }
           


        public double CelsiusToFahrenheit(double celsius)
        {

            double fahrenheit = 32 + celsius * (9.0 / 5.0);
            return fahrenheit;
        }


        public double FahrenheitToCelsius(double fahrenheit)
        {
            double celsius = (fahrenheit - 32) * (5.0 / 9.0);
            return celsius;
        }

        public string CelsiusToFahrenheitWithStrings(string celsius)
        {
            double celsiusDouble = 0;
            if (celsius != "")
            {
                celsiusDouble = Convert.ToDouble(celsius);
            }

            double fahrenheit = CelsiusToFahrenheit(celsiusDouble);
            return fahrenheit.ToString();
        }

        public string FahrenheitToCelsiusWithStrings(string fahrenheit)
        {
            double fahrenheitDouble = 0;
            if (fahrenheit != "")
            {
                fahrenheitDouble = Convert.ToDouble(fahrenheit);
            }
            double celsius = FahrenheitToCelsius(fahrenheitDouble);
            return celsius.ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Text = FahrenheitToCelsiusWithStrings(textBox2.Text);
            textBox3.Text = FahrenheitToCelsiusWithStrings(textBox4.Text);
            textBox5.Text = FahrenheitToCelsiusWithStrings(textBox6.Text);
        }
    }
}
