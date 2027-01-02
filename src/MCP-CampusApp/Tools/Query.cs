namespace MCP_CampusApp.Tools;

// Small helper for the address of a list.
internal static class Query
{
    // Max 20 results, and only search when there is something to search.
    public static string List(string? search = null) =>
        "take=20" + (string.IsNullOrWhiteSpace(search)
            ? ""
            : $"&searchTerm={Uri.EscapeDataString(search)}");
}
