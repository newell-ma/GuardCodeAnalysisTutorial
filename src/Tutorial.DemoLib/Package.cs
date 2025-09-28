namespace Tutorial.DemoLib
{

    /// <summary>
    /// an example of a class where constructor parameters are not checked for null
    /// </summary>
    public class Package
    {
        private readonly string _name;

        public Package(string name)
        {
            _name = name;
        }
    }

}