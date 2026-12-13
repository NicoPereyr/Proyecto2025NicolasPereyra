using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Proyecto.Entities.MicrosoftIdentity;
using AutoMapper;
using Proyecto.Aplication.Dtos.Identity.User;
using Microsoft.EntityFrameworkCore;

namespace Proyecto.WebApi.Controllers.Identity
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly RoleManager<Role> _roleManager;
        private readonly UserManager<User> _userManager;
        private readonly ILogger<UsersController> _logger;
        private readonly IMapper _mapper;
        public UsersController(
            RoleManager<Role> roleManager,
            UserManager<User> userManage,
            ILogger<UsersController> logger,
            IMapper mapper)
        {
            _roleManager = roleManager;
            _logger = logger;
            _userManager = userManage;
            _mapper = mapper;
        }

        [HttpGet]
        [Route("All")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> All()
        {
            var usuarios = await _userManager.Users.ToListAsync();

            var usuariosDto = new List<UserResponseDto>();

            foreach (var usuario in usuarios)
            {
                var usuarioDto = _mapper.Map<UserResponseDto>(usuario);

                usuarioDto.Roles = await _userManager.GetRolesAsync(usuario);

                usuariosDto.Add(usuarioDto);
            }

            return Ok(usuariosDto);
        }
        [HttpPost]
        [Route("AddRoleToUser")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Guardar(string userId, string roleId)
        {
            var user = _userManager.FindByIdAsync(userId).Result;
            var role = _roleManager.FindByIdAsync(roleId).Result;
            if (user is not null && role is not null)
            {
                var status = await _userManager.AddToRoleAsync(user, role.Name);
                if (status.Succeeded)
                {
                    return Ok(new { user = user.UserName, rol = role.Name });
                }
            }
            return BadRequest(new { userId = userId, roleId = roleId });
        }

        [HttpDelete]
        [Route("RemoveRoleFromUser")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> QuitarRol(string userId, string roleId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            var role = await _roleManager.FindByIdAsync(roleId);

            if (user is null || role is null)
            {
                return NotFound();
            }

            var status = await _userManager.RemoveFromRoleAsync(
                user, role.Name);

            if (!status.Succeeded)
            {
                return BadRequest(status.Errors);
            }

            var usuarioDto = _mapper.Map<UserResponseDto>(user);

            usuarioDto.Roles = await _userManager.GetRolesAsync(user);

            return Ok(usuarioDto);
        }

        [HttpPut]
        [Route("BlockUser")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> BloquearUsuario(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);

            if (user is null)
            {
                return NotFound();
            }

            var enabled = await _userManager.SetLockoutEnabledAsync(
                user, true);

            if (!enabled.Succeeded)
            {
                return BadRequest(enabled.Errors);
            }

            var status = await _userManager.SetLockoutEndDateAsync(
                user, DateTimeOffset.MaxValue);

            if (!status.Succeeded)
            {
                return BadRequest(status.Errors);
            }

            var usuarioDto = _mapper.Map<UserResponseDto>(user);

            usuarioDto.Roles = await _userManager.GetRolesAsync(user);

            return Ok(usuarioDto);
        }


        [HttpPut]
        [Route("UnblockUser")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> DesbloquearUsuario(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);

            if (user is null)
            {
                return NotFound();
            }

            var status = await _userManager.SetLockoutEndDateAsync(
                user, null);

            if (!status.Succeeded)
            {
                return BadRequest(status.Errors);
            }

            var usuarioDto = _mapper.Map<UserResponseDto>(user);

            usuarioDto.Roles = await _userManager.GetRolesAsync(user);

            return Ok(usuarioDto);
        }


        [HttpGet]
        [Route("ById")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> ById(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);

            if (user is null)
            {
                return NotFound();
            }

            var usuarioDto = _mapper.Map<UserResponseDto>(user);

            usuarioDto.Roles = await _userManager.GetRolesAsync(user);

            return Ok(usuarioDto);
        }
        
        
        [HttpGet]
        [Route("ByEmail")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> ByEmail(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);

            if (user is null)
            {
                return NotFound();
            }

            var usuarioDto = _mapper.Map<UserResponseDto>(user);

            usuarioDto.Roles = await _userManager.GetRolesAsync(user);

            return Ok(usuarioDto);
        }


        [HttpGet]
        [Route("BlockedUsers")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> BlockedUsers()
        {
            var usuarios = await _userManager.Users.ToListAsync();

            var usuariosDto = new List<UserResponseDto>();

            foreach (var usuario in usuarios)
            {
                if (await _userManager.IsLockedOutAsync(usuario))
                {
                    var usuarioDto = _mapper.Map<UserResponseDto>(usuario);

                    usuarioDto.Roles = await _userManager.GetRolesAsync(usuario);

                    usuariosDto.Add(usuarioDto);
                }
            }
            return Ok(usuariosDto);
        }


        [HttpGet]
        [Route("ByRole")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> ByRole(string roleName)
        {
            var usuarios = await _userManager.Users.ToListAsync();

            var usuariosDto = new List<UserResponseDto>();

            foreach (var usuario in usuarios)
            {
                if (await _userManager.IsInRoleAsync(usuario, roleName))
                {
                    var usuarioDto = _mapper.Map<UserResponseDto>(usuario);

                    usuarioDto.Roles = await _userManager.GetRolesAsync(usuario);

                    usuariosDto.Add(usuarioDto);
                }
            }
            return Ok(usuariosDto);
        }

        [HttpPut]
        [Route("BlockUserTemporary")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> BlockUserTemporary(string userId, int dias)
        {
            if (dias <= 0)
            {
                return BadRequest(new { message = "El número de días debe ser mayor a cero." });
            }
            var user = await _userManager.FindByIdAsync(userId);

            if (user is null)
            {
                return NotFound();
            }
            var enabled = await _userManager.SetLockoutEnabledAsync(
                user, true);

            if (!enabled.Succeeded)
            {
                return BadRequest(enabled.Errors);
            }

            var status = await _userManager.SetLockoutEndDateAsync(
                user, DateTimeOffset.UtcNow.AddDays(dias));

            if (!status.Succeeded)
            {
                return BadRequest(status.Errors);
            }
            var usuarioDto = _mapper.Map<UserResponseDto>(user);

            usuarioDto.Roles = await _userManager.GetRolesAsync(user);

            return Ok(usuarioDto);
        }


        [HttpDelete]
        [Route("RemoveAllRoles")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> RemoveAllRoles(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);

            if (user is null)
            {
                return NotFound();
            }
            var roles = await _userManager.GetRolesAsync(user);


            var status = await _userManager.RemoveFromRolesAsync(
                user, roles);

            if (!status.Succeeded)
            {
                return BadRequest(status.Errors);
            }
            var usuarioDto = _mapper.Map<UserResponseDto>(user);

            usuarioDto.Roles = await _userManager.GetRolesAsync(user);

            return Ok(usuarioDto);
        }


        [HttpGet]
        [Route("UsersCountByRole")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> UsersCountByRole()
        {
            var roles = await _roleManager.Roles.ToListAsync();

            var resultado = new List<object>();

            foreach (var rol in roles)
            {
                var usuarios = await _userManager.GetUsersInRoleAsync(rol.Name);
                resultado.Add(new { rol = rol.Name, cantidad = usuarios.Count });
            }
            return Ok(resultado);
        }


        [HttpPut]
        [Route("UpdateUser")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> UpdateUser(string userId, [FromBody] UserUpdateDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Nombres) || string.IsNullOrWhiteSpace(dto.Apellidos))
            {
                return BadRequest("Los datos son obligatorios");
            }
            if (dto.Nombres.Length > 100 || dto.Apellidos.Length > 100)
            {
                return BadRequest("Los datos no pueden superar los 100 caracteres.");
            }

            var user = await _userManager.FindByIdAsync(userId);

            if (user is null)
            {
                return NotFound();
            }

            user.Nombres = dto.Nombres;
            user.Apellidos = dto.Apellidos;

            var status = await _userManager.UpdateAsync(user);

            if (!status.Succeeded)
            {
                return BadRequest(status.Errors);
            }

            var usuarioDto = _mapper.Map<UserResponseDto>(user);

            usuarioDto.Roles = await _userManager.GetRolesAsync(user);

            return Ok(usuarioDto);
        }
        //Estructura 
        //1. Buscar findByIdAsync(userid)
        //2. Validar if (user is null) return NotFound();
        //3. Mapear _mapper.Map<UserResponseDto>(user)
        //4. Completar Roles usuarioDto.Roles = await _userManager.GetRolesAsync(user);
        //5. Devolver return Ok(usuarioDto);
    }
}

