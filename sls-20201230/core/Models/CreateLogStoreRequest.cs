// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sls20201230.Models
{
    public class CreateLogStoreRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether to record the <b>public IP address</b> and <b>log receiving time</b>. Default value: false.</para>
        /// <list type="bullet">
        /// <item><description>true: enables the feature to record the public IP address and log receiving time. After this feature is enabled, Simple Log Service automatically adds the public IP address of the device from which the logs originate and the time when the logs arrive at the server to the tag field of the logs.</description></item>
        /// <item><description>false: disables the feature to record the public IP address and log receiving time.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("appendMeta")]
        [Validation(Required=false)]
        public bool? AppendMeta { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable automatic sharding. After this feature is enabled, if the log write traffic continuously exceeds the limit, automatic sharding is triggered to improve the write capacity. When you enable automatic sharding, you must configure the maxSplitShard parameter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("autoSplit")]
        [Validation(Required=false)]
        public bool? AutoSplit { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable log modification and deletion.</para>
        /// </summary>
        [NameInMap("enableModify")]
        [Validation(Required=false)]
        public bool? EnableModify { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable the WebTracking feature. Default value: false. You can use the WebTracking feature to collect and analyze user behavior data in browsers or mini programs, such as page views, purchase records, and time on site.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("enable_tracking")]
        [Validation(Required=false)]
        public bool? EnableTracking { get; set; }

        /// <summary>
        /// <para>The encryption configuration structure, which includes the enable, encrypt_type, and user_cmk_info parameters. For more information, see <a href="https://help.aliyun.com/document_detail/409461.html">EncryptConf</a>.</para>
        /// <para>Example 1 (Enable default encryption configuration):</para>
        /// <pre><c>{
        ///     &quot;enable&quot;: true,
        ///     &quot;encrypt_conf&quot;: &quot;default&quot;
        /// }
        /// </c></pre>
        /// <para>Example 2 (Enable BYOK encryption):</para>
        /// <pre><c>{
        ///     &quot;enable&quot;: true,
        ///     &quot;encrypt_conf&quot;: &quot;default&quot;,
        ///     &quot;user_cmk_info&quot;: {
        ///         &quot;cmk_key_id&quot;: &quot;xxxxx&quot;,
        ///         &quot;arn&quot;: &quot;acs:ram::112340000000:role/rolename&quot;,
        ///         &quot;region&quot;: &quot;cn-hangzhou&quot;
        ///     }
        /// }
        /// </c></pre>
        /// </summary>
        [NameInMap("encrypt_conf")]
        [Validation(Required=false)]
        public EncryptConf EncryptConf { get; set; }

        /// <summary>
        /// <para>The retention period of data in the hot tier of the Logstore. Unit: days. Minimum value: 7. The maximum value cannot exceed the value of the ttl parameter. By default, all data is stored in the hot tier within the ttl period.</para>
        /// <para>When the storage time of data exceeds the configured hot data retention period, the data is transitioned to the infrequent access (IA) tier. When you enable the IA tier, the hot data retention period must be at least 7 days. For more information, see <a href="https://help.aliyun.com/document_detail/308645.html">Intelligent tiering</a>.</para>
        /// <para>Examples:</para>
        /// <list type="bullet">
        /// <item><description>Scenario 1 (Enable only the hot tier for 30 days): <c>{&quot;ttl&quot;: 30}</c> or <c>{&quot;ttl&quot;: 30, &quot;hot_ttl&quot;: 30}</c></description></item>
        /// <item><description>Scenario 2 (Enable the hot tier for 7 days and the IA tier for 23 days): <c>{&quot;ttl&quot;: 30, &quot;hot_ttl&quot;: 7}</c></description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>60</para>
        /// </summary>
        [NameInMap("hot_ttl")]
        [Validation(Required=false)]
        public int? HotTtl { get; set; }

        /// <summary>
        /// <para>The IA tier. No minimum retention period is required, but data must be retained for at least 30 days before being transitioned to the archive tier.</para>
        /// <para>When the log retention period is greater than the sum of the hot tier retention period and the IA tier retention period, the remaining retention period is applied to the archive tier.</para>
        /// <para>Examples:</para>
        /// <list type="bullet">
        /// <item><description>Scenario 1 (Enable the hot tier for 7 days and the IA tier for 23 days): <c>{&quot;ttl&quot;: 30, &quot;hot_ttl&quot;: 7}</c></description></item>
        /// <item><description>Scenario 2 (Enable the hot tier for 7 days, the IA tier for 30 days, and the archive tier for 60 days): <c>{&quot;ttl&quot;: 97, &quot;hot_ttl&quot;: 7, &quot;infrequentAccessTTL&quot;: 30}</c></description></item>
        /// <item><description>Scenario 3 (Enable the hot tier for 60 days, the IA tier for 0 days, and the archive tier for 60 days): <c>{&quot;ttl&quot;: 120, &quot;hot_ttl&quot;: 60, &quot;infrequentAccessTTL&quot;: 0}</c></description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>30</para>
        /// </summary>
        [NameInMap("infrequentAccessTTL")]
        [Validation(Required=false)]
        public int? InfrequentAccessTTL { get; set; }

        /// <summary>
        /// <para>The name of the Logstore. The name must meet the following rules:</para>
        /// <list type="bullet">
        /// <item><description>The Logstore name must be unique within the same project.</description></item>
        /// <item><description>The name can contain only lowercase letters, digits, hyphens (-), and underscores (_).</description></item>
        /// <item><description>The name must start and end with a lowercase letter or a digit.</description></item>
        /// <item><description>The name must be 2 to 63 characters in length.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>my-logstore</para>
        /// </summary>
        [NameInMap("logstoreName")]
        [Validation(Required=false)]
        public string LogstoreName { get; set; }

        /// <summary>
        /// <para>The maximum number of shards for automatic sharding. Minimum value: 1. Maximum value: 256.</para>
        /// <remarks>
        /// <para>This parameter is required when the autoSplit parameter is set to true.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>64</para>
        /// </summary>
        [NameInMap("maxSplitShard")]
        [Validation(Required=false)]
        public int? MaxSplitShard { get; set; }

        /// <summary>
        /// <para>Simple Log Service provides two types of Logstores: Standard and Query.</para>
        /// <list type="bullet">
        /// <item><description><b>standard</b>: supports the all-in-one data analytics feature of Simple Log Service. It is suitable for scenarios such as real-time monitoring, interactive analysis, and building a complete observability system.</description></item>
        /// <item><description><b>query</b>: supports high-performance queries. The index traffic fee is about half of that of the Standard type, but SQL analysis is not supported. It is suitable for scenarios with large data volumes, long storage periods (weeks or months), and no log analysis requirements.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>standard</para>
        /// </summary>
        [NameInMap("mode")]
        [Validation(Required=false)]
        public string Mode { get; set; }

        /// <summary>
        /// <para>The ID of the write processor.</para>
        /// 
        /// <b>Example:</b>
        /// <para>processor-nginx-parser-001</para>
        /// </summary>
        [NameInMap("processorId")]
        [Validation(Required=false)]
        public string ProcessorId { get; set; }

        /// <summary>
        /// <para>The ID of the resource group. After you specify this parameter, the Logstore is associated with the resource group.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rg-xxxxxxxx</para>
        /// </summary>
        [NameInMap("resourceGroupId")]
        [Validation(Required=false)]
        public string ResourceGroupId { get; set; }

        /// <summary>
        /// <para>The number of shards.</para>
        /// <remarks>
        /// <para>This operation does not support updating the number of shards. You can modify the number of shards only by calling the SplitShard or MergeShards operation.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("shardCount")]
        [Validation(Required=false)]
        public int? ShardCount { get; set; }

        /// <summary>
        /// <para>The hash write configuration. When data is written, logs are routed to shards based on the configured hash policy. Before configuration, ensure that the hash ranges of the shards are even. This may affect the write capacity, so configure it with caution.</para>
        /// </summary>
        [NameInMap("shardingPolicy")]
        [Validation(Required=false)]
        public ShardingPolicy ShardingPolicy { get; set; }

        /// <summary>
        /// <para>The observable data type. Default value: log data. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>None</b>: log data. This is the default value.</description></item>
        /// <item><description><b>Metrics</b>: time series data.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>None</para>
        /// </summary>
        [NameInMap("telemetryType")]
        [Validation(Required=false)]
        public string TelemetryType { get; set; }

        /// <summary>
        /// <para>The data retention period. Unit: days. Valid values: 1 to 3650. A value of 3650 indicates permanent retention.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("ttl")]
        [Validation(Required=false)]
        public int? Ttl { get; set; }

    }

}
