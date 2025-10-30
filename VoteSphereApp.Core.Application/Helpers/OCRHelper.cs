using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//using Tesseract;

namespace VoteSphereApp.Core.Application.Helpers
{
    public class OcrHelper
    {
        private readonly string _tessdataPath;
        //private readonly TesseractEngine _engine;

        public OcrHelper(string tessdataPath)
        {
            _tessdataPath = tessdataPath;
        //    _engine = new TesseractEngine(_tessdataPath, "eng", EngineMode.TesseractOnly);
        }

        /*public string GetTextFromImage(string imagePath)
        {
            using (var img = Pix.LoadFromFile(imagePath))
            using (var page = _engine.Process(img))
            {
                return page.GetText();
            }
        }*/
    }
}
