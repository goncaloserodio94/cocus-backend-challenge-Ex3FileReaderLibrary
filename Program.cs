using FileReaderLibrary.Factory;

// Test TXT
string txtPath = "sample.txt";
File.WriteAllText(txtPath, "Hello from the FileReaderLibrary! This is v2.");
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
        <version>2</version>
    </root>
    """);
var xmlReader = FileReaderFactory.GetReader(xmlPath);
Console.WriteLine("XML content:");
Console.WriteLine(xmlReader.Read(xmlPath));