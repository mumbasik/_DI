using Microsoft.AspNetCore.Mvc;


namespace _DI
{
    public interface IFigure 
    {
        string Name();
        string Shape();
    }

  

    public class Circle : IFigure
    {
        public string Name() => "Circle";
        public string Shape() => "Round";
    }

    public class Square : IFigure
    {
        public string Name() => "Square";
        public string Shape() => "4 sides";
    }

    public class Triangle : IFigure
    {
        public string Name() => "Triangle";
        public string Shape() => "3 sides";
    }

    [ApiController]
    [Route("api/[controller]")]
    public class FigureController : ControllerBase
    {
         IEnumerable<IFigure> figure; 
         IMessage message;

        public FigureController(IEnumerable<IFigure> figure, IMessage message) 
        {
            this.figure = figure;
            this.message = message;
        }
        [HttpGet]
      public  IActionResult Get()
        {
            foreach (var fig in figure)
            {
                message.GetMessage($"The {fig.Name()} has {fig.Shape()}");
            }
            return Ok("Done");
        }
    }

    public class _Task3x4
    {
    }
}
