using CommonUtils.Shared.Models.Business.Cooking;
using CommonUtils.Shared.Models.Business.Processes;

namespace CommonUtils.Shared.Models.Business.Delivery;

public class DeliveryInitialOrderIngredient : BusinessTask, IWfBusinessEntity
{
    public InitialOrderIngredient? InitialOrderIngredient { get; set; }
    public DeliveryOperation? DeliveryOperation { get; set; }
}
