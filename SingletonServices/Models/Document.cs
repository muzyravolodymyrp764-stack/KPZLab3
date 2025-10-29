using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SingletonServices.Models
{
    public class Document
    {
        // У C# замість -name / +getName() прийнято використовувати властивості
        public string Name { get; private set; }
        public string Content { get; private set; }

        public Document(string name, string content)
        {
            Name = name;
            Content = content;
        }

        // методи з діаграмкі
        public string getName() => Name;
        public string getContent() => Content;
    }
}