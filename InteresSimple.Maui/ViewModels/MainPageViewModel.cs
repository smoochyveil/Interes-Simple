using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using InteresSimple.Maui.Models;

namespace InteresSimple.Maui.ViewModels;

public partial class MainViewModel : ObservableObject
{
    [ObservableProperty]
    private string montoInicial;

    [ObservableProperty]
    private string tasaInteres;

    [ObservableProperty]
    private string duracionAños;

    [ObservableProperty]
    private string interesDelPeriodo;

    [ObservableProperty]
    private string importeTotal;

    [RelayCommand]
    private void Calcular()
    {
        decimal monto = decimal.Parse(MontoInicial);
        decimal tasa = decimal.Parse(TasaInteres);
        decimal anios = decimal.Parse(DuracionAños);

        InteresDelPeriodo = CalculadoraInteresSimple
            .CalcularInteresDelPeriodo(monto, tasa, anios).ToString("C2");
        ImporteTotal = CalculadoraInteresSimple
            .CalcularImporteTotalPagado(monto, tasa, anios).ToString("C2");
    }

    [RelayCommand]
    private void Limpiar()
    {
        MontoInicial = string.Empty;
        TasaInteres = string.Empty;
        DuracionAños = string.Empty;
        InteresDelPeriodo = string.Empty;
        ImporteTotal = string.Empty;
    }
}