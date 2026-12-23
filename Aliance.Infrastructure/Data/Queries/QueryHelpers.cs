namespace Aliance.Infrastructure.Data.Queries;

internal static class QueryHelpers
{
    public static int? Idade(DateOnly? nascimento, DateOnly hoje)
    {
        if (nascimento is not { } n)
            return null;

        var idade = hoje.Year - n.Year;
        return n > hoje.AddYears(-idade) ? idade - 1 : idade;
    }

    public static DateTime InicioDoDia(DateOnly data) => data.ToDateTime(TimeOnly.MinValue);

    public static DateTime FimDoDia(DateOnly data) => data.ToDateTime(TimeOnly.MaxValue);

    public static decimal Percentual(int parte, int total) => total == 0 ? 0 : Math.Round(parte * 100m / total, 1);
}
