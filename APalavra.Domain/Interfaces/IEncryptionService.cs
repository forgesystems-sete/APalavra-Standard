namespace APalavra.Domain.Interfaces;
public interface IEncryptionService
{
    string Criptografar(string textoPlano);
    string Descriptografar(string textoCifrado);
}
