using Models.DTO;

namespace Data_Access_Layer;

// This interface defines the contract for Categories data access.
// The Business Layer depends on this interface instead of the concrete
// CategoriesData class, which lets us swap in a fake/mock during unit tests.
public interface ICategoriesData
{
    Task<List<CategoriesDTO>?> GetCategoriesAsync();
    Task<bool> CheckIfCategorieExist(int id);
}
