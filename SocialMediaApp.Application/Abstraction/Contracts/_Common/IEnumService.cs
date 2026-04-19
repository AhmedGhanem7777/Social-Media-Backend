using SocialMediaApp.Application.DTOs._Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace SocialMediaApp.Application.Abstraction.Contracts._Common
{
    public interface IEnumService
    {
        List<EnumOption<T>> GetEnumOptions<T>() where T : Enum;
    }
}
