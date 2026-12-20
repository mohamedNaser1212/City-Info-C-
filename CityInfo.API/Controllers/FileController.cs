using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;

namespace CityInfo.API.Controllers

{



    [Route("api/files")]
    [ApiController]
    public class FileController : ControllerBase
    {
        private readonly FileExtensionContentTypeProvider _fileExtensionContentTypeProvider;

        public FileController(
           FileExtensionContentTypeProvider fileExtensionContentTypeProvider
            )
        {
            _fileExtensionContentTypeProvider = fileExtensionContentTypeProvider ??
                throw new System.ArgumentNullException(
                    nameof(fileExtensionContentTypeProvider));

        }


        [HttpGet("{fileId}")]
        public ActionResult GetFile(string fileId)
        {

            var filePath = "Mohamed_Nasser_Flutter_Developer_CV.pdf";

            if (!System.IO.File.Exists(filePath))
            {
                return NotFound();
            }
            if (!_fileExtensionContentTypeProvider.TryGetContentType(
                filePath, out var contentType))
            {
                contentType = "application/octet-stream";// default type for any binary data 
            }
            var fileBytes = System.IO.File.ReadAllBytes(filePath);
            return File(fileBytes, contentType, Path.GetFileName(filePath));
        }


    }
}
