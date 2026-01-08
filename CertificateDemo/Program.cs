using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;

// server:証明書から公開鍵をClientへ渡す
var server = new Server();
var client = new Client(server.PubulicKey);
Console.WriteLine("## Server");
Console.WriteLine("### 証明書生成");
Console.WriteLine(server.CertificateInfo);

Console.WriteLine("--");

// client:共通鍵生成、公開鍵で暗号化
Console.WriteLine("## Clisent");
Console.WriteLine("### [AES 共通鍵（暗号化）]");
Console.WriteLine(Convert.ToBase64String(client.EncryptKey));
Console.WriteLine(Convert.ToBase64String(client.EncryptIV));

Console.WriteLine("--");

// server:共通鍵を秘密鍵で復号
Console.WriteLine("## Server");
Console.WriteLine("### [AES 共通鍵（復号）]");
Console.WriteLine(Convert.ToBase64String(server.SetEncCommonKey(client.EncryptKey)));
Console.WriteLine(Convert.ToBase64String(server.SetEncCommonIV(client.EncryptIV)));

Console.WriteLine("--");

// server->client:共通鍵でメッセージ送信
Console.WriteLine("## Server->Client");
string message1 = "サーバからクライアントへメッセージ";
var serverMessage = server.Encrypt(Encoding.UTF8.GetBytes(message1));
var serverSignature = server.SignData(serverMessage);
Console.WriteLine("### Message(Server)");
Console.WriteLine(Convert.ToBase64String(serverMessage));
Console.WriteLine("### Signature(Server)");
Console.WriteLine(Convert.ToBase64String(serverSignature));
Console.WriteLine("### Message(Client)");
Console.WriteLine(Encoding.UTF8.GetString(client.Decrypt(serverMessage)));
Console.WriteLine("Signature Verify:{0}", server.PubulicKey.VerifyData(serverMessage, serverSignature, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1));

Console.WriteLine("--");

// client->server:共通鍵でメッセージ送信
Console.WriteLine("## Client->Server");
string message2 = "クライアントからサーバへメッセージ";
var clientMessage = client.Encrypt(Encoding.UTF8.GetBytes(message2));
Console.WriteLine("### Message(Client)");
Console.WriteLine(Convert.ToBase64String(clientMessage));
Console.WriteLine("### Message(Server)");
Console.WriteLine(Encoding.UTF8.GetString(server.Decrypt(clientMessage)));

Console.ReadLine();

abstract class Common
{
    protected byte[] Key { set; get; } = null!;
    protected byte[] IV { set; get; } = null!;

    private Aes CreateAes()
    {
        var aesAlg = Aes.Create();
        aesAlg.Key = Key!;
        aesAlg.IV = IV!;
        return aesAlg;
    }

    public byte[] Encrypt(byte[] plainData)
    {
        using var aesAlg = CreateAes();
        using var encryptor = aesAlg.CreateEncryptor(aesAlg.Key, aesAlg.IV);
        using var msEncrypt = new MemoryStream();
        using (var csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write))
        using (var bwEncrypt = new BinaryWriter(csEncrypt))
        {
            bwEncrypt.Write(plainData);
        }
        return msEncrypt.ToArray();
    }

    public byte[] Decrypt(byte[] encryptedData)
    {
        using var aesAlg = CreateAes();
        using var decryptor = aesAlg.CreateDecryptor(aesAlg.Key, aesAlg.IV);
        using var msDecrypt = new MemoryStream(encryptedData);
        using var csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read);
        using var msOutput = new MemoryStream();
        csDecrypt.CopyTo(msOutput);
        return msOutput.ToArray();
    }
}

class Server : Common
{
    public RSA PubulicKey => Certificate.GetRSAPublicKey()!;
    public string CertificateInfo => Certificate.ToString();

    X509Certificate2 Certificate { get; }

    public Server()
    {
        var req = new CertificateRequest(
            "CN=CertificateDemo",
            RSA.Create(2048),
            HashAlgorithmName.SHA256,
            RSASignaturePadding.Pkcs1);

        Certificate = req.CreateSelfSigned(DateTimeOffset.Now.AddDays(-1), DateTimeOffset.Now.AddYears(1));
    }

    public byte[] SetEncCommonKey(byte[] encAesKey)
    {
        return Key = Certificate.GetRSAPrivateKey()!.Decrypt(encAesKey, RSAEncryptionPadding.Pkcs1);
    }

    public byte[] SetEncCommonIV(byte[] encAesIV)
    {
        return IV = Certificate.GetRSAPrivateKey()!.Decrypt(encAesIV, RSAEncryptionPadding.Pkcs1);
    }

    public byte[] SignData(byte[] data)
    {
        return Certificate.GetRSAPrivateKey()!.SignData(data, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
    }
}

class Client : Common
{
    RSA publickey;

    public Client(RSA publickey) : base()
    {
        this.publickey = publickey;
        using var aes = Aes.Create();
        aes.KeySize = 256;
        aes.GenerateKey();
        aes.GenerateIV();
        Key = aes.Key;
        IV = aes.IV;
    }

    public byte[] EncryptKey => publickey.Encrypt(Key, RSAEncryptionPadding.Pkcs1);
    public byte[] EncryptIV => publickey.Encrypt(IV, RSAEncryptionPadding.Pkcs1);
}