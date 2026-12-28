using Models.DTO;

namespace Data_Access_Layer;

public interface IPaymentMethodsData
{
    Task<int?> CheckIfCardExist(PurchaseGameDTO request);
    Task<int?> CreateNewPaymentMethod(int userId, PurchaseGameDTO request);
    Task<List<CardDTO>?> GetUserCardsAsync(int userId);
    Task<bool?> ChangeDefaultCardAsync(int cardId, int currentUserId);
}
