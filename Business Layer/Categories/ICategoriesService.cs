using Models.DTO;

namespace Business_Layer;

// This interface defines the contract for the Categories Business Layer.
// CategoriesController depends on this interface instead of `new clsCategories(...)`,
// keeping the controller decoupled from the concrete implementation.
public interface ICategoriesService
{
    Task<List<CategoriesDTO>?> GetCategoriesAsync();
    Task<bool> CheckIfCategorieExist(int id);
}
