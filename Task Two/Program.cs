// Task Two 

string str = "successfully";
Dictionary<char,int > letter  = new Dictionary<char,int>(); 
foreach (char c in str)
{
    if (letter.ContainsKey(c))
    {
        letter[c] ++; 
    }
    else
    {
        letter[c] = 1;
    } 
}
foreach (var item in letter)
{
    Console.WriteLine($"The Letters '{item.Key}' Repeated {item.Value} Times ");
}