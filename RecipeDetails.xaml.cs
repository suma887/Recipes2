using Recipes2.Models;

namespace Recipes2;

public partial class RecipeDetails : ContentPage
{
    public RecipeDetails(Recipe recipe)
    {
        InitializeComponent();
        RecipeImage.Source = recipe.ImageUrl;
        TitleLabel.Text = recipe.Title;
        CategoryLabel.Text = $"Category: {recipe.Category}";
        PrepTimeLabel.Text = $"Prep Time: {recipe.PrepTime}";
        IngredientsLabel.Text = recipe.Ingredients;
        InstructionsLabel.Text = recipe.Instructions;
        DescriptionLabel.Text = recipe.Description;
    }

    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}
