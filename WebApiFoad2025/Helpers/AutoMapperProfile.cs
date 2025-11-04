using AutoMapper;
using WebApiFoad2025.Entities;
using WebApiFoad2025.Models.UserColis;

namespace WebApiFoad2025.Helpers
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            // ✅ Mapping CreateRequest → UserColis
            CreateMap<CreateRequest, UserColis>();

            // ✅ Mapping UpdateRequest → UserColis
            // Ignore les propriétés nulles ou chaînes vides
            CreateMap<UpdateRequest, UserColis>()
                .ForAllMembers(x => x.Condition(
                    (src, dest, prop) =>
                    {
                        // Ignore les valeurs nulles
                        if (prop == null) return false;

                        // Ignore les chaînes vides
                        if (prop is string str && string.IsNullOrEmpty(str))
                            return false;

                        return true; // sinon, appliquer le mapping
                    }
                ));
        }
    }
}
