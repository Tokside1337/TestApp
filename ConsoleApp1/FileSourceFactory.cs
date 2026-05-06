using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public class FileSourceFactory
    {
        public IFileSource CreateFileSource(string filename, TextReader reader)
        {
            if (reader == null) throw new ArgumentNullException(nameof(reader));
            if (string.IsNullOrEmpty(filename)) throw new ArgumentException("Имя файла не может быть пустым.", nameof(filename));

            string extension = Path.GetExtension(filename).ToLowerInvariant();

            switch (extension)
            {
                case ".yaml":
                    return new YamlFileSource(reader);
                case ".tsv":
                    return new TabSeparatedFileSource(reader);
                default:
                    throw new ArgumentException($"Неподдерживаемый формат файла: {extension}");
            }
        }
    }
}
