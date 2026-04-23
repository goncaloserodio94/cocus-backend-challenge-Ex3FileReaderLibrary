using FileReaderLibrary.Encryption;
using FileReaderLibrary.Factory;

// Test TXT
string txtPath = "sample.txt";
File.WriteAllText(txtPath, "Hello from the FileReaderLibrary! This is v4.");
Console.WriteLine("TXT content:");
Console.WriteLine(FileReaderFactory.GetReader(txtPath).Read(txtPath));
Console.WriteLine();

// Test XML
string xmlPath = "sample.xml";
File.WriteAllText(xmlPath, """
    <?xml version="1.0" encoding="utf-8"?>
    <root>
        <message>Hello from XML!</message>
        <version>4</version>
    </root>
    """);
Console.WriteLine("XML content:");
Console.WriteLine(FileReaderFactory.GetReader(xmlPath).Read(xmlPath));
Console.WriteLine();

// Test Encrypted TXT
string encryptedPath = "sample_encrypted.txt";
var aes = new AesEncryptionService();
File.WriteAllBytes(encryptedPath, aes.Encrypt("Secret message - v4."));
Console.WriteLine("Encrypted TXT (decrypted):");
Console.WriteLine(FileReaderFactory.GetReader(encryptedPath, encrypted: true).Read(encryptedPath));
Console.WriteLine();

// Test Secured XML - ADMIN (can read everything)
string confidentialPath = "confidential.xml";
File.WriteAllText(confidentialPath, """
    <?xml version="1.0" encoding="utf-8"?>
    <root>
        <secret>Top secret content!</secret>
    </root>
    """);
Console.WriteLine("Secured XML as ADMIN:");
Console.WriteLine(FileReaderFactory.GetReader(confidentialPath, secured: true, userRole: "admin").Read(confidentialPath));
Console.WriteLine();

// Test Secured XML - GUEST (should be blocked)
Console.WriteLine("Secured XML as GUEST:");
try
{
    Console.WriteLine(FileReaderFactory.GetReader(confidentialPath, secured: true, userRole: "guest").Read(confidentialPath));
}
catch (UnauthorizedAccessException ex)
{
    Console.WriteLine($"Access denied: {ex.Message}");
}