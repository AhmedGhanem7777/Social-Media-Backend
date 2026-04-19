using SocialMediaApp.Application.Abstraction.Contracts._Common;
using SocialMediaApp.Application.DTOs._Common;

namespace SocialMediaApp.Application.Services._Common
{
    public class EnumService : IEnumService
    {
        // Generates a list of all defined options for a specific enum type, including their names and values.
        public List<EnumOption<T>> GetEnumOptions<T>() where T : Enum
        {
            // Reflectively extract all values from the enum type
            var values = Enum.GetValues(typeof(T)).Cast<T>();

            // Project each value into a standardized transport DTO
            return values.Select(v => new EnumOption<T>
            {
                Value = v,
                Name = v.ToString()
            }).ToList();
        }
    }
}
