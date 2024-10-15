using AutoMapper;

using FastFood.Models;
using FastFood.web.ViewModels;

namespace FastFood.web.AutoMapperProfile
{
    public class AutoMappingProfile:Profile
    {
        public AutoMappingProfile()
        {
            CreateMap<Item, ItemViewModel>().ReverseMap();
        }
    }
}
