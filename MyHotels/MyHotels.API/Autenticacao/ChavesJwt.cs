using System.Security.Cryptography;
using Microsoft.IdentityModel.Tokens;

namespace MyHotels.API.Autenticacao;

// O par de chaves RSA: a PRIVADA assina (só a API a tem); a PÚBLICA verifica (pode ser dada a todos).
// Criadas no primeiro arranque na pasta Chaves; lidas nos seguintes.
public sealed class ChavesJwt
{
    public RsaSecurityKey Privada { get; }
    public RsaSecurityKey Publica { get; }
    public string PublicaPem { get; }   // para GET /api/auth/chave-publica

    private ChavesJwt(RSA rsa)
    {
        PublicaPem = rsa.ExportSubjectPublicKeyInfoPem();

        var rsaPublica = RSA.Create();
        rsaPublica.ImportFromPem(PublicaPem);

        // "kid" (key id): vai no header de cada token.
        var kid = Convert.ToHexString(SHA256.HashData(rsaPublica.ExportSubjectPublicKeyInfo()))[..16].ToLowerInvariant();

        Privada = new RsaSecurityKey(rsa) { KeyId = kid };
        Publica = new RsaSecurityKey(rsaPublica) { KeyId = kid };
    }

    public static ChavesJwt CarregarOuCriar(string pasta)
    {
        var ficheiroPrivada = Path.Combine(pasta, "chave-privada.pem");
        var ficheiroPublica = Path.Combine(pasta, "chave-publica.pem");

        var rsa = RSA.Create(2048);

        if (File.Exists(ficheiroPrivada))
        {
            rsa.ImportFromPem(File.ReadAllText(ficheiroPrivada));
        }
        else
        {
            Directory.CreateDirectory(pasta);
            File.WriteAllText(ficheiroPrivada, rsa.ExportPkcs8PrivateKeyPem());
            // A chave privada nunca vai para o GitHub.
            File.WriteAllText(Path.Combine(pasta, ".gitignore"), "*\n");
        }

        var chaves = new ChavesJwt(rsa);
        if (!File.Exists(ficheiroPublica))
            File.WriteAllText(ficheiroPublica, chaves.PublicaPem);

        return chaves;
    }
}