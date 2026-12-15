// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sls20201230.Models
{
    public class UpdateMetricStoreRequest : TeaModel {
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
        public UpdateMetricStoreRequestEncryptConf EncryptConf { get; set; }
        public class UpdateMetricStoreRequestEncryptConf : TeaModel {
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
            public UpdateMetricStoreRequestEncryptConfUserCmkInfo UserCmkInfo { get; set; }
            public class UpdateMetricStoreRequestEncryptConfUserCmkInfo : TeaModel {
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
                /// <para>The key ID of the customer master key (CMK).</para>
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
        /// <para>Data retention period of data in the hot tier of the Logstore. Unit: days. Valid values: 7 to 3000. The minimum retention period is 7 days. After data retention period of data in the hot tier expires, the data is moved to the infrequent access (IA) tier. For more information, see <a href="https://help.aliyun.com/document_detail/308645.html">Intelligent tiering</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>60</para>
        /// </summary>
        [NameInMap("hot_ttl")]
        [Validation(Required=false)]
        public int? HotTtl { get; set; }

        /// <summary>
        /// <para>The retention period of data in the infrequent access (IA) tier. Unit: days. No minimum retention period is required. Data is moved to the archive tier after it is stored in the IA tier for at least 30 days.</para>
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
        /// <para>The type of the Metricstore.</para>
        /// 
        /// <b>Example:</b>
        /// <para>standard</para>
        /// </summary>
        [NameInMap("mode")]
        [Validation(Required=false)]
        public string Mode { get; set; }

        /// <summary>
        /// <para>The hash write configuration.</para>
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
