namespace Disposito.Domain.Architecture.Result;

public union Result(Ok, Error);
public union Result<T>(T, Error);
