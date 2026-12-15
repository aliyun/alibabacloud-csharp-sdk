// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sls20201230.Models
{
    public class GetMetricStoreResponseBody : TeaModel {
        /// <summary>
        /// <para>Specifies whether to record the public IP addresses and the time when logs are received.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("appendMeta")]
        [Validation(Required=false)]
        public bool? AppendMeta { get; set; }

        /// <summary>
        /// <para>Specifies whether automatic sharding is enabled.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("autoSplit")]
        [Validation(Required=false)]
        public bool? AutoSplit { get; set; }

        /// <summary>
        /// <para>The time when the Metricstore was created. The value is a UNIX timestamp.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1698933894</para>
        /// </summary>
        [NameInMap("createTime")]
        [Validation(Required=false)]
        public long? CreateTime { get; set; }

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
        public GetMetricStoreResponseBodyEncryptConf EncryptConf { get; set; }
        public class GetMetricStoreResponseBodyEncryptConf : TeaModel {
            /// <summary>
            /// <para>Specifies whether data encryption is enabled.</para>
            /// <para>This parameter is required.</para>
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
            /// <para>The Bring Your Own Key (BYOK) configuration. If this parameter is not configured, the service key of Simple Log Service is used.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{
            ///         &quot;cmkKeyId&quot;: &quot;f5136b95-2420-ab31-xxxxxxxxx&quot;,
            ///         &quot;arn&quot;: &quot;acs:ram::13234:role/logsource&quot;,
            ///         &quot;regionId&quot;: &quot;cn-hangzhou&quot;
            /// }</para>
            /// </summary>
            [NameInMap("userCmkInfo")]
            [Validation(Required=false)]
            public GetMetricStoreResponseBodyEncryptConfUserCmkInfo UserCmkInfo { get; set; }
            public class GetMetricStoreResponseBodyEncryptConfUserCmkInfo : TeaModel {
                /// <summary>
                /// <para>The ARN of the RAM role.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>acs:ram::13234:role/logsource</para>
                /// </summary>
                [NameInMap("arn")]
                [Validation(Required=false)]
                public string Arn { get; set; }

                /// <summary>
                /// <para>The key ID of the customer master key (CMK).</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>f5136b95-2420-ab31-xxxxxxxxx</para>
                /// </summary>
                [NameInMap("cmkKeyId")]
                [Validation(Required=false)]
                public string CmkKeyId { get; set; }

                /// <summary>
                /// <para>The region where the customer master key (CMK) resides. This master key is used for encryption.</para>
                /// <para>This parameter is required.</para>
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
        /// <para>The retention period of data in the hot tier. Unit: days.</para>
        /// 
        /// <b>Example:</b>
        /// <para>60</para>
        /// </summary>
        [NameInMap("hot_ttl")]
        [Validation(Required=false)]
        public int? HotTtl { get; set; }

        /// <summary>
        /// <para>The retention period of data in the infrequent access (IA) tier. Unit: days.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30</para>
        /// </summary>
        [NameInMap("infrequentAccessTTL")]
        [Validation(Required=false)]
        public int? InfrequentAccessTTL { get; set; }

        /// <summary>
        /// <para>The time when the Metricstore was last updated. The value is a UNIX timestamp.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1712023974</para>
        /// </summary>
        [NameInMap("lastModifyTime")]
        [Validation(Required=false)]
        public long? LastModifyTime { get; set; }

        /// <summary>
        /// <para>The maximum number of shards for automatic sharding.</para>
        /// 
        /// <b>Example:</b>
        /// <para>64</para>
        /// </summary>
        [NameInMap("maxSplitShard")]
        [Validation(Required=false)]
        public int? MaxSplitShard { get; set; }

        /// <summary>
        /// <para>The type of the Metricstore. Example: prometheus.</para>
        /// 
        /// <b>Example:</b>
        /// <para>prometheus</para>
        /// </summary>
        [NameInMap("metricType")]
        [Validation(Required=false)]
        public string MetricType { get; set; }

        /// <summary>
        /// <para>The specification type of the Metricstore. Example: standard.</para>
        /// 
        /// <b>Example:</b>
        /// <para>standard</para>
        /// </summary>
        [NameInMap("mode")]
        [Validation(Required=false)]
        public string Mode { get; set; }

        /// <summary>
        /// <para>The name of the Metricstore.</para>
        /// 
        /// <b>Example:</b>
        /// <para>my_metric_store</para>
        /// </summary>
        [NameInMap("name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The ID of the write processor associated with the Metricstore.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ingest-processor-1756802123-953901</para>
        /// </summary>
        [NameInMap("processorId")]
        [Validation(Required=false)]
        public string ProcessorId { get; set; }

        /// <summary>
        /// <para>The number of shards.</para>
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
        /// <para>The data retention period. Unit: days.</para>
        /// 
        /// <b>Example:</b>
        /// <para>7</para>
        /// </summary>
        [NameInMap("ttl")]
        [Validation(Required=false)]
        public int? Ttl { get; set; }

    }

}
