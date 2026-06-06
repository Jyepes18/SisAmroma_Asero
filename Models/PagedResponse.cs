namespace Models;

public class PagedResponse<T>
{
    public IList<T> Data { get; set; } = [];

    public int Total { get; set; }
}