namespace FirstWebAPI
{
    //Step1 
    public interface IGreetingService
    {

        string Greet(string name);
        
    }

    //Step 2
    public class GreetingService : IGreetingService
    {
        public string Greet(string name)
        {
            return $"Welcome, {name}";
        }
    }
}
