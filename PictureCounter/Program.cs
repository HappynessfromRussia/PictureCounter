using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PictureCounter
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int totalPictures = 52;   
            int picturesPerRow = 3;   

            int fullRows = totalPictures / picturesPerRow;  
            int extraPictures = totalPictures % picturesPerRow; 

            Console.WriteLine($"Всего картинок: {totalPictures}");
            Console.WriteLine($"Картинок в ряду: {picturesPerRow}");
            Console.WriteLine($"Полностью заполненных рядов: {fullRows}");
            Console.WriteLine($"Картинок сверх меры: {extraPictures}");

            Console.ReadLine();
        }
    }
}
