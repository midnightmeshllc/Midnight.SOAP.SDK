using System.Xml.Serialization;

namespace Midnight.SOAP.SDK.RequestObjects.PurchaseOrderInputs
{
    /// <summary>
    /// Represents the request body for listing purchase order item receipt warehouses in the Midnight SOAP API.
    /// </summary>
    [XmlRoot("PurchaseOrderItemReceiptWarehouseList")]
    public class PurchaseOrderItemWarehouseListRequestBody
    {
        /// <summary>Gets or sets the purchase order ID.</summary>
        public required int PurchaseOrderID { get; set; }

        /// <summary>Gets or sets the receipt from date.</summary>
        public string? ReceiptFromDate { get; set; }
        public bool ShouldSerializeReceiptFromDate() => !string.IsNullOrEmpty(ReceiptFromDate);

        /// <summary>Gets or sets the receipt to date.</summary>
        public string? ReceiptToDate { get; set; }
        public bool ShouldSerializeReceiptToDate() => !string.IsNullOrEmpty(ReceiptToDate);

        /// <summary>Gets or sets a value indicating whether to return data directly. For this SDK, always set to true.</summary>
        public bool ReturnData { get; set; }
    }
}
