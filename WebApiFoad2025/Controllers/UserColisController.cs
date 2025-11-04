using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApiFoad2025.Models.UserColis;
using WebApiFoad2025.Services;

namespace WebApiFoad2025.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserColisController : ControllerBase
    {
        private IUserColisService _userColisService;
        private IMapper _mapper;
        public UserColisController(
       IUserColisService userColisService,IMapper mapper)
        {
            _userColisService = userColisService;
            _mapper = mapper;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var users = _userColisService.GetAll();
            return Ok(users);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var user = _userColisService.GetById(id);
            return Ok(user);
        }

        [HttpPost]
        public IActionResult Create(CreateRequest model)
        {
            _userColisService.Create(model);
            return Ok(new { message = "User créé" });
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, UpdateRequest model)
        {
            _userColisService.Update(id, model);
            return Ok(new { message = "User mise a jour" });
        }
    }
}
