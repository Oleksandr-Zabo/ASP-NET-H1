using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ASP_NET_H1.Pages
{
    public class Country {
        public string Name { get; set; }
        public string Continent { get; set; }
        public int Population { get; set; }
        public string Capital { get; set; }
        public Country(string name, string continent, int population, string capital)
        {
            Name = name;
            Continent = continent;
            Population = population;
            Capital = capital;
        }

    }
    public class Task5Model : PageModel
    {
        public List<Country> Countries { get; set; }
        public Task5Model()
        {
            Countries = new List<Country>

            {
                new Country("Ukraine", "Europe", 41000000, "Kyiv"),
                new Country("United States", "North America", 331000000, "Washington D.C."),
                new Country("Japan", "Asia", 125000000, "Tokyo"),
                new Country("Germany", "Europe", 83000000, "Berlin"),
                new Country("Brazil", "South America", 213000000, "Brasília"),
                new Country("Australia", "Oceania", 26000000, "Canberra"),
                new Country("Egypt", "Africa", 104000000, "Cairo"),
                new Country("Canada", "North America", 38000000, "Ottawa"),
                new Country("France", "Europe", 67000000, "Paris"),
                new Country("India", "Asia", 1400000000, "New Delhi")
            };
        }
        public void OnGet()
        {
        }
    }
}
