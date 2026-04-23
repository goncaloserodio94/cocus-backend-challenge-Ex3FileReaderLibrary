using FileReaderLibrary.Factory;

string filePath = "sample.txt";
File.WriteAllText(filePath, "Hello from the FileReaderLibrary! This is v1.");

var reader = FileReaderFactory.GetReader(filePath);
string content = reader.Read(filePath);

Console.WriteLine("File content:");
Console.WriteLine(content);