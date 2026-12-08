
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Proyecto.Aplication;
using Proyecto.Aplication.Dtos.Producto;
using Proyecto.Entities;

namespace Proyecto.WebApi.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [Route("api/[controller]")]
    [ApiController]
    public class ProductosController : ControllerBase
    {
        private readonly ILogger<ProductosController> _logger;
        private readonly IApplication<Producto> _producto;
        private readonly IMapper _mapper;

        public ProductosController(
            ILogger<ProductosController> logger,
            IApplication<Producto> producto,
            IMapper mapper)
        {
            _logger = logger;
            _producto = producto;
            _mapper = mapper;
        }

        [HttpGet]
        [Route("All")]
        [Authorize(Roles = "Administrador")]
        public IActionResult All()
        {
            return Ok(_mapper.Map<IList<ProductoResponseDto>>(
                _producto.GetAll()));
        }

        [HttpGet]
        [Route("ById")]
        public IActionResult ById(int? Id)
        {
            if (!Id.HasValue)
            {
                return BadRequest();
            }

            Producto producto = _producto.GetById(Id.Value);

            if (producto is null)
            {
                return NotFound();
            }

            return Ok(_mapper.Map<ProductoResponseDto>(producto));
        }

        [HttpPost]
        public IActionResult Crear(ProductoRequestDto productoRequestDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }

            var producto = _mapper.Map<Producto>(productoRequestDto);

            _producto.Save(producto);

            return Ok(producto.Id);
        }

        [HttpPut]
        public IActionResult Editar(
            int? Id,
            ProductoRequestDto productoRequestDto)
        {
            if (!Id.HasValue)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return BadRequest();
            }

            Producto productoBack = _producto.GetById(Id.Value);

            if (productoBack is null)
            {
                return NotFound();
            }

            _mapper.Map(productoRequestDto, productoBack);

            _producto.Save(productoBack);

            return Ok(_mapper.Map<ProductoResponseDto>(productoBack));
        }

        [HttpDelete]
        public IActionResult Borrar(int? Id)
        {
            if (!Id.HasValue)
            {
                return BadRequest();
            }

            Producto productoBack = _producto.GetById(Id.Value);

            if (productoBack is null)
            {
                return NotFound();
            }

            _producto.Delete(productoBack.Id);

            return Ok();
        }
    }
}
