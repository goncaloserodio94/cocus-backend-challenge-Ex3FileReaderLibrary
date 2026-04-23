using FileReaderLibrary.Encryption;
using FileReaderLibrary.Factory;

// Test TXT
string txtPath = "sample.txt";
File.WriteAllText(txtPath, "Hello from the FileReaderLibrary! This is v3.");
var txtReader = FileReaderFactory.GetReader(txtPath);
Console.WriteLine("TXT content:");
Console.WriteLine(txtReader.Read(txtPath));
Console.WriteLine();

// Test XML
string xmlPath = "sample.xml";
File.WriteAllText(xmlPath, """
    <?xml version="1.0" encoding="utf-8"?>
    <root>
        <message>Hello from XML!</message>
        <version>3</version>
    </root>
    """);
var xmlReader = FileReaderFactory.GetReader(xmlPath);
Console.WriteLine("XML content:");
Console.WriteLine(xmlReader.Read(xmlPath));
Console.WriteLine();

// Test Encrypted TXT
string encryptedPath = "sample_encrypted.txt";
var aes = new AesEncryptionService();
byte[] encrypted = aes.Encrypt("Hello! This is a secret encrypted message - v3.");
File.WriteAllBytes(encryptedPath, encrypted);

var encryptedReader = FileReaderFactory.GetReader(encryptedPath, encrypted: true);
Console.WriteLine("Encrypted TXT content (decrypted):");
Console.WriteLine(encryptedReader.Read(encryptedPath));