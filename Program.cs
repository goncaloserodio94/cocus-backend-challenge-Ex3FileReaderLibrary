using FileReaderLibrary.Encryption;
using FileReaderLibrary.Factory;

var aes = new AesEncryptionService();

// Plain TXT
string txtPath = "sample.txt";
File.WriteAllText(txtPath, "Hello from the FileReaderLibrary! This is v9.");
Console.WriteLine("TXT content:");
Console.WriteLine(FileReaderFactory.GetReader(txtPath).Read(txtPath));
Console.WriteLine();

// Plain XML
string xmlPath = "sample.xml";
File.WriteAllText(xmlPath, """
    <?xml version="1.0" encoding="utf-8"?>
    <root>
        <message>Hello from XML!</message>
        <version>9</version>
    </root>
    """);
Console.WriteLine("XML content:");
Console.WriteLine(FileReaderFactory.GetReader(xmlPath).Read(xmlPath));
Console.WriteLine();

// Plain JSON
string jsonPath = "sample.json";
File.WriteAllText(jsonPath, """
    {
        "message": "Hello from JSON!",
        "version": 9
    }
    """);
Console.WriteLine("JSON content:");
Console.WriteLine(FileReaderFactory.GetReader(jsonPath).Read(jsonPath));
Console.WriteLine();

// Encrypted TXT
string encryptedTxtPath = "sample_encrypted.txt";
File.WriteAllBytes(encryptedTxtPath, aes.Encrypt("Secret TXT message - v9."));
Console.WriteLine("Encrypted TXT (decrypted):");
Console.WriteLine(FileReaderFactory.GetReader(encryptedTxtPath, encrypted: true).Read(encryptedTxtPath));
Console.WriteLine();

// Encrypted XML
string encryptedXmlPath = "sample_encrypted.xml";
File.WriteAllBytes(encryptedXmlPath, aes.Encrypt("""
    <?xml version="1.0" encoding="utf-8"?>
    <root>
        <secret>This XML was encrypted!</secret>
        <version>9</version>
    </root>
    """));
Console.WriteLine("Encrypted XML (decrypted):");
Console.WriteLine(FileReaderFactory.GetReader(encryptedXmlPath, encrypted: true).Read(encryptedXmlPath));
Console.WriteLine();

// Encrypted JSON
string encryptedJsonPath = "sample_encrypted.json";
File.WriteAllBytes(encryptedJsonPath, aes.Encrypt("""
    {
        "secret": "This JSON was encrypted!",
        "version": 9
    }
    """));
Console.WriteLine("Encrypted JSON (decrypted):");
Console.WriteLine(FileReaderFactory.GetReader(encryptedJsonPath, encrypted: true).Read(encryptedJsonPath));
Console.WriteLine();

// Secured TXT - ADMIN
string confidentialTxtPath = "confidential.txt";
File.WriteAllText(confidentialTxtPath, "Confidential TXT file!");
Console.WriteLine("Secured TXT as ADMIN:");
Console.WriteLine(FileReaderFactory.GetReader(confidentialTxtPath, secured: true, userRole: "admin").Read(confidentialTxtPath));
Console.WriteLine();

// Secured TXT - GUEST (blocked)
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

// Secured XML - ADMIN
string confidentialXmlPath = "confidential.xml";
File.WriteAllText(confidentialXmlPath, """
    <?xml version="1.0" encoding="utf-8"?>
    <root>
        <secret>Top secret XML!</secret>
    </root>
    """);
Console.WriteLine("Secured XML as ADMIN:");
Console.WriteLine(FileReaderFactory.GetReader(confidentialXmlPath, secured: true, userRole: "admin").Read(confidentialXmlPath));
Console.WriteLine();

// Secured XML - GUEST (blocked)
Console.WriteLine("Secured XML as GUEST:");
try
{
    Console.WriteLine(FileReaderFactory.GetReader(confidentialXmlPath, secured: true, userRole: "guest").Read(confidentialXmlPath));
}
catch (UnauthorizedAccessException ex)
{
    Console.WriteLine($"Access denied: {ex.Message}");
}
Console.WriteLine();

// Secured JSON - ADMIN
string confidentialJsonPath = "confidential.json";
File.WriteAllText(confidentialJsonPath, """
    {
        "secret": "Top secret JSON!",
        "version": 9
    }
    """);
Console.WriteLine("Secured JSON as ADMIN:");
Console.WriteLine(FileReaderFactory.GetReader(confidentialJsonPath, secured: true, userRole: "admin").Read(confidentialJsonPath));
Console.WriteLine();

// Secured JSON - GUEST (blocked)
Console.WriteLine("Secured JSON as GUEST:");
try
{
    Console.WriteLine(FileReaderFactory.GetReader(confidentialJsonPath, secured: true, userRole: "guest").Read(confidentialJsonPath));
}
catch (UnauthorizedAccessException ex)
{
    Console.WriteLine($"Access denied: {ex.Message}");
}