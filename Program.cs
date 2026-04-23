using FileReaderLibrary.Encryption;
using FileReaderLibrary.Factory;

// Test plain TXT
string txtPath = "sample.txt";
File.WriteAllText(txtPath, "Hello from the FileReaderLibrary! This is v7.");
Console.WriteLine("TXT content:");
Console.WriteLine(FileReaderFactory.GetReader(txtPath).Read(txtPath));
Console.WriteLine();

// Test plain XML
string xmlPath = "sample.xml";
File.WriteAllText(xmlPath, """
    <?xml version="1.0" encoding="utf-8"?>
    <root>
        <message>Hello from XML!</message>
        <version>7</version>
    </root>
    """);
Console.WriteLine("XML content:");
Console.WriteLine(FileReaderFactory.GetReader(xmlPath).Read(xmlPath));
Console.WriteLine();

// Test plain JSON
string jsonPath = "sample.json";
File.WriteAllText(jsonPath, """
    {
        "message": "Hello from JSON!",
        "version": 7,
        "features": ["txt", "xml", "encrypted", "secured", "json"]
    }
    """);
Console.WriteLine("JSON content:");
Console.WriteLine(FileReaderFactory.GetReader(jsonPath).Read(jsonPath));
Console.WriteLine();

// Test Encrypted TXT
var aes = new AesEncryptionService();
string encryptedTxtPath = "sample_encrypted.txt";
File.WriteAllBytes(encryptedTxtPath, aes.Encrypt("Secret TXT message - v7."));
Console.WriteLine("Encrypted TXT (decrypted):");
Console.WriteLine(FileReaderFactory.GetReader(encryptedTxtPath, encrypted: true).Read(encryptedTxtPath));
Console.WriteLine();

// Test Encrypted XML
string encryptedXmlPath = "sample_encrypted.xml";
File.WriteAllBytes(encryptedXmlPath, aes.Encrypt("""
    <?xml version="1.0" encoding="utf-8"?>
    <root>
        <secret>This XML was encrypted!</secret>
        <version>7</version>
    </root>
    """));
Console.WriteLine("Encrypted XML (decrypted):");
Console.WriteLine(FileReaderFactory.GetReader(encryptedXmlPath, encrypted: true).Read(encryptedXmlPath));
Console.WriteLine();

// Test Secured TXT - ADMIN
string confidentialTxtPath = "confidential.txt";
File.WriteAllText(confidentialTxtPath, "This is a confidential TXT file!");
Console.WriteLine("Secured TXT as ADMIN:");
Console.WriteLine(FileReaderFactory.GetReader(confidentialTxtPath, secured: true, userRole: "admin").Read(confidentialTxtPath));
Console.WriteLine();

// Test Secured TXT - GUEST (blocked)
Console.WriteLine("Secured TXT as GUEST:");
try
{
    Console.WriteLine(FileReaderFactory.GetReader(confidentialTxtPath, secured: true, userRole: "guest").Read(confidentialTxtPath));
}
catch (UnauthorizedAccessException ex)
{
    Console.WriteLine($"Access denied: {ex.Message}");
}
Console.WriteLine();

// Test Secured XML - ADMIN
string confidentialXmlPath = "confidential.xml";
File.WriteAllText(confidentialXmlPath, """
    <?xml version="1.0" encoding="utf-8"?>
    <root>
        <secret>Top secret XML content!</secret>
    </root>
    """);
Console.WriteLine("Secured XML as ADMIN:");
Console.WriteLine(FileReaderFactory.GetReader(confidentialXmlPath, secured: true, userRole: "admin").Read(confidentialXmlPath));
Console.WriteLine();

// Test Secured XML - GUEST (blocked)
Console.WriteLine("Secured XML as GUEST:");
try
{
    Console.WriteLine(FileReaderFactory.GetReader(confidentialXmlPath, secured: true, userRole: "guest").Read(confidentialXmlPath));
}
catch (UnauthorizedAccessException ex)
{
    Console.WriteLine($"Access denied: {ex.Message}");
}