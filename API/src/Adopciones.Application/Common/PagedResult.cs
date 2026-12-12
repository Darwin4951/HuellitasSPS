namespace Adopciones.Application.Common;

// Agrupa los resultados de una consulta paginada y calcula el total de páginas.
public sealed class PagedResult<T>
{
    public PagedResult(IReadOnlyList<T> items, int page, int pageSize, int total)
    {
        Items = items;
        Page = page;
        PageSize = pageSize;
        Total = total;
        TotalPages = pageSize <= 0 ? 0 : (int)Math.Ceiling(total / (double)pageSize);
    }

    public IReadOnlyList<T> Items { get; }

    public int Page { get; }

    public int PageSize { get; }

    public int Total { get; }

    public int TotalPages { get; }
}
