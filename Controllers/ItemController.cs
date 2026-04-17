using FoundIT_Core.Data;
using FoundIT_Core.Models;
using FoundIT_Core.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace FoundIT_Core.Controllers
{
    public partial class ItemController : Controller
    {
        private readonly AppDbContext _db;
        private readonly IWebHostEnvironment _env;
        private readonly FoundIT_Core.Services.IFileService _fileService;

        public ItemController(AppDbContext db, IWebHostEnvironment env, FoundIT_Core.Services.IFileService fileService)
        {
            _db  = db;
            _env = env;
            _fileService = fileService;
        }
    }
}
