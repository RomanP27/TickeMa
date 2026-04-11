namespace TickeMa.Core.ValueObjects;
public enum ResultType
{
    Success = 0,
    NotFound,      // Для 404
    Conflict,      // Для 409 (имя занято)
    Validation,    // Для 400 (кривые данные)
    Unauthorized,  // Для 401
    Forbidden,     // Для 403
    Unexpected     // Для 500
}