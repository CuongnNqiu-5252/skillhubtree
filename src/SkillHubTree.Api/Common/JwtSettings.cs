namespace SkillHubTree.Api.Common;
public class JwtSettings                                                                           
    {                                                                                                  
        public const string SectionName = "Jwt";                                                       
                                                                                                       
        public required string SecretKey { get; init; } // Bắt buộc >= 32 ký tự (256-bit cho HS256)    
        public required string Issuer { get; init; }    // Tên server phát hành token                  
        public required string Audience { get; init; }  // Bên sử dụng token (Frontend)                
        public int ExpiryMinutes { get; init; } = 60;   // Hạn sử dụng (phút)     
        public int RefreshTokenExpirtyMinutes {get;init;} = 24*7*60;                     
    }                                                                                                  