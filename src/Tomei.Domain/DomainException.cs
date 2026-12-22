namespace Tomei.Domain;

/// <summary>
/// A business rule was violated. The API translates it into a 422 ProblemDetails,
/// so the message is written for the user (in Portuguese).
/// </summary>
public class DomainException(string message) : Exception(message);
