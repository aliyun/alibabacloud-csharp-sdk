// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.DlfNext20250310.Models
{
    public class AskDlfUsageSummary : TeaModel {
        /// <summary>
        /// <para>本次查询时间，Unix 毫秒。</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1796227200000</para>
        /// </summary>
        [NameInMap("dataAsOf")]
        [Validation(Required=false)]
        public long? DataAsOf { get; set; }

        /// <summary>
        /// <para>已确认用量的分组明细。</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("groups")]
        [Validation(Required=false)]
        public List<AskDlfUsageSummaryGroups> Groups { get; set; }
        public class AskDlfUsageSummaryGroups : TeaModel {
            /// <summary>
            /// <para>缓存写入输入 Token，十进制整数字符串。未知时可为空。</para>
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
            /// <para>缓存模式。</para>
            /// 
            /// <b>Example:</b>
            /// <para>IMPLICIT</para>
            /// </summary>
            [NameInMap("cacheMode")]
            [Validation(Required=false)]
            public string CacheMode { get; set; }

            /// <summary>
            /// <para>缓存命中输入 Token，十进制整数字符串。未知时可为空。</para>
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
            /// <para>按日分组时返回 UTC+8 的自然日，格式为 YYYY-MM-DD。</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-12-02</para>
            /// </summary>
            [NameInMap("date")]
            [Validation(Required=false)]
            public string Date { get; set; }

            /// <summary>
            /// <para>百炼部署范围。</para>
            /// 
            /// <b>Example:</b>
            /// <para>MAINLAND_CHINA</para>
            /// </summary>
            [NameInMap("deploymentScope")]
            [Validation(Required=false)]
            public string DeploymentScope { get; set; }

            /// <summary>
            /// <para>图像输入 Token，十进制整数字符串。未知时可为空。</para>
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
            /// <para>单次调用的输入量区间。</para>
            /// 
            /// <b>Example:</b>
            /// <para>0_TO_1M</para>
            /// </summary>
            [NameInMap("inputTier")]
            [Validation(Required=false)]
            public string InputTier { get; set; }

            /// <summary>
            /// <para>总输入 Token，十进制整数字符串。未知时可为空。</para>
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
            /// <para>回包模型名，缺省时使用请求模型名。</para>
            /// 
            /// <b>Example:</b>
            /// <para>qwen3.8-max</para>
            /// </summary>
            [NameInMap("model")]
            [Validation(Required=false)]
            public string Model { get; set; }

            /// <summary>
            /// <para>输出 Token，十进制整数字符串。未知时可为空。</para>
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
            /// <para>调用协议。</para>
            /// 
            /// <b>Example:</b>
            /// <para>CHAT</para>
            /// </summary>
            [NameInMap("protocol")]
            [Validation(Required=false)]
            public string Protocol { get; set; }

            /// <summary>
            /// <para>百炼服务地域。</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-beijing</para>
            /// </summary>
            [NameInMap("providerRegion")]
            [Validation(Required=false)]
            public string ProviderRegion { get; set; }

            /// <summary>
            /// <para>普通输入 Token，十进制整数字符串，未知时可为空。</para>
            /// 
            /// <b>Example:</b>
            /// <para>768</para>
            /// </summary>
            [NameInMap("regularInputTokens")]
            [Validation(Required=false)]
            public string RegularInputTokens { get; set; }

            /// <summary>
            /// <para>此分组的确认调用次数，十进制整数字符串。</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("requestCount")]
            [Validation(Required=false)]
            public string RequestCount { get; set; }

            /// <summary>
            /// <para>使用百炼的服务来源。</para>
            /// 
            /// <b>Example:</b>
            /// <para>MORAX</para>
            /// </summary>
            [NameInMap("sourceSystem")]
            [Validation(Required=false)]
            public string SourceSystem { get; set; }

            /// <summary>
            /// <para>文本输入 Token，十进制整数字符串。未知时可为空。</para>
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
            /// <para>按场景分组时返回业务场景，未分类返回 UNCLASSIFIED。</para>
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
