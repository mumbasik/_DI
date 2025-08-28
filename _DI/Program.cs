using Microsoft.AspNetCore.Mvc;




namespace _DI
{

    public interface IAnimal
    {
        public string GetName();
        public string GetSound();
    }

    public interface IMessage
    {
        public void GetMessage(string message);
    }
  
    public class ConsoleOutput : IMessage
    {
        public void GetMessage(string message)
        {
             Console.WriteLine(message);
        }
    }
    public class FileOutPut : IMessage
    {
        private readonly string filePath = "objects.txt";

        public void GetMessage(string message)
        {
            
            File.AppendAllText(filePath, message + Environment.NewLine);
        }
    }
    public class Wolf : IAnimal
    {
        public string GetName() => "Wolf";
        public string GetSound() => "Howl";
    }
    public class Dog : IAnimal
    {
        public string GetName() => "Dog";
        public string GetSound() => "Bark";
    }

    public class Cat : IAnimal
    {
        public string GetName() => "Cat";
        public string GetSound() => "Meow";
    }

    [ApiController] 
    [Route("api/[controller]")]
    public class HelloController : ControllerBase
    {
        IEnumerable<IAnimal> animal;
        IMessage message;

        public HelloController(IEnumerable<IAnimal> animal, IMessage message)
        {
            this.animal = animal;
            this.message = message;
        }
        [HttpGet]
        public IActionResult Get()
        {
            foreach (var ani in animal)
            {
                message.GetMessage($"The {ani.GetName()} sounds {ani.GetSound()}");
            }
            return Ok("Messages sent");
        }
    }
    

    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllers();

            
            builder.Services.AddTransient<IMessage, FileOutPut>();

            builder.Services.AddTransient<IAnimal, Dog>();
            builder.Services.AddTransient<IAnimal, Cat>();
            builder.Services.AddTransient<IAnimal, Wolf>();

            builder.Services.AddTransient<IFigure, Circle>();
            builder.Services.AddTransient<IFigure, Square>();
            builder.Services.AddTransient<IFigure, Triangle>();

            

            var app = builder.Build();

            app.MapControllers();
            app.Run();

        }
    }
}
