


namespace Midnight.SOAP.SDK.ResponseObjects.PurchaseOrderOutputs
{
    /// <summary>
    /// Represents a purchase order item receipt warehouse entry in the Midnight SOAP API.
    /// </summary>
    /// <remarks>
    /// This API endpoint returns CSV data (with double-quoted fields) rather than XML, so instances of this class are
    /// populated via <see cref="Utilities.CsvParsing.ParseCsvToList{T}(string)"/> rather than XML deserialization.
    /// </remarks>
    public class PurchaseOrderItemReceiptWarehouse
    {
        /// <summary>Gets or sets the purchase order ID.</summary>
        public int? PurchaseOrderID { get; set; }
        /// <summary>Gets or sets the purchase order number.</summary>
        public string? PurchaseOrderNumber { get; set; }
        /// <summary>Gets or sets the item ID.</summary>
        public int? ItemID { get; set; }
        /// <summary>Gets or sets the item type.</summary>
        public string? ItemType { get; set; }
        /// <summary>Gets or sets the item code.</summary>
        public string? Code { get; set; }
        /// <summary>Gets or sets the item name.</summary>
        public string? Name { get; set; }
        /// <summary>Gets or sets the item description.</summary>
        public string? Description { get; set; }
        /// <summary>Gets or sets the receipt date in.</summary>
        public string? ReceiptDateIn { get; set; }
        /// <summary>Gets or sets the warehouse.</summary>
        public string? Warehouse { get; set; }
        /// <summary>Gets or sets the quantity.</summary>
        public decimal? Quantity { get; set; }
        /// <summary>Gets or sets the item receipt ID.</summary>
        public int? ItemReceiptID { get; set; }
        /// <summary>Gets or sets the purchase order item ID.</summary>
        public int? PurchaseOrderItemID { get; set; }
        /// <summary>Gets or sets the warehouse location ID.</summary>
        public int? WarehouseLocationID { get; set; }
        /// <summary>Gets or sets the warehouse location description.</summary>
        public string? WarehouseLocationDescription { get; set; }
        /// <summary>Gets or sets the item lot ID.</summary>
        public int? ItemLotID { get; set; }
        /// <summary>Gets or sets the item lot number.</summary>
        public string? ItemLotNumber { get; set; }
        /// <summary>Gets or sets the purchase order unit measure code.</summary>
        public string? POUnitMeasureCode { get; set; }
    }
}
