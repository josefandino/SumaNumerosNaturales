using Avalonia.Controls;
using Avalonia.Interactivity;

namespace SumaNumerosNaturales;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    
        BtnCalcular.Click += OnCalcularClick;
        BtnLimpiar.Click += BtnLimpiar_Click;
    }

    private void OnCalcularClick(object? sender, RoutedEventArgs e)
    {
        if (int.TryParse(InputNumero.Text, out int n))
        {
            int suma = 0;
            for (int i = 1; i <= n; i++)
            {
                suma += i;
            }

            Resultado.Text = $"La suma de los números hasta {n} es: {suma}";
        }
        else
        {
            Resultado.Text = "Ingrese un número válido.";
        }
    }

    private void BtnLimpiar_Click(object? sender, RoutedEventArgs e)
    {
        InputNumero.Text = string.Empty;
        Resultado.Text = string.Empty;
    }
}
