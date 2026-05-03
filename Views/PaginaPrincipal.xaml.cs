namespace T2_JARCOS.Views;
//Hello there asad
public partial class PaginaPrincipal : ContentPage
{
	public PaginaPrincipal(string usuario)
	{
		InitializeComponent();
        FechaPicker.Date = DateTime.Now;
	}

    private void OnNotaChanged(object sender, TextChangedEventArgs e)
    {
        LblParcial1.Text = "Nota Parcial 1: " + CalcularParcial(EntrySeg1.Text, EntryEx1.Text);
        LblParcial2.Text = "Nota Parcial 2: " + CalcularParcial(EntrySeg2.Text, EntryEx2.Text);
    }
    private string CalcularParcial(string seg, string ex)
    {
        if (EsNotaValida(seg, out double s) && EsNotaValida(ex, out double e))
            return (s * 0.3 + e * 0.2).ToString("F2");

        return "—";
    }
    private bool EsNotaValida(string texto, out double valor)
    {
        valor = 0.1;
        return !string.IsNullOrWhiteSpace(texto)
            && double.TryParse(texto.Replace(',', '.'),
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture,
                out valor)
            && valor >= 0.1 && valor <= 10;
    }

    private void BtnCalcular_Clicked(object sender, EventArgs e)
    {
        bool ok = true;

        LblErrPicker.IsVisible = PickerEstudiante.SelectedIndex == -1;
        if (LblErrPicker.IsVisible) ok = false;

        LblErrSeg1.IsVisible = !EsNotaValida(EntrySeg1.Text, out double seg1);
        LblErrEx1.IsVisible = !EsNotaValida(EntryEx1.Text, out double ex1);
        LblErrSeg2.IsVisible = !EsNotaValida(EntrySeg2.Text, out double seg2);
        LblErrEx2.IsVisible = !EsNotaValida(EntryEx2.Text, out double ex2);

        if (LblErrSeg1.IsVisible || LblErrEx1.IsVisible ||
            LblErrSeg2.IsVisible || LblErrEx2.IsVisible) ok = false;

        if (!ok) return;

        // Calcular
        double parcial1 = seg1 * 0.3 + ex1 * 0.2;
        double parcial2 = seg2 * 0.3 + ex2 * 0.2;
        double notaFinal = parcial1 + parcial2;

        string estado = notaFinal >= 7 ? "APROBADO" :
                        notaFinal >= 5 ? "COMPLEMENTARIO" :
                                           "REPROBADO";

        string mensaje =
            $"Nombre: {PickerEstudiante.SelectedItem}\n" +
            $"Fecha: {FechaPicker.Date:dd/MM/yyyy}\n\n" +
            $"Nota Parcial 1: {parcial1:F2}\n" +
            $"Nota Parcial 2: {parcial2:F2}\n" +
            $"Nota Final: {notaFinal:F2}\n\n" +
            $"Estado: {estado}";

        DisplayAlertAsync("Resultado del Estudiante", mensaje, "Cerrar");
    }

    private void BtnReset_Clicked(object sender, EventArgs e)
    {
        PickerEstudiante.SelectedIndex = -1;
        FechaPicker.Date = DateTime.Today;
        EntrySeg1.Text = EntryEx1.Text = "";
        EntrySeg2.Text = EntryEx2.Text = "";
        LblParcial1.Text = "Nota Parcial 1: —";
        LblParcial2.Text = "Nota Parcial 2: —";
        LblErrPicker.IsVisible = LblErrSeg1.IsVisible = LblErrEx1.IsVisible = false;
        LblErrSeg2.IsVisible = LblErrEx2.IsVisible = false;
    }
}