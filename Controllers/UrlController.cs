using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Url_Shortner.Data;
using Url_Shortner.Models;

namespace Url_Shortner.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class UrlController : Controller
    {
        private readonly ApplicationDbContext db;

        public UrlController(ApplicationDbContext db)
        {
            this.db = db;
        }


        [HttpPost("shorten")]
        public async Task<IActionResult> ShortenUrlAPI([FromForm]string userUrl)
        {
            if(string.IsNullOrWhiteSpace(userUrl))
            {
                return BadRequest();
            }


            //Uri.TryCreate => Check karta hy ky user provided string ek valid url ban sakti hy ya nhi 
            //uriKind.Absolute => Check karta hy ky Compelete Url diya gaya hy , Out Uri uri valid url ki information return karta hy 
            if(!Uri.TryCreate(userUrl, UriKind.Absolute, out Uri? uri))
            {
                return BadRequest("Invalid Url");
            }

            // uri.Scheme check karta hy ky jo user ny url diya hy kia wo http and https ki format my hy ??
            if(uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps)
            {
                return BadRequest("only Http and Https Url are Allowed");
            }


            string characters = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";

            Random random = new Random();

            string shortCode;
            bool exist;

            do
            {
                shortCode = string.Empty;


                for (int a = 0; a < 6; a++)
                {

                    int index = random.Next(0, characters.Length);

                    char selectedCharacter = characters[index];

                    shortCode += selectedCharacter;

                }

                exist = await db.ShorterUrl.AnyAsync(a => a.ShortCode == shortCode);

            }
            while(exist);


            ShortUrl shortUrl = new ShortUrl();

            shortUrl.ShortCode = shortCode;
            shortUrl.OriginalUrl = userUrl;


            if(ModelState.IsValid)
            {
                await db.ShorterUrl.AddAsync(shortUrl);

                await db.SaveChangesAsync();

                string shortUrlResult = $"{Request.Scheme}://{Request.Host}/{shortCode}";

                return Ok(new
                {
                    shortCode = shortCode,
                    shortUrl = shortUrlResult
                });
                    
            }

            return BadRequest(ModelState);

        }



        [HttpGet("~/{shortCode}")]
        public async Task<IActionResult> RedirectUrlAPI(string shortCode)
        {
            var valid = await db.ShorterUrl.FirstOrDefaultAsync(a => a.ShortCode == shortCode);

            if(valid == null)
            {
                return NotFound("Short Url Not Found !");
            }

            return Redirect(valid.OriginalUrl);

        }










        public IActionResult Index()
        {
            return View();
        }
    }
}
