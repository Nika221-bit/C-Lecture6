//Void Method
void MyMethod(string name)
{
    Console.WriteLine($"Hello {name}");
}

MyMethod("nika");

//return Method

int ReturnMethod(int a, int b)
{
    return a + b;
}

ReturnMethod(5, 10);


//string method 
void StringLength()
{
    string shortext = "hello !123";
    string longtext = " !1234567890 hello !1234567890";
    
    int lenght = longtext.Length;
    Console.WriteLine(shortext.Length);
    Console.WriteLine(lenght);

    if(lenght > 40)
    {
        Console.WriteLine("Shecdoma didi teqstia");
    }
    else
    {
        Console.WriteLine("validacia warmatebit shesrulda");
    }
}

StringLength();

void StringIndex() 
{ 
  string text = "Gamarjoba!";

    int textLength = text.Length;
    int index = textLength - 1;

    char character = text[index];
    Console.WriteLine(character);

}

StringIndex();


void StringTrim()
{
    string text = "          hello          ";
    Console.WriteLine($"[{text.Trim()}]");

    string text2 = "****************hello*********";
    string trimtext = text2.Trim('*');
    Console.WriteLine(trimtext);
}
StringTrim();

void StringSubtring()
{
    string text = "Programming";
    string substring = text.Substring(0, 7);
    Console.WriteLine(text.Substring(3,4));
    Console.WriteLine(substring);
}

StringSubtring();

void StringEquals()
{
    string password = "pas1234";

    Console.WriteLine("enter logins password");
    string loginsPassword = Console.ReadLine();

    bool isCorrect = password.Equals(loginsPassword);
    
    if(isCorrect)
    {
          Console.ForegroundColor = ConsoleColor.Green;
         Console.WriteLine("warmatebit shexvedit");
    }
    else
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("arasworad shexvedit");
    }
    
}
StringEquals();

void StingSplit()
{
    string fruits = "apple,banana,orange";

    string[] fruitArray = fruits.Split(',');

    foreach (string fruit in fruitArray)
    {
        Console.WriteLine(fruit);
    }
}
StingSplit();

void StringReplace()
{
    string text = "I like programming. Programming is fun!";
    string newText = text.Replace("Programming", "C#");
    Console.WriteLine(newText);
}

StringReplace();

void StringContains()
{
    string text = "Hello, how are you?";
    bool containsHello = text.Contains("Hello");
    bool containsHi = text.Contains("Hi");
    Console.WriteLine($"Contains 'Hello': {containsHello}");
    Console.WriteLine($"Contains 'Hi': {containsHi}");
}