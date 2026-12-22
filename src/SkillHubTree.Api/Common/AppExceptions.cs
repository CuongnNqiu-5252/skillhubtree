
namespace SkillHubTree.Api.Common;

public class NotFoundException(string message) : Exception(message);   // 404
public class ForbiddenException(string message) : Exception(message);  // 403
public class ConflictException(string message) : Exception(message);   // 409
public class BadRequestException(string message) : Exception(message); // 400