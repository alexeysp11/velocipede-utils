using CommonUtils.Shared.Models.Business.Processes;
using CommonUtils.Shared.Models.Business.Products;

namespace CommonUtils.Shared.Models.Business.Delivery;

public class DeliveryInitialOrderProduct : BusinessTask, IWfBusinessEntity
{
    public InitialOrderProduct? InitialOrderProduct { get; set; }
    public DeliveryOperation? DeliveryOperation { get; set; }
}
