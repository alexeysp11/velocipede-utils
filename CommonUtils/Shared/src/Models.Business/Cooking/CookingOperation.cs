using CommonUtils.Shared.Models.Business.BusinessDocuments;
using CommonUtils.Shared.Models.Business.Products;
using CommonUtils.Shared.Models.Business.Processes;

namespace CommonUtils.Shared.Models.Business.Cooking;

/// <summary>
/// Cooking operation.
/// </summary>
public class CookingOperation : BusinessTask, IWfBusinessEntity
{
    /// <summary>
    /// Initial orders.
    /// </summary>
    [Obsolete("It's better to use InitialOrderCooking object")]
    public required ICollection<InitialOrder> InitialOrders { get; set; }

    /// <summary>
    /// 
    /// </summary>
    [Obsolete("It's better to use InitialOrderProductCooking object")]
    public required ICollection<InitialOrderProduct> InitialOrderProducts { get; set; }

    /// <summary>
    /// 
    /// </summary>
    [Obsolete("It's better to use InitialOrderIngredientCooking object")]
    public required ICollection<InitialOrderIngredient> InitialOrderIngredients { get; set; }
}