using Recipes2.Models;

namespace Recipes2;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
        RecipeCollectionView.ItemsSource = GetRecipes();
    }

    private List<Recipe> GetRecipes()
    {
        return new List<Recipe>
        {
            new Recipe {
                Title="Pasta", Category="Dinner", PrepTime="40 min",
                Description="Pasta is a versatile and beloved Italian dish made from wheat-based noodles.",
                Ingredients="Pata, Olive oil, Garlic, Salt, Tamatoe paste, Black pepper, Red chilli flakes, Cheese",
                Instructions="Cook the pasta, Prepare the sauce, Combine pasta and sauce.",
                ImageUrl="https://images.unsplash.com/photo-1621996346565-e3dbc646d9a9?q=80&w=2080&auto=format&fit=crop&ixlib=rb-4.1.0&ixid=M3wxMjA3fDB8MHxwaG90by1wYWdlfHx8fGVufDB8fHx8fA%3D%3D"
            },
            new Recipe {
                Title="French Fries", Category="Snacks", PrepTime="30 min",
                Description="French fries are golden, crispy strips of potato, deep-fried or baked until perfectly crunchy on the outside and soft on the inside.",
                Ingredients="Patatoes, oil, Salt",
                Instructions="Prepare the potatoes, Dry the potatoes, Fry the potatoes, Add seasonings.",
                ImageUrl="https://images.unsplash.com/photo-1518013431117-eb1465fa5752?q=80&w=1170&auto=format&fit=crop&ixlib=rb-4.1.0&ixid=M3wxMjA3fDB8MHxwaG90by1wYWdlfHx8fGVufDB8fHx8fA%3D%3D"
            },
            new Recipe {
                Title="Cold Coffee", Category="Drink", PrepTime="10 min",
                Description="Cold coffee is a chilled, creamy coffee beverage typically made with coffee, milk, and sugar, often served over ice.",
                Ingredients="Coffee, Milk, Sugar, Ice cubes, Any toppings",
                Instructions="Prepare coffee, Blend, Serve.",
                ImageUrl="https://plus.unsplash.com/premium_photo-1723759448747-1d174225e61f?q=80&w=1170&auto=format&fit=crop&ixlib=rb-4.1.0&ixid=M3wxMjA3fDB8MHxwaG90by1wYWdlfHx8fGVufDB8fHx8fA%3D%3D"
            },
            new Recipe {
                Title="Pizza", Category="Snacks", PrepTime="30 min",
                Description="Pizza is a popular Italian dish consisting of a round, flat base of dough topped with tomato sauce, cheese, and various toppings.",
                Ingredients="Flour, Salt, Water, Oil, Sugar, Pizza sauce, Red chilli flakes, Oregano, Cheese",
                Instructions="Prepare the Dough, Prepare the Sauce, Assemble the Pizza, Bake",
                ImageUrl="https://images.unsplash.com/photo-1513104890138-7c749659a591?fm=jpg&q=60&w=3000&ixlib=rb-4.1.0&ixid=M3wxMjA3fDB8MHxwaG90by1wYWdlfHx8fGVufDB8fHx8fA%3D%3D"
            },
            
        };
    }

    private async void OnRecipeSelected(object sender, SelectionChangedEventArgs e)
    {
        var selectedRecipe = e.CurrentSelection.FirstOrDefault() as Recipe;
        if (selectedRecipe != null)
        {
            await Navigation.PushAsync(new RecipeDetails(selectedRecipe));
        }
    }
}
