// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ecs20140526.Models
{
    public class DescribeDisksFullStatusRequest : TeaModel {
        [NameInMap("EventTime")]
        [Validation(Required=false)]
        public DescribeDisksFullStatusRequestEventTime EventTime { get; set; }
        public class DescribeDisksFullStatusRequestEventTime : TeaModel {
            /// <summary>
            /// <para>The end time of the event occurrence time to query.</para>
            /// <para>Specify the time in the ISO 8601 standard in the yyyy-MM-ddTHH:mm:ssZ format. The time must be in UTC.
            /// <a href="https://help.aliyun.com/document_detail/25696.html">ISO8601</a></para>
            /// 
            /// <b>Example:</b>
            /// <para>2018-05-08T02:48:52Z</para>
            /// </summary>
            [NameInMap("End")]
            [Validation(Required=false)]
            public string End { get; set; }

            /// <summary>
            /// <para>The start time of the event occurrence time to query.</para>
            /// <para>Specify the time in the ISO 8601 standard in the yyyy-MM-ddTHH:mm:ssZ format. The time must be in UTC.
            /// <a href="https://help.aliyun.com/document_detail/25696.html">ISO8601</a></para>
            /// 
            /// <b>Example:</b>
            /// <para>2018-05-06T02:43:10Z</para>
            /// </summary>
            [NameInMap("Start")]
            [Validation(Required=false)]
            public string Start { get; set; }

        }

        /// <summary>
        /// <para>The ID of the block storage device. Valid values of N: 1 to 100.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;d-bp67acfmxazb4p****&quot;]</para>
        /// </summary>
        [NameInMap("DiskId")]
        [Validation(Required=false)]
        public List<string> DiskId { get; set; }

        /// <summary>
        /// <para>The ID of the event. Valid values of N: 1 to 100.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;e-bp67acfmxazb4p****&quot;]</para>
        /// </summary>
        [NameInMap("EventId")]
        [Validation(Required=false)]
        public List<string> EventId { get; set; }

        /// <summary>
        /// <para>Specifies the event type of the block storage device. Valid values: </para>
        /// <list type="bullet">
        /// <item><description>Degraded: Storage performance of the block storage device is degraded.</description></item>
        /// <item><description>SeverelyDegraded: Storage performance of the block storage device is severely degraded.</description></item>
        /// <item><description>Stalled: Storage performance of the block storage device is severely affected.</description></item>
        /// <item><description>ErrorDetected: The local disk is damaged.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Stalled</para>
        /// </summary>
        [NameInMap("EventType")]
        [Validation(Required=false)]
        public string EventType { get; set; }

        /// <summary>
        /// <para>Specifies the health status of the block storage device. Valid values: </para>
        /// <list type="bullet">
        /// <item><description>Impaired: The disk is temporarily unreadable and unwritable.</description></item>
        /// <item><description>Warning: The service is degraded.</description></item>
        /// <item><description>Initializing: The disk is being initialized.</description></item>
        /// <item><description>InsufficientData: Data is insufficient.</description></item>
        /// <item><description>NotApplicable: Not applicable.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Warning</para>
        /// </summary>
        [NameInMap("HealthStatus")]
        [Validation(Required=false)]
        public string HealthStatus { get; set; }

        [NameInMap("OwnerAccount")]
        [Validation(Required=false)]
        public string OwnerAccount { get; set; }

        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public long? OwnerId { get; set; }

        /// <summary>
        /// <para>The page number of the query result. Valid values: positive integers.</para>
        /// <para>Default value: 1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of entries per page. Valid values: 1 to 100.</para>
        /// <para>Default value: 10.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The region ID of the block storage device. You can call the <a href="https://help.aliyun.com/document_detail/25609.html">DescribeRegions</a> operation to query the most recent region list.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>The ID of the resource group to which the block storage resource belongs. When you use this parameter to filter resources, the number of resources cannot exceed 1,000.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rg-aek2kkmhmhs****</para>
        /// </summary>
        [NameInMap("ResourceGroupId")]
        [Validation(Required=false)]
        public string ResourceGroupId { get; set; }

        [NameInMap("ResourceOwnerAccount")]
        [Validation(Required=false)]
        public string ResourceOwnerAccount { get; set; }

        [NameInMap("ResourceOwnerId")]
        [Validation(Required=false)]
        public long? ResourceOwnerId { get; set; }

        /// <summary>
        /// <para>Specifies the lifecycle status of the block storage device. For more information, see <a href="https://help.aliyun.com/document_detail/25689.html">Disk status table</a>. Valid values: </para>
        /// <list type="bullet">
        /// <item><description>In_use: The disk is in use.</description></item>
        /// <item><description>Available: The disk is unattached.</description></item>
        /// <item><description>Attaching: The disk is being attached.</description></item>
        /// <item><description>Detaching: The disk is being detached.</description></item>
        /// <item><description>Creating: The disk is being created.</description></item>
        /// <item><description>ReIniting: The disk is being initialized.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Available</para>
        /// </summary>
        [NameInMap("Status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <para>The list of tags.</para>
        /// </summary>
        [NameInMap("Tag")]
        [Validation(Required=false)]
        public List<DescribeDisksFullStatusRequestTag> Tag { get; set; }
        public class DescribeDisksFullStatusRequestTag : TeaModel {
            /// <summary>
            /// <para>The tag key bound to the block storage resource. N indicates that you can specify one or more tag keys, and the value of N corresponds to the value of N in the <c>Tag.N.Value</c> parameter to form a key-value pair. Valid values of N: 1 to 20.</para>
            /// <para>When you use a single tag to filter resources, the number of resources under the tag cannot exceed 1,000. When you use multiple tags to filter resources, the number of resources that are bound to all the specified tags cannot exceed 1,000.</para>
            /// 
            /// <b>Example:</b>
            /// <para>TestKey</para>
            /// </summary>
            [NameInMap("Key")]
            [Validation(Required=false)]
            public string Key { get; set; }

            /// <summary>
            /// <para>The tag value bound to the block storage resource. N indicates that you can specify one or more tag values, and the value of N corresponds to the value of N in the <c>Tag.N.Key</c> parameter to form a key-value pair. Valid values of N: 1 to 20.</para>
            /// 
            /// <b>Example:</b>
            /// <para>TestValue</para>
            /// </summary>
            [NameInMap("Value")]
            [Validation(Required=false)]
            public string Value { get; set; }

        }

    }

}
