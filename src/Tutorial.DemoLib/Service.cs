namespace Tutorial.DemoLib;
public class Service
{
    public void DoSomething(string input)
    {
        try
        {
            throw new NotImplementedException();
        }
        catch (NotImplementedException)
        {
            // https://ericlippert.com/2008/09/10/vexing-exceptions/
            // https://en.wikipedia.org/wiki/Roslyn_(compiler)
        }
    }
}
