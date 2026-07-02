namespace TrueCode.FinanceService.Application.DTOs;

public record CurrencyDto(int Id, string Name, decimal Rate);
public record FavoritesResponse(IReadOnlyList<CurrencyDto> Currencies);
