// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.DlfNext20250310.Models
{
    public class AskDlfUsageSummary : TeaModel {
        /// <summary>
        /// <para>The time of this query, in UNIX milliseconds.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1796227200000</para>
        /// </summary>
        [NameInMap("dataAsOf")]
        [Validation(Required=false)]
        public long? DataAsOf { get; set; }

        /// <summary>
        /// <para>The grouping details of the confirmed usage.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("groups")]
        [Validation(Required=false)]
        public List<AskDlfUsageSummaryGroups> Groups { get; set; }
        public class AskDlfUsageSummaryGroups : TeaModel {
            /// <summary>
            /// <para>The number of cache creation input tokens, as a decimal integer string. This field can be empty if unknown.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// 
            /// <b>if can be null:</b>
            /// <c>true</c>
            /// </summary>
            [NameInMap("cacheCreationTokens")]
            [Validation(Required=false)]
            public string CacheCreationTokens { get; set; }

            /// <summary>
            /// <para>The cache mode.</para>
            /// 
            /// <b>Example:</b>
            /// <para>IMPLICIT</para>
            /// </summary>
            [NameInMap("cacheMode")]
            [Validation(Required=false)]
            public string CacheMode { get; set; }

            /// <summary>
            /// <para>The number of cache hit input tokens, as a decimal integer string. This field can be empty if unknown.</para>
            /// 
            /// <b>Example:</b>
            /// <para>256</para>
            /// 
            /// <b>if can be null:</b>
            /// <c>true</c>
            /// </summary>
            [NameInMap("cachedTokens")]
            [Validation(Required=false)]
            public string CachedTokens { get; set; }

            /// <summary>
            /// <para>The calendar day in UTC+8 when grouped by day, in the YYYY-MM-DD format.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-12-02</para>
            /// </summary>
            [NameInMap("date")]
            [Validation(Required=false)]
            public string Date { get; set; }

            /// <summary>
            /// <para>The deployment scope of Model Studio.</para>
            /// 
            /// <b>Example:</b>
            /// <para>MAINLAND_CHINA</para>
            /// </summary>
            [NameInMap("deploymentScope")]
            [Validation(Required=false)]
            public string DeploymentScope { get; set; }

            /// <summary>
            /// <para>The number of image input tokens, as a decimal integer string. This field can be empty if unknown.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// 
            /// <b>if can be null:</b>
            /// <c>true</c>
            /// </summary>
            [NameInMap("imageTokens")]
            [Validation(Required=false)]
            public string ImageTokens { get; set; }

            /// <summary>
            /// <para>The input volume range for a single call.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0_TO_1M</para>
            /// </summary>
            [NameInMap("inputTier")]
            [Validation(Required=false)]
            public string InputTier { get; set; }

            /// <summary>
            /// <para>The total number of input tokens, as a decimal integer string. This field can be empty if unknown.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1024</para>
            /// 
            /// <b>if can be null:</b>
            /// <c>true</c>
            /// </summary>
            [NameInMap("inputTokens")]
            [Validation(Required=false)]
            public string InputTokens { get; set; }

            /// <summary>
            /// <para>The model name in the response. If omitted, the requested model name is used.</para>
            /// 
            /// <b>Example:</b>
            /// <para>qwen3.8-max</para>
            /// </summary>
            [NameInMap("model")]
            [Validation(Required=false)]
            public string Model { get; set; }

            /// <summary>
            /// <para>The number of output tokens, as a decimal integer string. This field can be empty if unknown.</para>
            /// 
            /// <b>Example:</b>
            /// <para>128</para>
            /// 
            /// <b>if can be null:</b>
            /// <c>true</c>
            /// </summary>
            [NameInMap("outputTokens")]
            [Validation(Required=false)]
            public string OutputTokens { get; set; }

            /// <summary>
            /// <para>The protocol used for the call.</para>
            /// 
            /// <b>Example:</b>
            /// <para>CHAT</para>
            /// </summary>
            [NameInMap("protocol")]
            [Validation(Required=false)]
            public string Protocol { get; set; }

            /// <summary>
            /// <para>The region of the Model Studio service.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-beijing</para>
            /// </summary>
            [NameInMap("providerRegion")]
            [Validation(Required=false)]
            public string ProviderRegion { get; set; }

            /// <summary>
            /// <para>The number of regular input tokens, as a decimal integer string. This field can be empty if unknown.</para>
            /// 
            /// <b>Example:</b>
            /// <para>768</para>
            /// </summary>
            [NameInMap("regularInputTokens")]
            [Validation(Required=false)]
            public string RegularInputTokens { get; set; }

            /// <summary>
            /// <para>The number of confirmed calls for this group, as a decimal integer string.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("requestCount")]
            [Validation(Required=false)]
            public string RequestCount { get; set; }

            /// <summary>
            /// <para>The service source that uses Model Studio.</para>
            /// 
            /// <b>Example:</b>
            /// <para>MORAX</para>
            /// </summary>
            [NameInMap("sourceSystem")]
            [Validation(Required=false)]
            public string SourceSystem { get; set; }

            /// <summary>
            /// <para>The number of text input tokens, as a decimal integer string. This field can be empty if unknown.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1024</para>
            /// 
            /// <b>if can be null:</b>
            /// <c>true</c>
            /// </summary>
            [NameInMap("textTokens")]
            [Validation(Required=false)]
            public string TextTokens { get; set; }

            /// <summary>
            /// <para>The usage scenario returned when grouped by scenario, or UNCLASSIFIED if unclassified.</para>
            /// 
            /// <b>Example:</b>
            /// <para>CHAT</para>
            /// 
            /// <b>if can be null:</b>
            /// <c>true</c>
            /// </summary>
            [NameInMap("usageScene")]
            [Validation(Required=false)]
            public string UsageScene { get; set; }

        }

    }

}
