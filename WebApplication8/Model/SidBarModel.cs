using System.ComponentModel.DataAnnotations;

namespace WebApplication8.Model
{
    public class SidBarModel
    {
        public string ? Home { get; set; }

        [Display(ShortName= "About Us")]
        public string ? About { get; set; }
        public string ? Menu { get; set; }
        public string ? Products { get; set; }
        public string ? Contact { get; set; }
        public string ? Orders { get; set; }
         
    }
}
