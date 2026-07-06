using CommonUtils.Shared.Models.Business.BusinessDocuments;
using CommonUtils.Shared.Models.Business.Processes;

namespace CommonUtils.Shared.Models.Business.Delivery;

public class DeliveryInitialOrder : BusinessTask, IWfBusinessEntity
{
    public InitialOrder? InitialOrder { get; set; }
    public DeliveryOperation? DeliveryOperation { get; set; }
}
