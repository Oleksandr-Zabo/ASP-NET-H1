using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ASP_NET_H1.Pages
{
    public class Restaurant
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public int Rates { get; set; }
        public string Cuisine { get; set; }
        public string Location { get; set; }

        public Restaurant(string name, string description, int rates, string cuisine, string location)
        {
            Name = name;
            Description = description;
            Rates = rates;
            Cuisine = cuisine;
            Location = location;
        }
    }

    public class Task4Model : PageModel
    {
        public List<Restaurant> Restaurants { get; set; }

        public void OnGet()
        {
            Restaurants = new List<Restaurant>
            {
                new Restaurant("Italian Villa", "Authentic Italian cuisine with homemade pasta", 5, "Italian", "Downtown"),
                new Restaurant("Sushi Master", "Fresh sushi and Japanese specialties", 4, "Japanese", "City Center"),
                new Restaurant("Green Garden", "Organic vegetarian and vegan dishes", 4, "Vegetarian", "Park Avenue"),
                new Restaurant("BBQ House", "Traditional BBQ and grilled meats", 3, "American", "Main Street"),
                new Restaurant("French Bistro", "Classic French cuisine and fine wines", 5, "French", "Old Town")
            };
        }
    }
}