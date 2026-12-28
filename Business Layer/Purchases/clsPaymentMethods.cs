using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Data_Access_Layer;
using Microsoft.Extensions.Configuration;
using Models.DTO;

namespace Business_Layer;

public class clsPaymentMethods : IPaymentMethodsService
{
    private readonly IPaymentMethodsData _paymentMethodsData;

    public clsPaymentMethods(IPaymentMethodsData paymentMethodsData)
    {
        _paymentMethodsData = paymentMethodsData;
    }

    public async Task<int?> CheckIfCardExist(PurchaseGameDTO request)
    {
        return await _paymentMethodsData.CheckIfCardExist(request);
    }

    public async Task<int?> CreateNewPaymentMethod(
    int userId,
    PurchaseGameDTO request)
    {
        var data = await _paymentMethodsData.CreateNewPaymentMethod(userId, request);
        if (data == null)
            throw new ArgumentException("Card is not created is the data base");
        return data;
    }

    public async Task<List<CardDTO>?> GetUserCardsAsync(int userId)
    {
        return await _paymentMethodsData.GetUserCardsAsync(userId);
    }
    public async Task<bool?> ChangeDefaultCardAsync(int cardId, int currentUserId)
    {
        return await _paymentMethodsData.ChangeDefaultCardAsync(cardId, currentUserId);
    }
}
