using System.ComponentModel.DataAnnotations;

using static RecipeVault.Common.ValidationConstants;

namespace RecipeVault.ViewModels.Recipe
{
    // What a signed-in user posts when leaving a review.
    // The author's name and id come from the logged-in user, not from the form.
    public class ReviewFormViewModel
    {
        public int RecipeId { get; set; }

        [Range(ReviewRatingMin, ReviewRatingMax)]
        public int Rating { get; set; } = 5;

        [MaxLength(ReviewCommentMaxLength)]
        public string? Comment { get; set; }
    }
}
