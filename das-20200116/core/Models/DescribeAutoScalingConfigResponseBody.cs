// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.DAS20200116.Models
{
    public class DescribeAutoScalingConfigResponseBody : TeaModel {
        /// <summary>
        /// <para>The returned status code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The elastic scaling feature configuration of the instance.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public DescribeAutoScalingConfigResponseBodyData Data { get; set; }
        public class DescribeAutoScalingConfigResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The elastic scaling feature configuration for instance bandwidth.</para>
            /// </summary>
            [NameInMap("Bandwidth")]
            [Validation(Required=false)]
            public DescribeAutoScalingConfigResponseBodyDataBandwidth Bandwidth { get; set; }
            public class DescribeAutoScalingConfigResponseBodyDataBandwidth : TeaModel {
                /// <summary>
                /// <para>The threshold of the average bandwidth usage that triggers automatic bandwidth downgrade. Unit: %.</para>
                /// 
                /// <b>Example:</b>
                /// <para>30</para>
                /// </summary>
                [NameInMap("BandwidthUsageLowerThreshold")]
                [Validation(Required=false)]
                public int? BandwidthUsageLowerThreshold { get; set; }

                /// <summary>
                /// <para>The threshold of the average bandwidth usage that triggers automatic bandwidth upgrade. Unit: %.</para>
                /// 
                /// <b>Example:</b>
                /// <para>70</para>
                /// </summary>
                [NameInMap("BandwidthUsageUpperThreshold")]
                [Validation(Required=false)]
                public int? BandwidthUsageUpperThreshold { get; set; }

                /// <summary>
                /// <para>Indicates whether automatic bandwidth downgrade is enabled. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>true</b>: Yes.</description></item>
                /// <item><description><b>false</b>: No.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("Downgrade")]
                [Validation(Required=false)]
                public bool? Downgrade { get; set; }

                /// <summary>
                /// <para>The observation window for automatic bandwidth upgrade. The return value consists of a numeric value and a time unit suffix. The time unit suffixes are described as follows:</para>
                /// <list type="bullet">
                /// <item><description><b>s</b>: seconds.</description></item>
                /// <item><description><b>m</b>: minutes.</description></item>
                /// <item><description><b>h</b>: hours.</description></item>
                /// <item><description><b>d</b>: days.</description></item>
                /// </list>
                /// <remarks>
                /// <para>For example, <b>5m</b> indicates 5 minutes.</para>
                /// </remarks>
                /// 
                /// <b>Example:</b>
                /// <para>5m</para>
                /// </summary>
                [NameInMap("ObservationWindowSize")]
                [Validation(Required=false)]
                public string ObservationWindowSize { get; set; }

                /// <summary>
                /// <para>Indicates whether automatic bandwidth upgrade is enabled. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>true</b>: Yes.</description></item>
                /// <item><description><b>false</b>: No.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("Upgrade")]
                [Validation(Required=false)]
                public bool? Upgrade { get; set; }

            }

            /// <summary>
            /// <para>The elastic scaling feature configuration for local resources of the instance.</para>
            /// </summary>
            [NameInMap("Resource")]
            [Validation(Required=false)]
            public DescribeAutoScalingConfigResponseBodyDataResource Resource { get; set; }
            public class DescribeAutoScalingConfigResponseBodyDataResource : TeaModel {
                /// <summary>
                /// <para>The CPU scaling increment.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2</para>
                /// </summary>
                [NameInMap("CpuStep")]
                [Validation(Required=false)]
                public int? CpuStep { get; set; }

                /// <summary>
                /// <para>The threshold of the average CPU utilization that triggers automatic scale-up for local resources. Unit: %.</para>
                /// 
                /// <b>Example:</b>
                /// <para>70</para>
                /// </summary>
                [NameInMap("CpuUsageUpperThreshold")]
                [Validation(Required=false)]
                public int? CpuUsageUpperThreshold { get; set; }

                /// <summary>
                /// <para>The observation window for scale-down. The return value consists of a numeric value and a time unit suffix. The time unit suffixes are described as follows:</para>
                /// <list type="bullet">
                /// <item><description><b>s</b>: seconds.</description></item>
                /// <item><description><b>m</b>: minutes.</description></item>
                /// <item><description><b>h</b>: hours.</description></item>
                /// <item><description><b>d</b>: days.</description></item>
                /// </list>
                /// <remarks>
                /// <para>For example, <b>5m</b> indicates 5 minutes.</para>
                /// </remarks>
                /// 
                /// <b>Example:</b>
                /// <para>5m</para>
                /// </summary>
                [NameInMap("DowngradeObservationWindowSize")]
                [Validation(Required=false)]
                public string DowngradeObservationWindowSize { get; set; }

                /// <summary>
                /// <para>Indicates whether elastic scaling for local resources is enabled. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>true</b>: Yes.</description></item>
                /// <item><description><b>false</b>: No.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("Enable")]
                [Validation(Required=false)]
                public bool? Enable { get; set; }

                /// <summary>
                /// <para>The observation window for scale-up. The return value consists of a numeric value and a time unit suffix. The time unit suffixes are described as follows:</para>
                /// <list type="bullet">
                /// <item><description><b>s</b>: seconds.</description></item>
                /// <item><description><b>m</b>: minutes.</description></item>
                /// <item><description><b>h</b>: hours.</description></item>
                /// <item><description><b>d</b>: days.</description></item>
                /// </list>
                /// <remarks>
                /// <para>For example, <b>5m</b> indicates 5 minutes.</para>
                /// </remarks>
                /// 
                /// <b>Example:</b>
                /// <para>5m</para>
                /// </summary>
                [NameInMap("UpgradeObservationWindowSize")]
                [Validation(Required=false)]
                public string UpgradeObservationWindowSize { get; set; }

            }

            /// <summary>
            /// <para>The elastic scaling feature configuration for instance shards.</para>
            /// </summary>
            [NameInMap("Shard")]
            [Validation(Required=false)]
            public DescribeAutoScalingConfigResponseBodyDataShard Shard { get; set; }
            public class DescribeAutoScalingConfigResponseBodyDataShard : TeaModel {
                /// <summary>
                /// <para>Indicates whether automatic shard removal is enabled. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>true</b>: Yes.</description></item>
                /// <item><description><b>false</b>: No.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("Downgrade")]
                [Validation(Required=false)]
                public bool? Downgrade { get; set; }

                /// <summary>
                /// <para>The observation window for automatic shard removal. The return value consists of a numeric value and a time unit suffix. The time unit suffixes are described as follows:</para>
                /// <list type="bullet">
                /// <item><description><b>s</b>: seconds.</description></item>
                /// <item><description><b>m</b>: minutes.</description></item>
                /// <item><description><b>h</b>: hours.</description></item>
                /// <item><description><b>d</b>: days.</description></item>
                /// </list>
                /// <remarks>
                /// <para>For example, <b>1d</b> indicates 1 day.</para>
                /// </remarks>
                /// 
                /// <b>Example:</b>
                /// <para>1d</para>
                /// </summary>
                [NameInMap("DowngradeObservationWindowSize")]
                [Validation(Required=false)]
                public string DowngradeObservationWindowSize { get; set; }

                /// <summary>
                /// <para>The maximum total number of shards for the instance.</para>
                /// 
                /// <b>Example:</b>
                /// <para>16</para>
                /// </summary>
                [NameInMap("MaxShards")]
                [Validation(Required=false)]
                public int? MaxShards { get; set; }

                /// <summary>
                /// <para>The threshold of the average memory utilization that triggers automatic shard removal. Unit: %.</para>
                /// 
                /// <b>Example:</b>
                /// <para>30</para>
                /// </summary>
                [NameInMap("MemUsageLowerThreshold")]
                [Validation(Required=false)]
                public int? MemUsageLowerThreshold { get; set; }

                /// <summary>
                /// <para>The threshold of the average memory utilization that triggers automatic shard addition. Unit: %.</para>
                /// 
                /// <b>Example:</b>
                /// <para>70</para>
                /// </summary>
                [NameInMap("MemUsageUpperThreshold")]
                [Validation(Required=false)]
                public int? MemUsageUpperThreshold { get; set; }

                /// <summary>
                /// <para>The minimum total number of shards for the instance.</para>
                /// 
                /// <b>Example:</b>
                /// <para>4</para>
                /// </summary>
                [NameInMap("MinShards")]
                [Validation(Required=false)]
                public int? MinShards { get; set; }

                /// <summary>
                /// <para>Indicates whether automatic shard addition is enabled. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>true</b>: Yes.</description></item>
                /// <item><description><b>false</b>: No.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("Upgrade")]
                [Validation(Required=false)]
                public bool? Upgrade { get; set; }

                /// <summary>
                /// <para>The observation window for automatic shard addition. The return value consists of a numeric value and a time unit suffix. The time unit suffixes are described as follows:</para>
                /// <list type="bullet">
                /// <item><description><b>s</b>: seconds.</description></item>
                /// <item><description><b>m</b>: minutes.</description></item>
                /// <item><description><b>h</b>: hours.</description></item>
                /// <item><description><b>d</b>: days.</description></item>
                /// </list>
                /// <remarks>
                /// <para>For example, <b>5m</b> indicates 5 minutes.</para>
                /// </remarks>
                /// 
                /// <b>Example:</b>
                /// <para>5m</para>
                /// </summary>
                [NameInMap("UpgradeObservationWindowSize")]
                [Validation(Required=false)]
                public string UpgradeObservationWindowSize { get; set; }

            }

            /// <summary>
            /// <para>The elastic scaling feature configuration for instance specifications.</para>
            /// </summary>
            [NameInMap("Spec")]
            [Validation(Required=false)]
            public DescribeAutoScalingConfigResponseBodyDataSpec Spec { get; set; }
            public class DescribeAutoScalingConfigResponseBodyDataSpec : TeaModel {
                /// <summary>
                /// <para>The cool-down period. The return value consists of a numeric value and a time unit suffix. The time unit suffixes are described as follows:</para>
                /// <list type="bullet">
                /// <item><description><b>s</b>: seconds.</description></item>
                /// <item><description><b>m</b>: minutes.</description></item>
                /// <item><description><b>h</b>: hours.</description></item>
                /// <item><description><b>d</b>: days.</description></item>
                /// </list>
                /// <remarks>
                /// <para>For example, <b>5m</b> indicates 5 minutes.</para>
                /// </remarks>
                /// 
                /// <b>Example:</b>
                /// <para>5m</para>
                /// </summary>
                [NameInMap("CoolDownTime")]
                [Validation(Required=false)]
                public string CoolDownTime { get; set; }

                /// <summary>
                /// <para>The threshold of the average CPU utilization that triggers automatic scale-up for instance specifications. Unit: %.</para>
                /// 
                /// <b>Example:</b>
                /// <para>70</para>
                /// </summary>
                [NameInMap("CpuUsageUpperThreshold")]
                [Validation(Required=false)]
                public int? CpuUsageUpperThreshold { get; set; }

                /// <summary>
                /// <para>Indicates whether automatic scale-down for instance specifications is enabled. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>true</b>: Yes.</description></item>
                /// <item><description><b>false</b>: No.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("Downgrade")]
                [Validation(Required=false)]
                public bool? Downgrade { get; set; }

                /// <summary>
                /// <para>The maximum number of read-only nodes for the instance.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10</para>
                /// </summary>
                [NameInMap("MaxReadOnlyNodes")]
                [Validation(Required=false)]
                public int? MaxReadOnlyNodes { get; set; }

                /// <summary>
                /// <para>The upper limit of the specification for automatic scale-up. For details, see the product specification documents for each database instance:
                /// &lt;props=&quot;china&quot;&gt;</para>
                /// <list type="bullet">
                /// <item><description>For PolarDB for MySQL Cluster Edition, see <a href="https://help.aliyun.com/document_detail/102542.html">Compute node specifications</a>.</description></item>
                /// <item><description>For ApsaraDB RDS for MySQL high availability series cloud disk edition, see <a href="https://help.aliyun.com/document_detail/276974.html">Product specifications</a>.</description></item>
                /// <item><description>For ApsaraDB for Redis community cloud disk edition, see <a href="https://help.aliyun.com/document_detail/144986.html">Instance specifications</a>.</description></item>
                /// </list>
                /// <para>&lt;props=&quot;intl&quot;&gt;</para>
                /// <list type="bullet">
                /// <item><description>For PolarDB for MySQL Cluster Edition, see <a href="https://help.aliyun.com/document_detail/102542.html">Compute node specifications</a>.</description></item>
                /// <item><description>For ApsaraDB RDS for MySQL high availability series cloud disk edition, see <a href="https://help.aliyun.com/document_detail/276974.html">Product specifications</a>.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>polar.mysql.x8.12xlarge</para>
                /// </summary>
                [NameInMap("MaxSpec")]
                [Validation(Required=false)]
                public string MaxSpec { get; set; }

                /// <summary>
                /// <para>The threshold of the average memory utilization that triggers automatic scale-up for instance specifications. Unit: %.</para>
                /// 
                /// <b>Example:</b>
                /// <para>70</para>
                /// </summary>
                [NameInMap("MemUsageUpperThreshold")]
                [Validation(Required=false)]
                public int? MemUsageUpperThreshold { get; set; }

                /// <summary>
                /// <para>The observation window. The return value consists of a numeric value and a time unit suffix. The time unit suffixes are described as follows:</para>
                /// <list type="bullet">
                /// <item><description><b>s</b>: seconds.</description></item>
                /// <item><description><b>m</b>: minutes.</description></item>
                /// <item><description><b>h</b>: hours.</description></item>
                /// <item><description><b>d</b>: days.</description></item>
                /// </list>
                /// <remarks>
                /// <para>For example, <b>5m</b> indicates 5 minutes.</para>
                /// </remarks>
                /// 
                /// <b>Example:</b>
                /// <para>5m</para>
                /// </summary>
                [NameInMap("ObservationWindowSize")]
                [Validation(Required=false)]
                public string ObservationWindowSize { get; set; }

                /// <summary>
                /// <para>Indicates whether automatic scale-up for instance specifications is enabled. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>true</b>: Yes.</description></item>
                /// <item><description><b>false</b>: No.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("Upgrade")]
                [Validation(Required=false)]
                public bool? Upgrade { get; set; }

            }

            /// <summary>
            /// <para>The automatic storage scaling feature configuration for instance storage.</para>
            /// </summary>
            [NameInMap("Storage")]
            [Validation(Required=false)]
            public DescribeAutoScalingConfigResponseBodyDataStorage Storage { get; set; }
            public class DescribeAutoScalingConfigResponseBodyDataStorage : TeaModel {
                /// <summary>
                /// <para>The threshold of the average storage utilization that triggers automatic storage scaling. Unit: %.</para>
                /// 
                /// <b>Example:</b>
                /// <para>70</para>
                /// </summary>
                [NameInMap("DiskUsageUpperThreshold")]
                [Validation(Required=false)]
                public int? DiskUsageUpperThreshold { get; set; }

                /// <summary>
                /// <para>The upper limit of the storage capacity. Unit: GB.</para>
                /// 
                /// <b>Example:</b>
                /// <para>32000</para>
                /// </summary>
                [NameInMap("MaxStorage")]
                [Validation(Required=false)]
                public int? MaxStorage { get; set; }

                /// <summary>
                /// <para>Indicates whether automatic storage scaling is enabled. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>true</b>: Yes.</description></item>
                /// <item><description><b>false</b>: No.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("Upgrade")]
                [Validation(Required=false)]
                public bool? Upgrade { get; set; }

            }

        }

        /// <summary>
        /// <para>The returned message.</para>
        /// <remarks>
        /// <para>If the request is successful, <b>Successful</b> is returned. If the request fails, an error message such as an error code is returned.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>Successful</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>B6D17591-B48B-4D31-9CD6-9B9796B2****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the request was successful. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: The request was successful.</description></item>
        /// <item><description><b>false</b>: The request failed.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public string Success { get; set; }

    }

}
