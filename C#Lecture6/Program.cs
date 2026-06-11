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