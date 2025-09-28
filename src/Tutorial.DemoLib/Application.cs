using System;

namespace Tutorial.DemoLib
{

    /// <summary>
    /// An example of a class where the constructor checks for null arguments.
    /// </summary>
    public class Application
    {
        private readonly string _name;

        public Application(string name)
        {
            if (name is null)
            {
                throw new ArgumentNullException(nameof(name));
            }
            _name = name;
        }
    }

}