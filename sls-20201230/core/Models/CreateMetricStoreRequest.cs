// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sls20201230.Models
{
    public class CreateMetricStoreRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether to record public IP addresses. Default value: false.</para>
        /// <list type="bullet">
        /// <item><description>true: Records public IP addresses.</description></item>
        /// <item><description>false: Does not record public IP addresses.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("appendMeta")]
        [Validation(Required=false)]
        public bool? AppendMeta { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable automatic sharding.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("autoSplit")]
        [Validation(Required=false)]
        public bool? AutoSplit { get; set; }

        /// <summary>
        /// <para>The data encryption configuration.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{
        ///     &quot;enable&quot;: &quot;true&quot;,
        ///     &quot;encryptType&quot;: &quot;default&quot;,
        ///     &quot;userCmkInfo&quot;: {
        ///         &quot;cmkKeyId&quot;: &quot;f5136b95-2420-ab31-xxxxxxxxx&quot;,
        ///         &quot;arn&quot;: &quot;acs:ram::13234:role/logsource&quot;,
        ///         &quot;regionId&quot;: &quot;cn-hangzhou&quot;
        ///     }
        /// }</para>
        /// </summary>
        [NameInMap("encryptConf")]
        [Validation(Required=false)]
        public CreateMetricStoreRequestEncryptConf EncryptConf { get; set; }
        public class CreateMetricStoreRequestEncryptConf : TeaModel {
            /// <summary>
            /// <para>Specifies whether to enable data encryption.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("enable")]
            [Validation(Required=false)]
            public bool? Enable { get; set; }

            /// <summary>
            /// <para>The encryption algorithm.</para>
            /// 
            /// <b>Example:</b>
            /// <para>default</para>
            /// </summary>
            [NameInMap("encryptType")]
            [Validation(Required=false)]
            public string EncryptType { get; set; }

            /// <summary>
            /// <para>The bring your own key (BYOK) configuration. If this parameter is not configured, the service key of Simple Log Service is used.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{
            ///     &quot;cmkKeyId&quot;: &quot;f5136b95-2420-ab31-xxxxxxxxx&quot;,
            ///     &quot;arn&quot;: &quot;acs:ram::13234:role/logsource&quot;,
            ///     &quot;regionId&quot;: &quot;cn-hangzhou&quot;
            /// }</para>
            /// </summary>
            [NameInMap("userCmkInfo")]
            [Validation(Required=false)]
            public CreateMetricStoreRequestEncryptConfUserCmkInfo UserCmkInfo { get; set; }
            public class CreateMetricStoreRequestEncryptConfUserCmkInfo : TeaModel {
                /// <summary>
                /// <para>The ARN of the RAM role.</para>
                /// 
                /// <b>Example:</b>
                /// <para>acs:ram::13234:role/logsource</para>
                /// </summary>
                [NameInMap("arn")]
                [Validation(Required=false)]
                public string Arn { get; set; }

                /// <summary>
                /// <para>The ID of the customer master key (CMK).</para>
                /// 
                /// <b>Example:</b>
                /// <para>f5136b95-2420-ab31-xxxxxxxxx</para>
                /// </summary>
                [NameInMap("cmkKeyId")]
                [Validation(Required=false)]
                public string CmkKeyId { get; set; }

                /// <summary>
                /// <para>The region where the customer master key (CMK) resides.</para>
                /// 
                /// <b>Example:</b>
                /// <para>cn-hangzhou</para>
                /// </summary>
                [NameInMap("regionId")]
                [Validation(Required=false)]
                public string RegionId { get; set; }

            }

        }

        /// <summary>
        /// <para>The retention period of data in the hot tier of the Logstore. Unit: days. Minimum value: 7. The value cannot exceed the value of ttl. A value of -1 indicates that all data is stored in the hot tier within the ttl retention period.</para>
        /// <para>When the storage duration of data exceeds the configured retention period of the hot tier, the data is transferred to the infrequent access (IA) tier. For more information, see <a href="https://help.aliyun.com/document_detail/308645.html">Intelligent tiering</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>60</para>
        /// </summary>
        [NameInMap("hot_ttl")]
        [Validation(Required=false)]
        public int? HotTtl { get; set; }

        /// <summary>
        /// <para>The retention period of data in the infrequent access (IA) tier. No minimum retention period is required, but data must be retained for at least 30 days before it is transferred to the archive tier.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30</para>
        /// </summary>
        [NameInMap("infrequentAccessTTL")]
        [Validation(Required=false)]
        public int? InfrequentAccessTTL { get; set; }

        /// <summary>
        /// <para>The maximum number of shards for automatic sharding. This parameter takes effect only when autoSplit is set to true.</para>
        /// 
        /// <b>Example:</b>
        /// <para>64</para>
        /// </summary>
        [NameInMap("maxSplitShard")]
        [Validation(Required=false)]
        public int? MaxSplitShard { get; set; }

        /// <summary>
        /// <para>The metric type of the Metricstore. Only prometheus is supported. Default value: prometheus.</para>
        /// 
        /// <b>Example:</b>
        /// <para>prometheus</para>
        /// </summary>
        [NameInMap("metricType")]
        [Validation(Required=false)]
        public string MetricType { get; set; }

        /// <summary>
        /// <para>The type of the Metricstore. Only standard is supported. Default value: standard.</para>
        /// 
        /// <b>Example:</b>
        /// <para>standard</para>
        /// </summary>
        [NameInMap("mode")]
        [Validation(Required=false)]
        public string Mode { get; set; }

        /// <summary>
        /// <para>The name of the Metricstore to create.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>my_metric_store</para>
        /// </summary>
        [NameInMap("name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The number of <a href="https://help.aliyun.com/document_detail/28976.html">shards</a> in the Metricstore.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("shardCount")]
        [Validation(Required=false)]
        public int? ShardCount { get; set; }

        /// <summary>
        /// <para>The hash-based write configuration.</para>
        /// </summary>
        [NameInMap("shardingPolicy")]
        [Validation(Required=false)]
        public ShardingPolicy ShardingPolicy { get; set; }

        /// <summary>
        /// <para>The data retention period of the Metricstore. Unit: days.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>7</para>
        /// </summary>
        [NameInMap("ttl")]
        [Validation(Required=false)]
        public int? Ttl { get; set; }

    }

}
