using Microsoft.AspNetCore.Http;

namespace DataAccessLayer.ViewModels
{
    public class UploadFiles
    {
        public static string Upload(IFormFile UploadFile, int Requestid)
        {
            string filePath = null;
            if (UploadFile != null && UploadFile.Length > 0)
            {
                var fileName = Path.GetFileName(UploadFile.FileName);
                filePath = Path.Combine(fileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    UploadFile.CopyTo(fileStream);
                }
            }
            return filePath;
        }
        
        public static string phyUpload(IFormFile UploadFile, int Physicianid)
        {
            string filePath = null;
            if (UploadFile != null && UploadFile.Length > 0)
            {
                var fileName = Path.GetFileName(UploadFile.FileName);
                filePath = Path.Combine(fileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    UploadFile.CopyTo(fileStream);
                }
            }
            return filePath;
        }
    }
}