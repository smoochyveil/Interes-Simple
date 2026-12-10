namespace InteresSimple.Maui.Models;

public static class CalculadoraInteresSimple
{

    public static decimal CalcularInteresDelPeriodo(decimal capital, decimal tasaAnualPorcentaje, decimal años)
    {
        decimal tasa = tasaAnualPorcentaje / 100m;
        return capital * tasa * años;
    }

    public static decimal CalcularImporteTotalPagado(decimal capital, decimal tasaAnualPorcentaje, decimal años)
    {
        return capital + CalcularInteresDelPeriodo(capital, tasaAnualPorcentaje, años);
    }
}