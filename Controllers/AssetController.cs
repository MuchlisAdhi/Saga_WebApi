using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Saga.Domain.Entities.Employees;
using Saga.WebApi.Infrastructures.Attributes;
using Saga.WebApi.Infrastructures.Services;
using SidoAgung.Saga.Common.Model;
using SidoAgung.WebApi.Common.Model;
using System.Net;

namespace Saga.WebApi.Controllers;

[Route("wongnormal/[controller]/[action]")]
[ApiController]
[ApiLoggedIn]
public class AssetController(IRepositoryService _repositoryService) : ControllerBase
{
    [HttpGet("{assetkey}")]
    public async Task<ApiResponse<string>> GetFileStream(Guid assetkey)
    {
        var fileStream = await _repositoryService.GetFileStream(assetkey);

        if (fileStream == null)
        {
            return new ApiResponse<string>
            {
                StatusCode = HttpStatusCode.NotFound,
                Message = String.Empty,
                Data = null
            };
        }
        using var memoryStream = new MemoryStream();
        fileStream.CopyTo(memoryStream);
        var bytes = memoryStream.ToArray();
        return new ApiResponse<string>
        {
            StatusCode = HttpStatusCode.OK,
            Message = String.Empty,
            Data = Convert.ToBase64String(bytes)
        };
    }


    [HttpPut("{employeekey}")]
    public async Task<ApiResponse<Employee>> ChangePhotoProfile(Guid employeekey, IFormFile photoFile)
    {
        try
        {
            // Validasi file
            if (photoFile == null || photoFile.Length == 0)
            {
                return new ApiResponse<Employee>
                {
                    StatusCode = HttpStatusCode.BadRequest,
                    Message = "File foto tidak boleh kosong!",
                    Data = null
                };
            }
             
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".bmp" };
            var fileExtension = Path.GetExtension(photoFile.FileName).ToLowerInvariant();

            if (!allowedExtensions.Contains(fileExtension))
            {
                return new ApiResponse<Employee>
                {
                    StatusCode = HttpStatusCode.BadRequest,
                    Message = "Format file tidak didukung! Gunakan: jpg, jpeg, png, gif, atau bmp",
                    Data = null
                };
            }

            // Validasi ukuran file (misalnya maksimal 5MB)
            if (photoFile.Length > 5 * 1024 * 1024)
            {
                return new ApiResponse<Employee>
                {
                    StatusCode = HttpStatusCode.BadRequest,
                    Message = "Ukuran file terlalu besar! Maksimal 5MB",
                    Data = null
                };
            }

            // Update foto profile
            var updatedEmployee = await _repositoryService.ChangeEmployeePhotoProfile(employeekey, photoFile);

            return new ApiResponse<Employee>
            {
                StatusCode = HttpStatusCode.OK,
                Message = "Foto profil berhasil diubah",
                Data = updatedEmployee
            };
        }
        catch (KeyNotFoundException ex)
        {
            return new ApiResponse<Employee>
            {
                StatusCode = HttpStatusCode.NotFound,
                Message = ex.Message,
                Data = null
            };
        }
        catch (Exception ex)
        {
            return new ApiResponse<Employee>
            {
                StatusCode = HttpStatusCode.InternalServerError,
                Message = $"Terjadi kesalahan: {ex.Message}",
                Data = null
            };
        }
    }

    [HttpPost]
    public async Task<ApiResponse<UploadDocumentResponse>> UploadDocument(IFormFile documentFile, [FromForm] string? description = null)
    {
        try
        {
            // Validasi file
            if (documentFile == null || documentFile.Length == 0)
            {
                return new ApiResponse<UploadDocumentResponse>
                {
                    StatusCode = HttpStatusCode.BadRequest,
                    Message = "File dokumen tidak boleh kosong!",
                    Data = null
                };
            }

            // Validasi format file dokumen
            var allowedExtensions = new[] { ".doc", ".docx", ".pdf", ".xls", ".xlsx", ".txt", ".csv", ".ppt", ".pptx", ".zip", ".rar" };
            var fileExtension = Path.GetExtension(documentFile.FileName).ToLowerInvariant();

            if (!allowedExtensions.Contains(fileExtension))
            {
                return new ApiResponse<UploadDocumentResponse>
                {
                    StatusCode = HttpStatusCode.BadRequest,
                    Message = "Format file tidak didukung! Gunakan: doc, docx, pdf, xls, xlsx, txt, csv, ppt, zip, rar",
                    Data = null
                };
            }

            // Validasi ukuran file (misalnya maksimal 10MB untuk dokumen)
            if (documentFile.Length > 10 * 1024 * 1024)
            {
                return new ApiResponse<UploadDocumentResponse>
                {
                    StatusCode = HttpStatusCode.BadRequest,
                    Message = "Ukuran file terlalu besar! Maksimal 10MB",
                    Data = null
                };
            }

            // Upload dokumen
            var uploadResult = await _repositoryService.UploadDocument(documentFile, description);

            return new ApiResponse<UploadDocumentResponse>
            {
                StatusCode = HttpStatusCode.OK,
                Message = "Dokumen berhasil diupload",
                Data = uploadResult
            };
        }
        catch (Exception ex)
        {
            return new ApiResponse<UploadDocumentResponse>
            {
                StatusCode = HttpStatusCode.InternalServerError,
                Message = $"Terjadi kesalahan: {ex.Message}",
                Data = null
            };
        }
    }

    [HttpGet("{assetkey}")]
    public async Task<IActionResult> DownloadDocument(Guid assetkey)
    {
        try
        {
            var documentInfo = await _repositoryService.GetDocumentInfo(assetkey);
            if (documentInfo == null)
            {
                return NotFound("Dokumen tidak ditemukan");
            }

            var fileStream = await _repositoryService.GetFileStreamDocument(assetkey);
            if (fileStream == null)
            {
                return NotFound("File tidak ditemukan");
            }

            return File(fileStream, documentInfo.ContentType, documentInfo.OriginalFileName);
        }
        catch (Exception ex)
        {
            return BadRequest($"Error: {ex.Message}");
        }
    }


    [HttpGet]
    public async Task<ApiResponse<List<DocumentInfo>>> GetDocuments([FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] string? fileType = null)
    {
        try
        {
            var documents = await _repositoryService.GetDocuments(page, pageSize, fileType);

            return new ApiResponse<List<DocumentInfo>>
            {
                StatusCode = HttpStatusCode.OK,
                Message = "Success",
                Data = documents
            };
        }
        catch (Exception ex)
        {
            return new ApiResponse<List<DocumentInfo>>
            {
                StatusCode = HttpStatusCode.InternalServerError,
                Message = ex.Message,
                Data = null
            };
        }
    }


}
