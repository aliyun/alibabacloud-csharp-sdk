// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.BssOpenApi20230930.Models
{
    public class ListSplitSummaryResponseBody : TeaModel {
        /// <summary>
        /// <para>The array of split bill summary records returned in the current request. This array may be empty if no matching records are found.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[]</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public List<ListSplitSummaryResponseBodyData> Data { get; set; }
        public class ListSplitSummaryResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The amount after coupon deduction. This value equals AmountAfterPromotionDeduction minus CouponAmount.</para>
            /// 
            /// <b>Example:</b>
            /// <para>85</para>
            /// </summary>
            [NameInMap("AmountAfterCouponDeduction")]
            [Validation(Required=false)]
            public string AmountAfterCouponDeduction { get; set; }

            /// <summary>
            /// <para>The amount after discount. This is the amount after official website discounts and contract discounts are applied, but before coupons are deducted. If the savings plan deduction data is complete, this value equals ListPrice minus SavingPlanDeductListPrice minus PromotionAmount. If the savings plan deduction list price is unavailable, this value equals ListPrice minus PromotionAmount.</para>
            /// 
            /// <b>Example:</b>
            /// <para>90</para>
            /// </summary>
            [NameInMap("AmountAfterPromotionDeduction")]
            [Validation(Required=false)]
            public string AmountAfterPromotionDeduction { get; set; }

            /// <summary>
            /// <para>The amount after savings plan deduction. This value equals ListPrice minus SavingPlanDeductListPrice. This field may be empty if no savings plan deduction data is available.</para>
            /// 
            /// <b>Example:</b>
            /// <para>100</para>
            /// </summary>
            [NameInMap("AmountAfterSavingPlanDeduction")]
            [Validation(Required=false)]
            public string AmountAfterSavingPlanDeduction { get; set; }

            /// <summary>
            /// <para>The billing date. This is the date when the cloud service was consumed, in the yyyy-MM-dd format. This field has a value only when the data is aggregated by day.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-09-01</para>
            /// </summary>
            [NameInMap("BillingDate")]
            [Validation(Required=false)]
            public string BillingDate { get; set; }

            /// <summary>
            /// <para>The billing item code. This is the billing item to which the cloud resource expense belongs. Whether this field has a value depends on the split bill record and summary data.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example_billing_item</para>
            /// </summary>
            [NameInMap("BillingItemCode")]
            [Validation(Required=false)]
            public string BillingItemCode { get; set; }

            /// <summary>
            /// <para>The billing item name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Sample billing item</para>
            /// </summary>
            [NameInMap("BillingItemName")]
            [Validation(Required=false)]
            public string BillingItemName { get; set; }

            /// <summary>
            /// <para>The billing month. This is the month to which the expense belongs, in the yyyy-MM format.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-09</para>
            /// </summary>
            [NameInMap("BillingMonth")]
            [Validation(Required=false)]
            public string BillingMonth { get; set; }

            /// <summary>
            /// <para>The usage. This is the total usage that is billed. You must interpret this value in the context of the product, billing item, and unit. Do not directly add usage values if the units or billing rules differ.</para>
            /// 
            /// <b>Example:</b>
            /// <para>100</para>
            /// </summary>
            [NameInMap("BillingQuantity")]
            [Validation(Required=false)]
            public string BillingQuantity { get; set; }

            /// <summary>
            /// <para>The usage unit. This is used in conjunction with BillingQuantity.</para>
            /// 
            /// <b>Example:</b>
            /// <para>GB</para>
            /// </summary>
            [NameInMap("BillingQuantityUnit")]
            [Validation(Required=false)]
            public string BillingQuantityUnit { get; set; }

            /// <summary>
            /// <para>The usage duration. This is the total duration of purchasing or using the cloud service. This field is used when the corresponding Billable methods include a duration component.</para>
            /// 
            /// <b>Example:</b>
            /// <para>24</para>
            /// </summary>
            [NameInMap("ChargeDuration")]
            [Validation(Required=false)]
            public string ChargeDuration { get; set; }

            /// <summary>
            /// <para>The duration unit. This is used in conjunction with ChargeDuration.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Hours</para>
            /// </summary>
            [NameInMap("ChargeDurationUnit")]
            [Validation(Required=false)]
            public string ChargeDurationUnit { get; set; }

            /// <summary>
            /// <para>The display name of the billing method. The value is returned based on the language of the request, such as Subscription or Pay-as-you-go. To filter records, use Subscription or PayAsYouGo.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Pay-as-you-go</para>
            /// </summary>
            [NameInMap("ChargeType")]
            [Validation(Required=false)]
            public string ChargeType { get; set; }

            /// <summary>
            /// <para>The commodity code. This is the unique identifier of a specific commodity under a cloud service.</para>
            /// 
            /// <b>Example:</b>
            /// <para>oss</para>
            /// </summary>
            [NameInMap("CommodityCode")]
            [Validation(Required=false)]
            public string CommodityCode { get; set; }

            /// <summary>
            /// <para>The commodity name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Sample commodity</para>
            /// </summary>
            [NameInMap("CommodityName")]
            [Validation(Required=false)]
            public string CommodityName { get; set; }

            /// <summary>
            /// <para>The display name of the transaction type. This identifies the transaction associated with the bill, such as new purchase, renewal, upgrade, downgrade, unsubscription, pay-as-you-go, or adjustment. Do not use the display name as the filter code for ConsumeType.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Pay-as-you-go</para>
            /// </summary>
            [NameInMap("ConsumeType")]
            [Validation(Required=false)]
            public string ConsumeType { get; set; }

            /// <summary>
            /// <para>The cost category. This indicates the cost category and category value to which the record belongs. The value is returned as a string and can be empty. The specific content is subject to the bill record.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;business&quot;:&quot;commerce&quot;}</para>
            /// </summary>
            [NameInMap("CostCategories")]
            [Validation(Required=false)]
            public string CostCategories { get; set; }

            /// <summary>
            /// <para>The coupon deduction amount. This amount cannot be used for invoicing.</para>
            /// 
            /// <b>Example:</b>
            /// <para>5</para>
            /// </summary>
            [NameInMap("CouponAmount")]
            [Validation(Required=false)]
            public string CouponAmount { get; set; }

            /// <summary>
            /// <para>The currency of the amounts and prices.</para>
            /// 
            /// <b>Example:</b>
            /// <para>CNY</para>
            /// </summary>
            [NameInMap("Currency")]
            [Validation(Required=false)]
            public string Currency { get; set; }

            /// <summary>
            /// <para>The financial unit name. A financial unit is used to group or classify expenses and must be maintained by the user.</para>
            /// 
            /// <b>Example:</b>
            /// <para>engineering</para>
            /// </summary>
            [NameInMap("FinanceUnitName")]
            [Validation(Required=false)]
            public string FinanceUnitName { get; set; }

            /// <summary>
            /// <para>The identifier of the summary record. This is used as an opaque string and can be empty. This identifier may change when summary dimensions such as resource groups and tags change.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example-split-summary-key</para>
            /// </summary>
            [NameInMap("HashKey")]
            [Validation(Required=false)]
            public string HashKey { get; set; }

            /// <summary>
            /// <para>The instance ID at the billing granularity. This is the dimension used for cost statistics and aggregation when the cloud service generates bills. This ID may differ from the resource ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>oss-cn-hangzhou-example</para>
            /// </summary>
            [NameInMap("InstanceId")]
            [Validation(Required=false)]
            public string InstanceId { get; set; }

            /// <summary>
            /// <para>The resource name. This is the custom name assigned to the cloud resource by the user. Whether this field has a value depends on whether the product and resource information can be obtained.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example-resource</para>
            /// </summary>
            [NameInMap("InstanceName")]
            [Validation(Required=false)]
            public string InstanceName { get; set; }

            /// <summary>
            /// <para>The instance specifications. This describes the specifications of the resource or billing item associated with the current record.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example.spec</para>
            /// </summary>
            [NameInMap("InstanceSpec")]
            [Validation(Required=false)]
            public string InstanceSpec { get; set; }

            /// <summary>
            /// <para>The public IP address. This field is returned only if the product supports it and the relevant resource information can be obtained.</para>
            /// 
            /// <b>Example:</b>
            /// <para>192.0.2.10</para>
            /// </summary>
            [NameInMap("InternetIp")]
            [Validation(Required=false)]
            public string InternetIp { get; set; }

            /// <summary>
            /// <para>The private IP address. This field is returned only if the product supports it and the relevant resource information can be obtained.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10.0.0.10</para>
            /// </summary>
            [NameInMap("IntranetIp")]
            [Validation(Required=false)]
            public string IntranetIp { get; set; }

            /// <summary>
            /// <para>The display name of the line item type. This identifies the nature of the expense on the bill, such as subscription upfront fee, subscription unsubscription fee, pay-as-you-go fee, adjustment fee, or rounding fee. Do not use the display name as the filter code for LineItemType.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Pay-as-you-go fee</para>
            /// </summary>
            [NameInMap("LineItemType")]
            [Validation(Required=false)]
            public string LineItemType { get; set; }

            /// <summary>
            /// <para>The total list price. This is the total list price of the selected configuration.</para>
            /// 
            /// <b>Example:</b>
            /// <para>100</para>
            /// </summary>
            [NameInMap("ListPrice")]
            [Validation(Required=false)]
            public string ListPrice { get; set; }

            /// <summary>
            /// <para>The price unit. This is used in conjunction with ListUnitPrice.</para>
            /// 
            /// <b>Example:</b>
            /// <para>CNY/GB</para>
            /// </summary>
            [NameInMap("ListPriceUnit")]
            [Validation(Required=false)]
            public string ListPriceUnit { get; set; }

            /// <summary>
            /// <para>The list unit price on the official website. Whether this field has a value depends on the split bill and summary data. Do not multiply the total usage by a single unit price to recalculate all bills.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("ListUnitPrice")]
            [Validation(Required=false)]
            public string ListUnitPrice { get; set; }

            /// <summary>
            /// <para>The product code. This is the unique identifier of a specific cloud service on Alibaba Cloud.</para>
            /// 
            /// <b>Example:</b>
            /// <para>oss</para>
            /// </summary>
            [NameInMap("ProductCode")]
            [Validation(Required=false)]
            public string ProductCode { get; set; }

            /// <summary>
            /// <para>The product name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Object Storage Service</para>
            /// </summary>
            [NameInMap("ProductName")]
            [Validation(Required=false)]
            public string ProductName { get; set; }

            /// <summary>
            /// <para>The discount amount. This is the total discount applied to the bill, including official website discounts and contract discounts.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("PromotionAmount")]
            [Validation(Required=false)]
            public string PromotionAmount { get; set; }

            /// <summary>
            /// <para>The purchase configuration for billable items, which describes the configurations related to the billable item.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Sample configuration</para>
            /// </summary>
            [NameInMap("PurchaseConfiguration")]
            [Validation(Required=false)]
            public string PurchaseConfiguration { get; set; }

            /// <summary>
            /// <para>The region code. This is the code of the logical region where the cloud resource is located.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-hangzhou</para>
            /// </summary>
            [NameInMap("RegionCode")]
            [Validation(Required=false)]
            public string RegionCode { get; set; }

            /// <summary>
            /// <para>The region name. This indicates the region selected when the order was placed.</para>
            /// 
            /// <b>Example:</b>
            /// <para>China (Hangzhou)</para>
            /// </summary>
            [NameInMap("RegionName")]
            [Validation(Required=false)]
            public string RegionName { get; set; }

            /// <summary>
            /// <para>The payable amount, including tax. This is the actual amount the user must pay after all discounts, savings plan deductions, and coupons are applied. If all amount fields are populated, this value equals ListPrice minus SavingPlanDeductListPrice minus PromotionAmount minus CouponAmount. Use this field to verify expenses. If other amount fields are missing, do not treat null values as zeros to calculate the payable amount.</para>
            /// 
            /// <b>Example:</b>
            /// <para>85</para>
            /// </summary>
            [NameInMap("RequireAmount")]
            [Validation(Required=false)]
            public string RequireAmount { get; set; }

            /// <summary>
            /// <para>The resource group. This is the group to which the cloud resource belongs, as configured in the Resource Management console.</para>
            /// 
            /// <b>Example:</b>
            /// <para>production</para>
            /// </summary>
            [NameInMap("ResourceGroup")]
            [Validation(Required=false)]
            public string ResourceGroup { get; set; }

            /// <summary>
            /// <para>The resource ID. This is the identifier used to uniquely identify a resource in a cloud service.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example-bucket</para>
            /// </summary>
            [NameInMap("ResourceId")]
            [Validation(Required=false)]
            public string ResourceId { get; set; }

            /// <summary>
            /// <para>The ID of the resource ownership account. This is the ID of the account that actually uses the resource, which may differ from the purchasing account.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1234567890123456</para>
            /// </summary>
            [NameInMap("ResourceOwnerAccountId")]
            [Validation(Required=false)]
            public string ResourceOwnerAccountId { get; set; }

            /// <summary>
            /// <para>The name of the resource ownership account.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="mailto:owner@example.com">owner@example.com</a></para>
            /// </summary>
            [NameInMap("ResourceOwnerAccountName")]
            [Validation(Required=false)]
            public string ResourceOwnerAccountName { get; set; }

            /// <summary>
            /// <para>The ID of the purchasing account. This is the ID of the account that purchased the resource.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1234567890123456</para>
            /// </summary>
            [NameInMap("ResourcePurchaseAccountId")]
            [Validation(Required=false)]
            public string ResourcePurchaseAccountId { get; set; }

            /// <summary>
            /// <para>The name of the purchasing account.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="mailto:buyer@example.com">buyer@example.com</a></para>
            /// </summary>
            [NameInMap("ResourcePurchaseAccountName")]
            [Validation(Required=false)]
            public string ResourcePurchaseAccountName { get; set; }

            /// <summary>
            /// <para>The resource tag. This is the custom tag added to the Alibaba Cloud resource. The value is returned as a string and can be empty.</para>
            /// 
            /// <b>Example:</b>
            /// <para>env prod</para>
            /// </summary>
            [NameInMap("ResourceTag")]
            [Validation(Required=false)]
            public string ResourceTag { get; set; }

            /// <summary>
            /// <para>The savings plan deduction amount. This is the committed spend consumed by the savings plan itself. This field has a different meaning from SavingPlanDeductListPrice. The two fields are not interchangeable, and this amount must not be deducted from the payable amount again.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("SavingPlanDeductAmount")]
            [Validation(Required=false)]
            public string SavingPlanDeductAmount { get; set; }

            /// <summary>
            /// <para>The total list price deducted by the savings plan. This is the total list price of the pay-as-you-go cloud resources that are offset by the savings plan.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("SavingPlanDeductListPrice")]
            [Validation(Required=false)]
            public string SavingPlanDeductListPrice { get; set; }

            /// <summary>
            /// <para>The service entity. This is the name of the company that provides the product or service. Alibaba Cloud offers a wide range of products, and some products may be provided by different companies.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Sample service entity</para>
            /// </summary>
            [NameInMap("ServiceEntity")]
            [Validation(Required=false)]
            public string ServiceEntity { get; set; }

            /// <summary>
            /// <para>The split item ID. This is the code that corresponds to the specific split granularity of the bill. For example, if OSS is split by bucket, this is the bucket code. This field may be empty for records that are not split.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example-bucket</para>
            /// </summary>
            [NameInMap("SplitItemId")]
            [Validation(Required=false)]
            public string SplitItemId { get; set; }

            /// <summary>
            /// <para>The split item name. This is the name that corresponds to the specific split granularity of the bill.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example-bucket</para>
            /// </summary>
            [NameInMap("SplitItemName")]
            [Validation(Required=false)]
            public string SplitItemName { get; set; }

            /// <summary>
            /// <para>The zone. A display name may be returned.</para>
            /// 
            /// <b>Example:</b>
            /// <para>China (Hangzhou) Zone I</para>
            /// </summary>
            [NameInMap("Zone")]
            [Validation(Required=false)]
            public string Zone { get; set; }

        }

        /// <summary>
        /// <para>The maximum number of records per page for the current query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The token used to query the next page. If the token is not empty, pass it as the NextToken parameter in the next request. If the token is empty or not returned, no more pages are available. Continue querying as long as the token is not empty, even if the number of returned records is less than MaxResults or the current page is empty.</para>
        /// 
        /// <b>Example:</b>
        /// <para>opaque-token-example</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The unique identifier of the request, which is used to locate the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>00000000-0000-4000-8000-000000000001</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
