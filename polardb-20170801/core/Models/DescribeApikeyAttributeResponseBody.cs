// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Polardb20170801.Models
{
    public class DescribeApikeyAttributeResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of consumer objects.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;consumer&quot;:{&quot;consumerId&quot;:&quot;c-2ze3x6i1d7g5rto28&quot;,&quot;gwClusterId&quot;:&quot;pg-example&quot;,&quot;name&quot;:&quot;campaign-user-1&quot;,&quot;consumerGroupId&quot;:&quot;cg-example&quot;,&quot;consumerTag&quot;:&quot;campaign-user-1&quot;,&quot;apiKey&quot;:&quot;sk-****&quot;,&quot;status&quot;:&quot;Active&quot;,&quot;gmtCreated&quot;:&quot;2026-12-15 10:00:00&quot;,&quot;gmtModified&quot;:&quot;2026-12-15 10:00:00&quot;,&quot;expireTime&quot;:&quot;2026-12-21T09:42:13Z&quot;,&quot;budgetLimit&quot;:12345,&quot;budgetUsed&quot;:271,&quot;budgetRemaining&quot;:12074},&quot;usageStatistics&quot;:[{&quot;gwClusterId&quot;:&quot;pg-example&quot;,&quot;dimensionType&quot;:&quot;Consumer&quot;,&quot;dimensionRefId&quot;:&quot;c-2ze3x6i1d7g5rto28&quot;,&quot;totalInputToken&quot;:&quot;1200&quot;,&quot;totalOutputToken&quot;:&quot;300&quot;,&quot;totalCacheToken&quot;:&quot;0&quot;,&quot;totalCostPoints&quot;:&quot;271&quot;,&quot;monthlyInputToken&quot;:&quot;1200&quot;,&quot;monthlyOutputToken&quot;:&quot;300&quot;,&quot;monthlyCacheToken&quot;:&quot;0&quot;,&quot;monthlyCostPoints&quot;:&quot;271&quot;,&quot;totalToken&quot;:&quot;1500&quot;,&quot;monthlyToken&quot;:&quot;1500&quot;}]}]</para>
        /// </summary>
        [NameInMap("Items")]
        [Validation(Required=false)]
        public List<DescribeApikeyAttributeResponseBodyItems> Items { get; set; }
        public class DescribeApikeyAttributeResponseBodyItems : TeaModel {
            /// <summary>
            /// <para>The consumer information.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;consumerId&quot;:&quot;c-2ze3x6i1d7g5rto28&quot;,&quot;gwClusterId&quot;:&quot;pg-example&quot;,&quot;name&quot;:&quot;campaign-user-1&quot;,&quot;consumerGroupId&quot;:&quot;cg-example&quot;,&quot;consumerTag&quot;:&quot;campaign-user-1&quot;,&quot;apiKey&quot;:&quot;sk-****&quot;,&quot;status&quot;:&quot;Active&quot;,&quot;gmtCreated&quot;:&quot;2026-12-15 10:00:00&quot;,&quot;gmtModified&quot;:&quot;2026-12-15 10:00:00&quot;,&quot;expireTime&quot;:&quot;2026-12-21T09:42:13Z&quot;,&quot;budgetLimit&quot;:12345,&quot;budgetUsed&quot;:271,&quot;budgetRemaining&quot;:12074}</para>
            /// </summary>
            [NameInMap("Consumer")]
            [Validation(Required=false)]
            public DescribeApikeyAttributeResponseBodyItemsConsumer Consumer { get; set; }
            public class DescribeApikeyAttributeResponseBodyItemsConsumer : TeaModel {
                /// <summary>
                /// <para>The API key.</para>
                /// 
                /// <b>Example:</b>
                /// <para>6c4b1f0317cd4fd7a5b446d3503d**</para>
                /// </summary>
                [NameInMap("ApiKey")]
                [Validation(Required=false)]
                public string ApiKey { get; set; }

                /// <summary>
                /// <para>The total quota of the current API key, in points. This parameter is not returned if the API key does not have an independent quota or the quota cannot be queried.</para>
                /// 
                /// <b>Example:</b>
                /// <para>12345</para>
                /// </summary>
                [NameInMap("BudgetLimit")]
                [Validation(Required=false)]
                public long? BudgetLimit { get; set; }

                /// <summary>
                /// <para>The remaining quota of the current API key, in points. The remaining quota is calculated by subtracting the used quota from the total quota, with a minimum value of 0. This parameter is not returned if any quota is unknown.</para>
                /// 
                /// <b>Example:</b>
                /// <para>12074</para>
                /// </summary>
                [NameInMap("BudgetRemaining")]
                [Validation(Required=false)]
                public long? BudgetRemaining { get; set; }

                /// <summary>
                /// <para>The used quota of the current API key, in points. Quota control takes effect asynchronously, so the used quota may exceed the total quota. This parameter is not returned if the quota cannot be queried.</para>
                /// 
                /// <b>Example:</b>
                /// <para>271</para>
                /// </summary>
                [NameInMap("BudgetUsed")]
                [Validation(Required=false)]
                public long? BudgetUsed { get; set; }

                /// <summary>
                /// <para>The ID of the consumer group.</para>
                /// 
                /// <b>Example:</b>
                /// <para>cg-bq6rcdjp02vt</para>
                /// </summary>
                [NameInMap("ConsumerGroupId")]
                [Validation(Required=false)]
                public string ConsumerGroupId { get; set; }

                /// <summary>
                /// <para>The consumer ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>c-71qh3pscbd3i</para>
                /// </summary>
                [NameInMap("ConsumerId")]
                [Validation(Required=false)]
                public string ConsumerId { get; set; }

                /// <summary>
                /// <para>The tag of the consumer.</para>
                /// 
                /// <b>Example:</b>
                /// <para>test</para>
                /// </summary>
                [NameInMap("ConsumerTag")]
                [Validation(Required=false)]
                public string ConsumerTag { get; set; }

                /// <summary>
                /// <para>The time when the consumer was created. The time follows the ISO 8601 standard in the YYYY-MM-DDTHH:mm:ssZ format. The time is displayed in UTC.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2021-07-18T07:32:30Z</para>
                /// </summary>
                [NameInMap("CreateTime")]
                [Validation(Required=false)]
                public string CreateTime { get; set; }

                /// <summary>
                /// <para>The expiration time of the prepaid API key. The time follows the ISO 8601 standard and includes the time zone. This parameter is not returned if the expiration time is not set or cannot be queried.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-12-21T09:42:13Z</para>
                /// </summary>
                [NameInMap("ExpireTime")]
                [Validation(Required=false)]
                public string ExpireTime { get; set; }

                /// <summary>
                /// <para>The gateway instance ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>pg-2ze5n62ef4s165***</para>
                /// </summary>
                [NameInMap("GwClusterId")]
                [Validation(Required=false)]
                public string GwClusterId { get; set; }

                /// <summary>
                /// <para>The time when the consumer was last updated. The time follows the ISO 8601 standard in the YYYY-MM-DDTHH:mm:ssZ format. The time is displayed in UTC.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-04-10T01:48:25Z</para>
                /// </summary>
                [NameInMap("ModifyTime")]
                [Validation(Required=false)]
                public string ModifyTime { get; set; }

                /// <summary>
                /// <para>The name of the consumer.</para>
                /// 
                /// <b>Example:</b>
                /// <para>test</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The status of the consumer.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Enabled</para>
                /// </summary>
                [NameInMap("Status")]
                [Validation(Required=false)]
                public string Status { get; set; }

            }

            /// <summary>
            /// <para>The usage statistics records of the consumer.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[{&quot;gwClusterId&quot;:&quot;pg-example&quot;,&quot;dimensionType&quot;:&quot;Consumer&quot;,&quot;dimensionRefId&quot;:&quot;c-2ze3x6i1d7g5rto28&quot;,&quot;totalInputToken&quot;:&quot;1200&quot;,&quot;totalOutputToken&quot;:&quot;300&quot;,&quot;totalCacheToken&quot;:&quot;0&quot;,&quot;totalCostPoints&quot;:&quot;271&quot;,&quot;monthlyInputToken&quot;:&quot;1200&quot;,&quot;monthlyOutputToken&quot;:&quot;300&quot;,&quot;monthlyCacheToken&quot;:&quot;0&quot;,&quot;monthlyCostPoints&quot;:&quot;271&quot;,&quot;totalToken&quot;:&quot;1500&quot;,&quot;monthlyToken&quot;:&quot;1500&quot;}]</para>
            /// </summary>
            [NameInMap("UsageStatistics")]
            [Validation(Required=false)]
            public List<DescribeApikeyAttributeResponseBodyItemsUsageStatistics> UsageStatistics { get; set; }
            public class DescribeApikeyAttributeResponseBodyItemsUsageStatistics : TeaModel {
                /// <summary>
                /// <para>The dimension reference ID, which is the consumer ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>c-xxxxxx</para>
                /// </summary>
                [NameInMap("DimensionRefId")]
                [Validation(Required=false)]
                public string DimensionRefId { get; set; }

                /// <summary>
                /// <para>The statistical dimension, which is typically Consumer.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Consumer</para>
                /// </summary>
                [NameInMap("DimensionType")]
                [Validation(Required=false)]
                public string DimensionType { get; set; }

                /// <summary>
                /// <para>The gateway instance ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>pg-bp1ln7w98yrhzz7i2</para>
                /// </summary>
                [NameInMap("GwClusterId")]
                [Validation(Required=false)]
                public string GwClusterId { get; set; }

                /// <summary>
                /// <para>The number of cached tokens in the current month.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10</para>
                /// </summary>
                [NameInMap("MonthlyCacheToken")]
                [Validation(Required=false)]
                public string MonthlyCacheToken { get; set; }

                /// <summary>
                /// <para>The number of consumed points in the current month.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10</para>
                /// </summary>
                [NameInMap("MonthlyCostPoints")]
                [Validation(Required=false)]
                public string MonthlyCostPoints { get; set; }

                /// <summary>
                /// <para>The number of input tokens in the current month.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10</para>
                /// </summary>
                [NameInMap("MonthlyInputToken")]
                [Validation(Required=false)]
                public string MonthlyInputToken { get; set; }

                /// <summary>
                /// <para>The number of output tokens in the current month.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10</para>
                /// </summary>
                [NameInMap("MonthlyOutputToken")]
                [Validation(Required=false)]
                public string MonthlyOutputToken { get; set; }

                /// <summary>
                /// <para>The number of tokens in the current month.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10</para>
                /// </summary>
                [NameInMap("MonthlyToken")]
                [Validation(Required=false)]
                public string MonthlyToken { get; set; }

                /// <summary>
                /// <para>The total number of cached tokens.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10</para>
                /// </summary>
                [NameInMap("TotalCacheToken")]
                [Validation(Required=false)]
                public string TotalCacheToken { get; set; }

                /// <summary>
                /// <para>The total number of consumed points.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10</para>
                /// </summary>
                [NameInMap("TotalCostPoints")]
                [Validation(Required=false)]
                public string TotalCostPoints { get; set; }

                /// <summary>
                /// <para>The total number of input tokens.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10</para>
                /// </summary>
                [NameInMap("TotalInputToken")]
                [Validation(Required=false)]
                public string TotalInputToken { get; set; }

                /// <summary>
                /// <para>The total number of output tokens.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10</para>
                /// </summary>
                [NameInMap("TotalOutputToken")]
                [Validation(Required=false)]
                public string TotalOutputToken { get; set; }

                /// <summary>
                /// <para>The total number of tokens.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10</para>
                /// </summary>
                [NameInMap("TotalToken")]
                [Validation(Required=false)]
                public string TotalToken { get; set; }

            }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>F3322AFE-083E-4D77-A074-421301******</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
