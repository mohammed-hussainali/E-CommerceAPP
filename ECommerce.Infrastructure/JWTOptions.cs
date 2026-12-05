namespace ECommerce.Infrastructure;

    public class JWTOptions
    {


       
            public string Issuer { get; set; }
            public string Audience { get; set; }
            public int TokenExpirationInMinuets { get; set; }
            public string SecretKey { get; set; }
      

    }

