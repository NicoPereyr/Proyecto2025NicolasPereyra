using System;
using System.Collections.Generic;

namespace Proyecto.Aplication.Dtos.Identity.User
{
    public class UserResponseDto
    {
        public Guid Id { get; set; }

        public string UserName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Nombres { get; set; } = string.Empty;

        public string Apellidos { get; set; } = string.Empty;

        public DateTimeOffset? LockoutEnd { get; set; }

        public IList<string> Roles { get; set; } = new List<string>();
    }
}