// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Rds20140815.Models
{
    public class DescribeAuditStoragePriceResponseBody : TeaModel {
        /// <summary>
        /// <para>The billing eligibility frozen for the hour to which the sample belongs. This field is returned only when a usage sample exists and does not indicate the current activation status.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Billable")]
        [Validation(Required=false)]
        public bool? Billable { get; set; }

        /// <summary>
        /// <para>The billable storage bytes in the latest sample. If AssumedStorageGB is not specified, this value is divided by 2^30 to serve as the estimated capacity. This is not a billing amount.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1073741824</para>
        /// </summary>
        [NameInMap("BillableStorageBytes")]
        [Validation(Required=false)]
        public long? BillableStorageBytes { get; set; }

        /// <summary>
        /// <para>The currency of the catalog price. Valid values: CNY for the Chinese site and USD for the international site. The currency is determined by the site of the calling account and the actual quote, and is not converted based on the browser language.</para>
        /// 
        /// <b>Example:</b>
        /// <para>CNY</para>
        /// </summary>
        [NameInMap("Currency")]
        [Validation(Required=false)]
        public string Currency { get; set; }

        /// <summary>
        /// <para>The ID of the queried instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rm-example</para>
        /// </summary>
        [NameInMap("DBInstanceId")]
        [Validation(Required=false)]
        public string DBInstanceId { get; set; }

        /// <summary>
        /// <para>The estimation duration for this request, in hours. Default value: 24. Valid values: 1 to 8760.</para>
        /// 
        /// <b>Example:</b>
        /// <para>720</para>
        /// </summary>
        [NameInMap("EstimateHours")]
        [Validation(Required=false)]
        public int? EstimateHours { get; set; }

        /// <summary>
        /// <para>The source of the estimated capacity. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>ASSUMED: Uses the AssumedStorageGB value from the request.</description></item>
        /// <item><description>LATEST_SAMPLE: Uses the latest billable usage sample.</description></item>
        /// <item><description>NONE: No estimated capacity is available, and the cost is not returned.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>ASSUMED</para>
        /// </summary>
        [NameInMap("EstimateSource")]
        [Validation(Required=false)]
        public string EstimateSource { get; set; }

        /// <summary>
        /// <para>The linear estimated cost when the capacity remains constant, represented as a decimal string. The value is calculated as EstimatedStorageGB × UnitPrice × EstimateHours, and the currency is specified by Currency. This is not a billed or discounted price. This field is omitted if the price is unavailable or no capacity is available.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0.27</para>
        /// </summary>
        [NameInMap("EstimatedCost")]
        [Validation(Required=false)]
        public string EstimatedCost { get; set; }

        /// <summary>
        /// <para>The capacity used for this estimation, represented as a decimal string, in GB. If EstimateSource is ASSUMED, this is the requested value. If EstimateSource is LATEST_SAMPLE, this is BillableStorageBytes divided by 2^30. This field is omitted if no capacity is available.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1.5</para>
        /// </summary>
        [NameInMap("EstimatedStorageGB")]
        [Validation(Required=false)]
        public string EstimatedStorageGB { get; set; }

        /// <summary>
        /// <para>The end time of the hour to which the usage belongs. The value is a UTC UNIX timestamp in seconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1796914800</para>
        /// </summary>
        [NameInMap("HourEndUtc")]
        [Validation(Required=false)]
        public long? HourEndUtc { get; set; }

        /// <summary>
        /// <para>The start time of the hour to which the usage belongs. The value is a UTC UNIX timestamp in seconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1796911200</para>
        /// </summary>
        [NameInMap("HourStartUtc")]
        [Validation(Required=false)]
        public long? HourStartUtc { get; set; }

        /// <summary>
        /// <para>The price availability status. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>AVAILABLE: The catalog unit price is retrieved.</description></item>
        /// <item><description>UNAVAILABLE: The price is temporarily unavailable. When the value is UNAVAILABLE, the Currency, UnitPrice, PriceUnit, and EstimatedCost fields are omitted, and a zero price is not returned. The retrieved usage fields are still retained.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>AVAILABLE</para>
        /// </summary>
        [NameInMap("PriceStatus")]
        [Validation(Required=false)]
        public string PriceStatus { get; set; }

        /// <summary>
        /// <para>The unit of the catalog unit price. Valid values: CNY/(GB<em>hour) and USD/(GB</em>hour). 1 GB = 2^30 bytes.</para>
        /// 
        /// <b>Example:</b>
        /// <para>CNY/(GB*hour)</para>
        /// </summary>
        [NameInMap("PriceUnit")]
        [Validation(Required=false)]
        public string PriceUnit { get; set; }

        /// <summary>
        /// <para>The region where the instance resides. This region is consistent with the RDS endpoint used for the current request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-beijing</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>00000000-0000-0000-0000-000000000000</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The actual completion time of the sampling. The value is a UTC UNIX timestamp in seconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1796915894</para>
        /// </summary>
        [NameInMap("SampleFinishedAtUtc")]
        [Validation(Required=false)]
        public long? SampleFinishedAtUtc { get; set; }

        /// <summary>
        /// <para>The actual start time of the sampling. The value is a UTC UNIX timestamp in seconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1796915892</para>
        /// </summary>
        [NameInMap("SampleStartedAtUtc")]
        [Validation(Required=false)]
        public long? SampleStartedAtUtc { get; set; }

        /// <summary>
        /// <para>The time when the billing settlement for the hour to which the usage belongs is completed. The value is a UTC UNIX timestamp in seconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1796915903</para>
        /// </summary>
        [NameInMap("SealedAtUtc")]
        [Validation(Required=false)]
        public long? SealedAtUtc { get; set; }

        /// <summary>
        /// <para>The total physical storage bytes of all data files in the latest sample. This field is not returned if no sample is available. This is not a cost value.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1073741824</para>
        /// </summary>
        [NameInMap("StorageBytes")]
        [Validation(Required=false)]
        public long? StorageBytes { get; set; }

        /// <summary>
        /// <para>The catalog unit price for SQL asset storage, represented as a decimal string. For the unit, see PriceUnit. This is not the discounted transaction price.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0.00025</para>
        /// </summary>
        [NameInMap("UnitPrice")]
        [Validation(Required=false)]
        public string UnitPrice { get; set; }

        /// <summary>
        /// <para>The usage sample status. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>PENDING: No sample has been collected. This does not indicate zero usage.</description></item>
        /// <item><description>CURRENT: The latest sample.</description></item>
        /// <item><description>STALE: The latest sample has expired.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>CURRENT</para>
        /// </summary>
        [NameInMap("UsageStatus")]
        [Validation(Required=false)]
        public string UsageStatus { get; set; }

    }

}
