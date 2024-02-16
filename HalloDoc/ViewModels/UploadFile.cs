using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace HalloDoc.ViewModels
{
    public class UploadFile
    {
        public IFormFile File { get; set; }
    }
}
