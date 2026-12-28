using Models.DTO;

namespace Business_Layer;

public interface IPaymentMethodsService
{
    Task<int?> CheckIfCardExist(PurchaseGameDTO request);
    Task<int?> CreateNewPaymentMethod(int userId, PurchaseGameDTO request);
    Task<List<CardDTO>?> GetUserCardsAsync(int userId);
    Task<bool?> ChangeDefaultCardAsync(int cardId, int currentUserId);
}
