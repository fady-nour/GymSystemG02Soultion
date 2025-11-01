using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystemG02BLL.Services.AttachmentService
{
    public class AttachmentService : IAttachmentService
    {
        private readonly string[] allowedExtensions = { ".jpg", ".png", ".jpeg" };
        private readonly long maxsize = 5 * 1024 * 1024;
        public bool Delete(string fileName, string folderName)
        {
            try
            {
                if(string.IsNullOrEmpty(fileName)||string.IsNullOrEmpty(folderName))return false;
                var FullPath = Path.Combine(Directory.GetCurrentDirectory(),"wwwroot/images",folderName,fileName);
                if(File.Exists(FullPath))
                {
                    File.Delete(FullPath);
                    return true;
                }
                return false;




            }
            catch (Exception e)
            {

                Console.WriteLine($"Failed Delete Photo {e}");
                return false;
            }

        }

        public string? Upload(string folderName, IFormFile file)
        {
            try
            {
                if (folderName == null || file is null || file.Length == 0) return null;
                if (file.Length > maxsize) return null;
                var ext = Path.GetExtension(file.FileName).ToLower();
                if (!allowedExtensions.Contains(ext)) return null;
                var FolderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images", folderName);
                if (!Directory.Exists(FolderPath)) Directory.CreateDirectory(FolderPath);
                var FileName = Guid.NewGuid().ToString() + ext;
                var FilePath = Path.Combine(FolderPath, FileName);
                var FileStream = new FileStream(FilePath, FileMode.Create);
                file.CopyTo(FileStream);
                return FileName;
            }
            catch (Exception e)
            {

                Console.WriteLine($"Failed Upload Photo {e}");
                return null;
            }

        }
    }
}
