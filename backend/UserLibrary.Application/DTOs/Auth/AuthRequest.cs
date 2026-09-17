using System;
using System.Collections.Generic;
using System.Text;

namespace UserLibrary.Application.DTOs.Auth
{
    public class AuthRequest
    {
        public string Email { get; set; }
        public string PasswordHash { get; set; }
    }
}
