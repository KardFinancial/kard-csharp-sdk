namespace KardFinancial;

/// <summary>
/// This exception type will be thrown for any non-2XX API responses.
/// </summary>
[Serializable]
public class ForbiddenError(object body) : KardApiException("ForbiddenError", 403, body);
