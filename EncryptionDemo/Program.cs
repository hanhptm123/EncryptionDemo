namespace EncryptionDemo
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            var encryptionService = new StringEncryptionService();

            const string passphrase = "thisismykey!";
            const string message = "Mihaisabeautifulgirl";

            Console.WriteLine($"Original: {message}");

            // Mã hóa
            var encrypted = await encryptionService.EncryptAsync(message, passphrase);
            Console.WriteLine($"Encrypted: {BitConverter.ToString(encrypted)}");

            // Giải mã
            var decrypted = await encryptionService.DecryptAsync(encrypted, passphrase);
            Console.WriteLine($"Decrypted: {decrypted}");
        }
    }
}
