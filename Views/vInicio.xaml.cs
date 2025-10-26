namespace jcaillaguaS2.Views;

public partial class vInicio : ContentPage
{
	public vInicio()
	{
		InitializeComponent();
	}

    private async void btnCalcular_Clicked(object sender, EventArgs e)
    {
        if (!ValidarNotas())
            return;

        //Variables

        string Nombre = pkNombres.Items[pkNombres.SelectedIndex].ToString();
        string Fecha = dpFecha.Date.ToString();
        double ns01 = Convert.ToDouble(txtNs1.Text.Replace(',', '.'));
        double ns02 = Convert.ToDouble(txtNs2.Text.Replace(',', '.'));
        double ne01 = Convert.ToDouble(txtNe1.Text.Replace(',', '.'));
        double ne02 = Convert.ToDouble(txtNe2.Text.Replace(',', '.'));

        //Primer Parcial
        double Notas01 = (ns01) * 0.3;
        double Notae01 = (ne01) * 0.2;
        double NParcial01 = Notae01+Notas01;
        //Segundo Parcial
        double Notas02 = (ns02) * 0.3;
        double Notae02 = (ne02) * 0.2;
        double NParcial02 = Notae02 + Notas02;

        double NotaFinal = NParcial01 + NParcial02;

        // Determinar estado
        string Estado;
        if (NotaFinal >= 7)
            Estado = "APROBADO";
        else if (NotaFinal >= 5 && NotaFinal <= 6.9)
            Estado = "COMPLEMENTARIO";
        else
            Estado = "REPROBADO";

        // Mostrar en labels
        lblNt01.Text = NParcial01.ToString("0.00");
        lblNt02.Text = NParcial02.ToString("0.00");
        lblNf.Text = NotaFinal.ToString("0.00");
        lblEstado.Text = Estado;

        // Mostrar resumen en DisplayAlert
        string mensaje =
            $"Nombre: {Nombre}\n" +
            $"Fecha: {Fecha}\n\n" +
            $"Nota Parcial 1: {NParcial01:0.00}\n" +
            $"Nota Parcial 2: {NParcial02:0.00}\n" +
            $"Nota Final: {NotaFinal:0.00}\n" +
            $"Estado: {Estado}";

        await DisplayAlert("Resumen de Calificaciones", mensaje, "Aceptar");
    }


    private bool ValidarNotas()
    {
        bool esValido = true;
        lblError.Text = string.Empty;

        // Validar que se haya seleccionado un nombre
        if (pkNombres.SelectedIndex < 0)
        {
            lblError.Text = "Debe seleccionar un nombre de estudiante.";
            esValido = false;
        }

        // Lista de todos los Entry a validar
        var entradas = new Dictionary<string, Entry>
        {
            { "Nota Seguimiento 01", txtNs1 },
            { "Nota Examen 01", txtNe1 },
            { "Nota Seguimiento 02", txtNs2 },
            { "Nota Examen 02", txtNe2 }
        };

        foreach (var campo in entradas)
        {
            var entry = campo.Value;

            // Normaliza texto y reemplaza coma por punto
            string texto = entry.Text?.Replace(',', '.').Trim();

            // Si está vacío
            if (string.IsNullOrWhiteSpace(texto))
            {
                lblError.Text = $"El campo \"{campo.Key}\" no puede estar vacío.";
                entry.TextColor = Colors.Red;
                esValido = false;
                continue;
            }

            // Si no es numérico
            if (!double.TryParse(texto, out double valor))
            {
                lblError.Text = $"El campo \"{campo.Key}\" debe ser numérico.";
                entry.TextColor = Colors.Red;
                esValido = false;
                continue;
            }

            // Si no está en el rango permitido
            if (valor < 0.1 || valor > 10)
            {
                lblError.Text = $"El campo \"{campo.Key}\" debe estar entre 0.1 y 10.";
                entry.TextColor = Colors.Red;
                esValido = false;
                continue;
            }

            // Si pasa todas las validaciones
            entry.TextColor = Colors.Black;
        }

        return esValido;
    }
}

