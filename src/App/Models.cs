namespace App;

public record Health(string Status, string Version);

public record ItemCreate(string? Name);

public record Item(int Id, string Name);
