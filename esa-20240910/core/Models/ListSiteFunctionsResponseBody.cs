// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ESA20240910.Models
{
    public class ListSiteFunctionsResponseBody : TeaModel {
        /// <summary>
        /// <para>The configurations in the response body.</para>
        /// </summary>
        [NameInMap("Configs")]
        [Validation(Required=false)]
        public ListSiteFunctionsResponseBodyConfigs Configs { get; set; }
        public class ListSiteFunctionsResponseBodyConfigs : TeaModel {
            /// <summary>
            /// <para>The cache reserve.</para>
            /// </summary>
            [NameInMap("CacheReserve")]
            [Validation(Required=false)]
            public List<ListSiteFunctionsResponseBodyConfigsCacheReserve> CacheReserve { get; set; }
            public class ListSiteFunctionsResponseBodyConfigsCacheReserve : TeaModel {
                /// <summary>
                /// <para>The configuration ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>392382988376064</para>
                /// </summary>
                [NameInMap("ConfigId")]
                [Validation(Required=false)]
                public long? ConfigId { get; set; }

                /// <summary>
                /// <para>Specifies whether to enable cache reserve. Default value: off. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>on: Enabled.</description></item>
                /// <item><description>off: Disabled.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>on</para>
                /// </summary>
                [NameInMap("Enable")]
                [Validation(Required=false)]
                public string Enable { get; set; }

                /// <summary>
                /// <para>The instance ID of the cache reserve.</para>
                /// 
                /// <b>Example:</b>
                /// <para>cr_hk_123456789</para>
                /// </summary>
                [NameInMap("InstanceId")]
                [Validation(Required=false)]
                public string InstanceId { get; set; }

            }

            /// <summary>
            /// <para>The cache rules.</para>
            /// </summary>
            [NameInMap("CacheRules")]
            [Validation(Required=false)]
            public List<ListSiteFunctionsResponseBodyConfigsCacheRules> CacheRules { get; set; }
            public class ListSiteFunctionsResponseBodyConfigsCacheRules : TeaModel {
                /// <summary>
                /// <para>The specified ports on which the caching feature is enabled. Valid values: 8880, 2052, 2082, 2086, 2095, 2053, 2083, 2087, and 2096.</para>
                /// 
                /// <b>Example:</b>
                /// <para>8880</para>
                /// </summary>
                [NameInMap("AdditionalCacheablePorts")]
                [Validation(Required=false)]
                public string AdditionalCacheablePorts { get; set; }

                /// <summary>
                /// <para>The browser cache mode. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>no_cache: No caching.</description></item>
                /// <item><description>follow_origin: Follows the origin server cache policy.</description></item>
                /// <item><description>override_origin: Overrides the origin server cache policy.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>follow_origin</para>
                /// </summary>
                [NameInMap("BrowserCacheMode")]
                [Validation(Required=false)]
                public string BrowserCacheMode { get; set; }

                /// <summary>
                /// <para>The browser cache expiration time, in seconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>300</para>
                /// </summary>
                [NameInMap("BrowserCacheTtl")]
                [Validation(Required=false)]
                public string BrowserCacheTtl { get; set; }

                /// <summary>
                /// <para>The bypass cache mode. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>cache_all: All requests are cached.</description></item>
                /// <item><description>bypass_all: All requests bypass the cache.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>cache_all</para>
                /// </summary>
                [NameInMap("BypassCache")]
                [Validation(Required=false)]
                public string BypassCache { get; set; }

                /// <summary>
                /// <para>Specifies whether to enable cache deception armor. This feature defends against web cache deception attacks by caching only verified content. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>on: Enabled.</description></item>
                /// <item><description>off: Disabled.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>on</para>
                /// </summary>
                [NameInMap("CacheDeceptionArmor")]
                [Validation(Required=false)]
                public string CacheDeceptionArmor { get; set; }

                /// <summary>
                /// <para>The cache reserve eligibility. This parameter controls whether user requests bypass cache reserve nodes when rerouted to the origin server. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>bypass_cache_reserve: Requests bypass cache reserve.</description></item>
                /// <item><description>eligible_for_cache_reserve: Requests are eligible for cache reserve.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>bypass_cache_reserve</para>
                /// </summary>
                [NameInMap("CacheReserveEligibility")]
                [Validation(Required=false)]
                public string CacheReserveEligibility { get; set; }

                /// <summary>
                /// <para>The cookie names to check for presence when generating cache keys. If a cookie exists, its name is added to the cache key. Cookie names are case-insensitive. You can specify multiple cookie names separated by spaces.</para>
                /// 
                /// <b>Example:</b>
                /// <para>cookiename</para>
                /// </summary>
                [NameInMap("CheckPresenceCookie")]
                [Validation(Required=false)]
                public string CheckPresenceCookie { get; set; }

                /// <summary>
                /// <para>The header names to check for presence when generating cache keys. If a header exists, its name is added to the cache key. Header names are case-insensitive. You can specify multiple header names separated by spaces.</para>
                /// 
                /// <b>Example:</b>
                /// <para>headername</para>
                /// </summary>
                [NameInMap("CheckPresenceHeader")]
                [Validation(Required=false)]
                public string CheckPresenceHeader { get; set; }

                /// <summary>
                /// <para>The configuration ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>352816096987136</para>
                /// </summary>
                [NameInMap("ConfigId")]
                [Validation(Required=false)]
                public long? ConfigId { get; set; }

                /// <summary>
                /// <para>The edge node cache mode. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>follow_origin: Follows the origin server cache policy if it exists. Otherwise, the default cache policy is used.</description></item>
                /// <item><description>no_cache: No caching.</description></item>
                /// <item><description>override_origin: Overrides the origin server cache policy.</description></item>
                /// <item><description>follow_origin_bypass: Follows the origin server cache policy if it exists. Otherwise, no caching is performed.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>follow_origin</para>
                /// </summary>
                [NameInMap("EdgeCacheMode")]
                [Validation(Required=false)]
                public string EdgeCacheMode { get; set; }

                /// <summary>
                /// <para>The edge node cache expiration time, in seconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>300</para>
                /// </summary>
                [NameInMap("EdgeCacheTtl")]
                [Validation(Required=false)]
                public string EdgeCacheTtl { get; set; }

                /// <summary>
                /// <para>The status code cache expiration time, in seconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>300</para>
                /// </summary>
                [NameInMap("EdgeStatusCodeCacheTtl")]
                [Validation(Required=false)]
                public string EdgeStatusCodeCacheTtl { get; set; }

                /// <summary>
                /// <para>The specified cookie names and their values to be included when generating cache keys. You can specify multiple values separated by spaces.</para>
                /// 
                /// <b>Example:</b>
                /// <para>cookie_exapmle</para>
                /// </summary>
                [NameInMap("IncludeCookie")]
                [Validation(Required=false)]
                public string IncludeCookie { get; set; }

                /// <summary>
                /// <para>The specified header names and their values to be included when generating cache keys. You can specify multiple values separated by spaces.</para>
                /// 
                /// <b>Example:</b>
                /// <para>example</para>
                /// </summary>
                [NameInMap("IncludeHeader")]
                [Validation(Required=false)]
                public string IncludeHeader { get; set; }

                /// <summary>
                /// <para>The processing mode for cache keys.</para>
                /// 
                /// <b>Example:</b>
                /// <para>ignore</para>
                /// </summary>
                [NameInMap("PostBodyCacheKey")]
                [Validation(Required=false)]
                public string PostBodyCacheKey { get; set; }

                /// <summary>
                /// <para>The body size limit, in KB. Valid values are 1 to 8. If this parameter is left empty, the default value 8 is used.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("PostBodySizeLimit")]
                [Validation(Required=false)]
                public string PostBodySizeLimit { get; set; }

                /// <summary>
                /// <para>Specifies whether the POST cache feature is enabled.</para>
                /// 
                /// <b>Example:</b>
                /// <para>on</para>
                /// </summary>
                [NameInMap("PostCache")]
                [Validation(Required=false)]
                public string PostCache { get; set; }

                /// <summary>
                /// <para>The query strings to be reserved or excluded. You can specify multiple values separated by spaces.</para>
                /// 
                /// <b>Example:</b>
                /// <para>example</para>
                /// </summary>
                [NameInMap("QueryString")]
                [Validation(Required=false)]
                public string QueryString { get; set; }

                /// <summary>
                /// <para>The processing mode for query strings when generating cache keys. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>ignore_all: Ignores all query strings.</description></item>
                /// <item><description>exclude_query_string: Excludes specified query strings.</description></item>
                /// <item><description>reserve_all: Reserves all query strings. This is the default value.</description></item>
                /// <item><description>include_query_string: Includes specified query strings.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>reserve_all</para>
                /// </summary>
                [NameInMap("QueryStringMode")]
                [Validation(Required=false)]
                public string QueryStringMode { get; set; }

                /// <summary>
                /// <para>The content of the rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>(http.host eq &quot;video.example.com&quot;)</para>
                /// </summary>
                [NameInMap("Rule")]
                [Validation(Required=false)]
                public string Rule { get; set; }

                /// <summary>
                /// <para>Specifies whether the rule is enabled. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>on: Enabled.</description></item>
                /// <item><description>off: Disabled.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>on</para>
                /// </summary>
                [NameInMap("RuleEnable")]
                [Validation(Required=false)]
                public string RuleEnable { get; set; }

                /// <summary>
                /// <para>The name of the rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>rule_example</para>
                /// </summary>
                [NameInMap("RuleName")]
                [Validation(Required=false)]
                public string RuleName { get; set; }

                /// <summary>
                /// <para>The execution sequence of the rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("Sequence")]
                [Validation(Required=false)]
                public string Sequence { get; set; }

                /// <summary>
                /// <para>Specifies whether to serve stale cache. When enabled, edge nodes can use cached stale files to respond to user requests if the origin server is unavailable. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>on: Enabled.</description></item>
                /// <item><description>off: Disabled.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>on</para>
                /// </summary>
                [NameInMap("ServeStale")]
                [Validation(Required=false)]
                public string ServeStale { get; set; }

                /// <summary>
                /// <para>Specifies whether to sort query strings for caching. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>on: Enabled.</description></item>
                /// <item><description>off: Disabled.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>on</para>
                /// </summary>
                [NameInMap("SortQueryStringForCache")]
                [Validation(Required=false)]
                public string SortQueryStringForCache { get; set; }

                /// <summary>
                /// <para>Specifies whether to include the type of the client when generating cache keys. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>on: Enabled.</description></item>
                /// <item><description>off: shutdown.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>on</para>
                /// </summary>
                [NameInMap("UserDeviceType")]
                [Validation(Required=false)]
                public string UserDeviceType { get; set; }

                /// <summary>
                /// <para>Specifies whether to include the client geographic location when generating cache keys. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>on: Enabled.</description></item>
                /// <item><description>off: Disabled.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>on</para>
                /// </summary>
                [NameInMap("UserGeo")]
                [Validation(Required=false)]
                public string UserGeo { get; set; }

                /// <summary>
                /// <para>Specifies whether to include the client language type when generating cache keys. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>on: Enabled.</description></item>
                /// <item><description>off: Disabled.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>on</para>
                /// </summary>
                [NameInMap("UserLanguage")]
                [Validation(Required=false)]
                public string UserLanguage { get; set; }

            }

            /// <summary>
            /// <para>The cache tags. When you use the cache tag-based refresh feature, this parameter specifies the name of the CacheTag carried in the origin server response.</para>
            /// </summary>
            [NameInMap("CacheTags")]
            [Validation(Required=false)]
            public List<ListSiteFunctionsResponseBodyConfigsCacheTags> CacheTags { get; set; }
            public class ListSiteFunctionsResponseBodyConfigsCacheTags : TeaModel {
                /// <summary>
                /// <para>Specifies whether to ignore case sensitivity. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>on: Enabled.</description></item>
                /// <item><description>off: Disabled.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>on</para>
                /// </summary>
                [NameInMap("CaseInsensitive")]
                [Validation(Required=false)]
                public string CaseInsensitive { get; set; }

                /// <summary>
                /// <para>The configuration ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>352816096987136</para>
                /// </summary>
                [NameInMap("ConfigId")]
                [Validation(Required=false)]
                public long? ConfigId { get; set; }

                /// <summary>
                /// <para>The execution sequence of the rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("Sequence")]
                [Validation(Required=false)]
                public string Sequence { get; set; }

                /// <summary>
                /// <para>The custom CacheTag name.</para>
                /// 
                /// <b>Example:</b>
                /// <para>example</para>
                /// </summary>
                [NameInMap("TagName")]
                [Validation(Required=false)]
                public string TagName { get; set; }

            }

            /// <summary>
            /// <para>The CNAME flattening feature.</para>
            /// </summary>
            [NameInMap("CnameFlattening")]
            [Validation(Required=false)]
            public List<ListSiteFunctionsResponseBodyConfigsCnameFlattening> CnameFlattening { get; set; }
            public class ListSiteFunctionsResponseBodyConfigsCnameFlattening : TeaModel {
                /// <summary>
                /// <para>The configuration ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>245523334529026</para>
                /// </summary>
                [NameInMap("ConfigId")]
                [Validation(Required=false)]
                public long? ConfigId { get; set; }

                /// <summary>
                /// <para>The flattening mode. Default value: flatten_at_root. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>flatten_all: Flatten all.</description></item>
                /// <item><description>flatten_at_root: Flatten only the root domain.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>flatten_all</para>
                /// </summary>
                [NameInMap("FlattenMode")]
                [Validation(Required=false)]
                public string FlattenMode { get; set; }

                /// <summary>
                /// <para>The execution sequence of the rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("Sequence")]
                [Validation(Required=false)]
                public string Sequence { get; set; }

            }

            /// <summary>
            /// <para>The compression rules.</para>
            /// </summary>
            [NameInMap("CompressionRules")]
            [Validation(Required=false)]
            public List<ListSiteFunctionsResponseBodyConfigsCompressionRules> CompressionRules { get; set; }
            public class ListSiteFunctionsResponseBodyConfigsCompressionRules : TeaModel {
                /// <summary>
                /// <para>Specifies whether to enable Brotli compression. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>on: Enabled.</description></item>
                /// <item><description>off: Disabled.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>on</para>
                /// </summary>
                [NameInMap("Brotli")]
                [Validation(Required=false)]
                public string Brotli { get; set; }

                /// <summary>
                /// <para>The configuration ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>352816096987136</para>
                /// </summary>
                [NameInMap("ConfigId")]
                [Validation(Required=false)]
                public long? ConfigId { get; set; }

                /// <summary>
                /// <para>Specifies whether to enable Gzip compression. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>on: Enabled.</description></item>
                /// <item><description>off: Disabled.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>on</para>
                /// </summary>
                [NameInMap("Gzip")]
                [Validation(Required=false)]
                public string Gzip { get; set; }

                /// <summary>
                /// <para>The content of the rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>(http.host eq &quot;video.example.com&quot;)</para>
                /// </summary>
                [NameInMap("Rule")]
                [Validation(Required=false)]
                public string Rule { get; set; }

                /// <summary>
                /// <para>Specifies whether the rule is enabled. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>on: Enabled.</description></item>
                /// <item><description>off: Disabled.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>on</para>
                /// </summary>
                [NameInMap("RuleEnable")]
                [Validation(Required=false)]
                public string RuleEnable { get; set; }

                /// <summary>
                /// <para>The name of the rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>rule_example</para>
                /// </summary>
                [NameInMap("RuleName")]
                [Validation(Required=false)]
                public string RuleName { get; set; }

                /// <summary>
                /// <para>The execution sequence of the rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("Sequence")]
                [Validation(Required=false)]
                public string Sequence { get; set; }

                /// <summary>
                /// <para>Specifies whether to enable Zstd compression. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>on: Enabled.</description></item>
                /// <item><description>off: Disabled.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>on</para>
                /// </summary>
                [NameInMap("Zstd")]
                [Validation(Required=false)]
                public string Zstd { get; set; }

            }

            /// <summary>
            /// <para>The network optimization configuration for the Chinese mainland.</para>
            /// </summary>
            [NameInMap("CrossBorderOptimization")]
            [Validation(Required=false)]
            public List<ListSiteFunctionsResponseBodyConfigsCrossBorderOptimization> CrossBorderOptimization { get; set; }
            public class ListSiteFunctionsResponseBodyConfigsCrossBorderOptimization : TeaModel {
                /// <summary>
                /// <para>The configuration ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>245523334529026</para>
                /// </summary>
                [NameInMap("ConfigId")]
                [Validation(Required=false)]
                public long? ConfigId { get; set; }

                /// <summary>
                /// <para>Specifies whether to enable network access optimization for the Chinese mainland. Default value: off. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>on: Enabled.</description></item>
                /// <item><description>off: Disabled.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>on</para>
                /// </summary>
                [NameInMap("Enable")]
                [Validation(Required=false)]
                public string Enable { get; set; }

                /// <summary>
                /// <para>The execution sequence of the rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("Sequence")]
                [Validation(Required=false)]
                public string Sequence { get; set; }

            }

            /// <summary>
            /// <para>The custom response code configurations.</para>
            /// </summary>
            [NameInMap("CustomResponseCode")]
            [Validation(Required=false)]
            public List<ListSiteFunctionsResponseBodyConfigsCustomResponseCode> CustomResponseCode { get; set; }
            public class ListSiteFunctionsResponseBodyConfigsCustomResponseCode : TeaModel {
                /// <summary>
                /// <para>The configuration ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>457325144242176</para>
                /// </summary>
                [NameInMap("ConfigId")]
                [Validation(Required=false)]
                public long? ConfigId { get; set; }

                /// <summary>
                /// <para>The response page.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("PageId")]
                [Validation(Required=false)]
                public string PageId { get; set; }

                /// <summary>
                /// <para>The response code.</para>
                /// 
                /// <b>Example:</b>
                /// <para>200</para>
                /// </summary>
                [NameInMap("ReturnCode")]
                [Validation(Required=false)]
                public string ReturnCode { get; set; }

                /// <summary>
                /// <para>The content of the rule. A conditional expression is used to match user requests. You do not need to specify this parameter when you add a global configuration. This parameter applies to the following scenarios:</para>
                /// <list type="bullet">
                /// <item><description>Match all incoming requests: Set the value to true.</description></item>
                /// <item><description>Match specific requests: Set the value to a custom expression, such as (http.host eq &quot;video.example.com&quot;).</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>(http.host eq &quot;video.example.com&quot;)</para>
                /// </summary>
                [NameInMap("Rule")]
                [Validation(Required=false)]
                public string Rule { get; set; }

                /// <summary>
                /// <para>Specifies whether to enable the rule. You do not need to specify this parameter when you add a global configuration. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>on: Enabled.</description></item>
                /// <item><description>off: Disabled.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>on</para>
                /// </summary>
                [NameInMap("RuleEnable")]
                [Validation(Required=false)]
                public string RuleEnable { get; set; }

                /// <summary>
                /// <para>The name of the rule. You do not need to specify this parameter when you add a global configuration.</para>
                /// 
                /// <b>Example:</b>
                /// <para>rule_example</para>
                /// </summary>
                [NameInMap("RuleName")]
                [Validation(Required=false)]
                public string RuleName { get; set; }

                /// <summary>
                /// <para>The execution sequence of the rule. A smaller value indicates a higher priority.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("Sequence")]
                [Validation(Required=false)]
                public string Sequence { get; set; }

            }

            /// <summary>
            /// <para>The development mode configuration.</para>
            /// </summary>
            [NameInMap("DevelopmentMode")]
            [Validation(Required=false)]
            public List<ListSiteFunctionsResponseBodyConfigsDevelopmentMode> DevelopmentMode { get; set; }
            public class ListSiteFunctionsResponseBodyConfigsDevelopmentMode : TeaModel {
                /// <summary>
                /// <para>The configuration ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>352816096987136</para>
                /// </summary>
                [NameInMap("ConfigId")]
                [Validation(Required=false)]
                public long? ConfigId { get; set; }

                /// <summary>
                /// <para>Specifies whether to enable the feature. Default value: off. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>on: Enabled.</description></item>
                /// <item><description>off: Disabled.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>on</para>
                /// </summary>
                [NameInMap("Enable")]
                [Validation(Required=false)]
                public string Enable { get; set; }

                /// <summary>
                /// <para>The execution sequence of the rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("Sequence")]
                [Validation(Required=false)]
                public string Sequence { get; set; }

            }

            /// <summary>
            /// <para>The error code redirection rules.</para>
            /// </summary>
            [NameInMap("ErrorPagesRedirects")]
            [Validation(Required=false)]
            public List<ListSiteFunctionsResponseBodyConfigsErrorPagesRedirects> ErrorPagesRedirects { get; set; }
            public class ListSiteFunctionsResponseBodyConfigsErrorPagesRedirects : TeaModel {
                /// <summary>
                /// <para>The configuration ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>473117342636032</para>
                /// </summary>
                [NameInMap("ConfigId")]
                [Validation(Required=false)]
                public long? ConfigId { get; set; }

                /// <summary>
                /// <para>The error code redirection configurations.</para>
                /// </summary>
                [NameInMap("ErrorPagesRedirect")]
                [Validation(Required=false)]
                public List<ListSiteFunctionsResponseBodyConfigsErrorPagesRedirectsErrorPagesRedirect> ErrorPagesRedirect { get; set; }
                public class ListSiteFunctionsResponseBodyConfigsErrorPagesRedirectsErrorPagesRedirect : TeaModel {
                    /// <summary>
                    /// <para>The HTTP status code used by the edge node to respond to the client with a redirect URL. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>400</description></item>
                    /// <item><description>403</description></item>
                    /// <item><description>404</description></item>
                    /// <item><description>405</description></item>
                    /// <item><description>414</description></item>
                    /// <item><description>416</description></item>
                    /// <item><description>500</description></item>
                    /// <item><description>501</description></item>
                    /// <item><description>502</description></item>
                    /// <item><description>503</description></item>
                    /// <item><description>504</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>400</para>
                    /// </summary>
                    [NameInMap("StatusCode")]
                    [Validation(Required=false)]
                    public string StatusCode { get; set; }

                    /// <summary>
                    /// <para>The destination URL after redirection.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para><a href="http://example.com/test">http://example.com/test</a></para>
                    /// </summary>
                    [NameInMap("TargetURL")]
                    [Validation(Required=false)]
                    public string TargetURL { get; set; }

                }

                /// <summary>
                /// <para>The content of the rule. A conditional expression is used to match user requests. You do not need to specify this parameter when you add a global configuration. This parameter applies to the following scenarios:</para>
                /// <list type="bullet">
                /// <item><description>Match all incoming requests: Set the value to true.</description></item>
                /// <item><description>Match specific requests: Set the value to a custom expression, such as (http.host eq &quot;video.example.com&quot;).</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>(http.host eq &quot;video.example.com&quot;)</para>
                /// </summary>
                [NameInMap("Rule")]
                [Validation(Required=false)]
                public string Rule { get; set; }

                /// <summary>
                /// <para>Specifies whether to enable the rule. You do not need to specify this parameter when you add a global configuration. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>on: Enabled.</description></item>
                /// <item><description>off: Disabled.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>on</para>
                /// </summary>
                [NameInMap("RuleEnable")]
                [Validation(Required=false)]
                public string RuleEnable { get; set; }

                /// <summary>
                /// <para>The name of the rule. You do not need to specify this parameter when you add a global configuration.</para>
                /// 
                /// <b>Example:</b>
                /// <para>rule_example</para>
                /// </summary>
                [NameInMap("RuleName")]
                [Validation(Required=false)]
                public string RuleName { get; set; }

                /// <summary>
                /// <para>The execution sequence of the rule. A smaller value indicates a higher priority.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("Sequence")]
                [Validation(Required=false)]
                public string Sequence { get; set; }

            }

            /// <summary>
            /// <para>The HTTP incoming request header modification rules.</para>
            /// </summary>
            [NameInMap("HttpIncomingRequestHeaderModificationRules")]
            [Validation(Required=false)]
            public List<ListSiteFunctionsResponseBodyConfigsHttpIncomingRequestHeaderModificationRules> HttpIncomingRequestHeaderModificationRules { get; set; }
            public class ListSiteFunctionsResponseBodyConfigsHttpIncomingRequestHeaderModificationRules : TeaModel {
                /// <summary>
                /// <para>The configuration ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>430893999331328</para>
                /// </summary>
                [NameInMap("ConfigId")]
                [Validation(Required=false)]
                public long? ConfigId { get; set; }

                /// <summary>
                /// <para>The HTTP request header modifications. You can add, delete, or modify request headers.</para>
                /// </summary>
                [NameInMap("RequestHeaderModification")]
                [Validation(Required=false)]
                public List<ListSiteFunctionsResponseBodyConfigsHttpIncomingRequestHeaderModificationRulesRequestHeaderModification> RequestHeaderModification { get; set; }
                public class ListSiteFunctionsResponseBodyConfigsHttpIncomingRequestHeaderModificationRulesRequestHeaderModification : TeaModel {
                    /// <summary>
                    /// <para>The name of the request header.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>headername</para>
                    /// </summary>
                    [NameInMap("Name")]
                    [Validation(Required=false)]
                    public string Name { get; set; }

                    /// <summary>
                    /// <para>The operation type. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>add: Adds a header.</description></item>
                    /// <item><description>del: Deletes a header.</description></item>
                    /// <item><description>modify: Modifies a header.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>add</para>
                    /// </summary>
                    [NameInMap("Operation")]
                    [Validation(Required=false)]
                    public string Operation { get; set; }

                    /// <summary>
                    /// <para>The value of the request header.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>headervalue</para>
                    /// </summary>
                    [NameInMap("Value")]
                    [Validation(Required=false)]
                    public string Value { get; set; }

                }

                /// <summary>
                /// <para>The content of the rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>http.host eq &quot;videoo.example.com&quot;</para>
                /// </summary>
                [NameInMap("Rule")]
                [Validation(Required=false)]
                public string Rule { get; set; }

                /// <summary>
                /// <para>Specifies whether the rule is enabled. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>on: Enabled.</description></item>
                /// <item><description>off: Disabled.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>on</para>
                /// </summary>
                [NameInMap("RuleEnable")]
                [Validation(Required=false)]
                public string RuleEnable { get; set; }

                /// <summary>
                /// <para>The name of the rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>rule_example</para>
                /// </summary>
                [NameInMap("RuleName")]
                [Validation(Required=false)]
                public string RuleName { get; set; }

                /// <summary>
                /// <para>The execution sequence of the rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("Sequence")]
                [Validation(Required=false)]
                public string Sequence { get; set; }

            }

            /// <summary>
            /// <para>The rules for modifying inbound response headers.</para>
            /// </summary>
            [NameInMap("HttpIncomingResponseHeaderModificationRules")]
            [Validation(Required=false)]
            public List<ListSiteFunctionsResponseBodyConfigsHttpIncomingResponseHeaderModificationRules> HttpIncomingResponseHeaderModificationRules { get; set; }
            public class ListSiteFunctionsResponseBodyConfigsHttpIncomingResponseHeaderModificationRules : TeaModel {
                /// <summary>
                /// <para>The configuration ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>430893999331328</para>
                /// </summary>
                [NameInMap("ConfigId")]
                [Validation(Required=false)]
                public long? ConfigId { get; set; }

                /// <summary>
                /// <para>The HTTP response header modifications. You can add, delete, or modify response headers.</para>
                /// </summary>
                [NameInMap("ResponseHeaderModification")]
                [Validation(Required=false)]
                public List<ListSiteFunctionsResponseBodyConfigsHttpIncomingResponseHeaderModificationRulesResponseHeaderModification> ResponseHeaderModification { get; set; }
                public class ListSiteFunctionsResponseBodyConfigsHttpIncomingResponseHeaderModificationRulesResponseHeaderModification : TeaModel {
                    /// <summary>
                    /// <para>The name of the response header.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>headername</para>
                    /// </summary>
                    [NameInMap("Name")]
                    [Validation(Required=false)]
                    public string Name { get; set; }

                    /// <summary>
                    /// <para>The operation type. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>add: Adds a header.</description></item>
                    /// <item><description>del: Deletes a header.</description></item>
                    /// <item><description>modify: Modifies a header.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>add</para>
                    /// </summary>
                    [NameInMap("Operation")]
                    [Validation(Required=false)]
                    public string Operation { get; set; }

                    /// <summary>
                    /// <para>The value of the response header.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>headervalue</para>
                    /// </summary>
                    [NameInMap("Value")]
                    [Validation(Required=false)]
                    public string Value { get; set; }

                }

                /// <summary>
                /// <para>The content of the rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>(http.host eq &quot;video.example.com&quot;)</para>
                /// </summary>
                [NameInMap("Rule")]
                [Validation(Required=false)]
                public string Rule { get; set; }

                /// <summary>
                /// <para>Specifies whether the rule is enabled. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>on: Enabled.</description></item>
                /// <item><description>off: Disabled.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>on</para>
                /// </summary>
                [NameInMap("RuleEnable")]
                [Validation(Required=false)]
                public string RuleEnable { get; set; }

                /// <summary>
                /// <para>The name of the rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>rule_example</para>
                /// </summary>
                [NameInMap("RuleName")]
                [Validation(Required=false)]
                public string RuleName { get; set; }

                /// <summary>
                /// <para>The execution sequence of the rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("Sequence")]
                [Validation(Required=false)]
                public string Sequence { get; set; }

            }

            /// <summary>
            /// <para>The HTTP request header modification rules.</para>
            /// </summary>
            [NameInMap("HttpRequestHeaderModificationRules")]
            [Validation(Required=false)]
            public List<ListSiteFunctionsResponseBodyConfigsHttpRequestHeaderModificationRules> HttpRequestHeaderModificationRules { get; set; }
            public class ListSiteFunctionsResponseBodyConfigsHttpRequestHeaderModificationRules : TeaModel {
                /// <summary>
                /// <para>The configuration ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>352816096987136</para>
                /// </summary>
                [NameInMap("ConfigId")]
                [Validation(Required=false)]
                public long? ConfigId { get; set; }

                /// <summary>
                /// <para>The HTTP request header modifications. You can add, delete, or modify request headers.</para>
                /// 
                /// <b>Example:</b>
                /// <para>[{&quot;operation&quot;:&quot;add&quot;,&quot;name&quot;:&quot;header_example_add&quot;,&quot;value&quot;:&quot;value_exapme_add&quot;},{&quot;operation&quot;:&quot;del&quot;,&quot;name&quot;:&quot;header_example_delete&quot;,&quot;value&quot;:&quot;value_exapme_delete&quot;},{&quot;operation&quot;:&quot;modify&quot;,&quot;name&quot;:&quot;header_example_update&quot;,&quot;value&quot;:&quot;value_exapme_example&quot;}]</para>
                /// </summary>
                [NameInMap("RequestHeaderModification")]
                [Validation(Required=false)]
                public List<ListSiteFunctionsResponseBodyConfigsHttpRequestHeaderModificationRulesRequestHeaderModification> RequestHeaderModification { get; set; }
                public class ListSiteFunctionsResponseBodyConfigsHttpRequestHeaderModificationRulesRequestHeaderModification : TeaModel {
                    /// <summary>
                    /// <para>The name of the request header.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>headername</para>
                    /// </summary>
                    [NameInMap("Name")]
                    [Validation(Required=false)]
                    public string Name { get; set; }

                    /// <summary>
                    /// <para>The operation type. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>add: Adds a header.</description></item>
                    /// <item><description>del: Deletes a header.</description></item>
                    /// <item><description>modify: Modifies a header.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>add</para>
                    /// </summary>
                    [NameInMap("Operation")]
                    [Validation(Required=false)]
                    public string Operation { get; set; }

                    /// <summary>
                    /// <para>The value of the request header.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>headervalue</para>
                    /// </summary>
                    [NameInMap("Value")]
                    [Validation(Required=false)]
                    public string Value { get; set; }

                }

                /// <summary>
                /// <para>The content of the rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>(http.host eq &quot;video.example.com&quot;)</para>
                /// </summary>
                [NameInMap("Rule")]
                [Validation(Required=false)]
                public string Rule { get; set; }

                /// <summary>
                /// <para>Specifies whether the rule is enabled. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>on: Enabled.</description></item>
                /// <item><description>off: Disabled.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>on</para>
                /// </summary>
                [NameInMap("RuleEnable")]
                [Validation(Required=false)]
                public string RuleEnable { get; set; }

                /// <summary>
                /// <para>The name of the rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>rule_example</para>
                /// </summary>
                [NameInMap("RuleName")]
                [Validation(Required=false)]
                public string RuleName { get; set; }

                /// <summary>
                /// <para>The execution sequence of the rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("Sequence")]
                [Validation(Required=false)]
                public string Sequence { get; set; }

            }

            /// <summary>
            /// <para>The HTTP response header modification rules.</para>
            /// </summary>
            [NameInMap("HttpResponseHeaderModificationRules")]
            [Validation(Required=false)]
            public List<ListSiteFunctionsResponseBodyConfigsHttpResponseHeaderModificationRules> HttpResponseHeaderModificationRules { get; set; }
            public class ListSiteFunctionsResponseBodyConfigsHttpResponseHeaderModificationRules : TeaModel {
                /// <summary>
                /// <para>The configuration ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>352816096987136</para>
                /// </summary>
                [NameInMap("ConfigId")]
                [Validation(Required=false)]
                public long? ConfigId { get; set; }

                /// <summary>
                /// <para>The HTTP response header modifications. You can add, delete, or modify response headers.</para>
                /// 
                /// <b>Example:</b>
                /// <para>[{&quot;operation&quot;:&quot;add&quot;,&quot;name&quot;:&quot;header_example_add&quot;,&quot;value&quot;:&quot;value_exapme_add&quot;},{&quot;operation&quot;:&quot;del&quot;,&quot;name&quot;:&quot;header_example_delete&quot;,&quot;value&quot;:&quot;value_exapme_delete&quot;},{&quot;operation&quot;:&quot;modify&quot;,&quot;name&quot;:&quot;header_example_update&quot;,&quot;value&quot;:&quot;value_exapme_example&quot;}]</para>
                /// </summary>
                [NameInMap("ResponseHeaderModification")]
                [Validation(Required=false)]
                public List<ListSiteFunctionsResponseBodyConfigsHttpResponseHeaderModificationRulesResponseHeaderModification> ResponseHeaderModification { get; set; }
                public class ListSiteFunctionsResponseBodyConfigsHttpResponseHeaderModificationRulesResponseHeaderModification : TeaModel {
                    /// <summary>
                    /// <para>The name of the response header.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>headername</para>
                    /// </summary>
                    [NameInMap("Name")]
                    [Validation(Required=false)]
                    public string Name { get; set; }

                    /// <summary>
                    /// <para>The operation type. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>add: Adds a header.</description></item>
                    /// <item><description>del: Deletes a header.</description></item>
                    /// <item><description>modify: Modifies a header.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>add</para>
                    /// </summary>
                    [NameInMap("Operation")]
                    [Validation(Required=false)]
                    public string Operation { get; set; }

                    /// <summary>
                    /// <para>The value of the response header.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>headervalue</para>
                    /// </summary>
                    [NameInMap("Value")]
                    [Validation(Required=false)]
                    public string Value { get; set; }

                }

                /// <summary>
                /// <para>The content of the rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>(http.host eq &quot;video.example.com&quot;)</para>
                /// </summary>
                [NameInMap("Rule")]
                [Validation(Required=false)]
                public string Rule { get; set; }

                /// <summary>
                /// <para>Specifies whether the rule is enabled. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>on: Enabled.</description></item>
                /// <item><description>off: Disabled.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>on</para>
                /// </summary>
                [NameInMap("RuleEnable")]
                [Validation(Required=false)]
                public string RuleEnable { get; set; }

                /// <summary>
                /// <para>The name of the rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>rule_example</para>
                /// </summary>
                [NameInMap("RuleName")]
                [Validation(Required=false)]
                public string RuleName { get; set; }

                /// <summary>
                /// <para>The execution sequence of the rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("Sequence")]
                [Validation(Required=false)]
                public string Sequence { get; set; }

            }

            /// <summary>
            /// <para>The HTTPS application configuration.</para>
            /// </summary>
            [NameInMap("HttpsApplicationConfiguration")]
            [Validation(Required=false)]
            public List<ListSiteFunctionsResponseBodyConfigsHttpsApplicationConfiguration> HttpsApplicationConfiguration { get; set; }
            public class ListSiteFunctionsResponseBodyConfigsHttpsApplicationConfiguration : TeaModel {
                /// <summary>
                /// <para>Specifies whether to enable the Alt-Svc feature. Default value: off. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>on: Enabled.</description></item>
                /// <item><description>off: Disabled.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>on</para>
                /// </summary>
                [NameInMap("AltSvc")]
                [Validation(Required=false)]
                public string AltSvc { get; set; }

                /// <summary>
                /// <para>Specifies whether the Alt-Svc header includes the clear parameter. Default value: off. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>on: Enabled.</description></item>
                /// <item><description>off: Disabled.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>on</para>
                /// </summary>
                [NameInMap("AltSvcClear")]
                [Validation(Required=false)]
                public string AltSvcClear { get; set; }

                /// <summary>
                /// <para>The validity period of Alt-Svc, in seconds. Default value: 86400.</para>
                /// 
                /// <b>Example:</b>
                /// <para>86400</para>
                /// </summary>
                [NameInMap("AltSvcMa")]
                [Validation(Required=false)]
                public string AltSvcMa { get; set; }

                /// <summary>
                /// <para>Specifies whether the Alt-Svc header includes the persist parameter. Default value: off. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>on: Enabled.</description></item>
                /// <item><description>off: Disabled.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>on</para>
                /// </summary>
                [NameInMap("AltSvcPersist")]
                [Validation(Required=false)]
                public string AltSvcPersist { get; set; }

                /// <summary>
                /// <para>The configuration ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>391240445274112</para>
                /// </summary>
                [NameInMap("ConfigId")]
                [Validation(Required=false)]
                public long? ConfigId { get; set; }

                /// <summary>
                /// <para>Specifies whether to enable HSTS. Default value: off. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>on: Enabled.</description></item>
                /// <item><description>off: Disabled.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>on</para>
                /// </summary>
                [NameInMap("Hsts")]
                [Validation(Required=false)]
                public string Hsts { get; set; }

                /// <summary>
                /// <para>Specifies whether to include subdomains in HSTS. Default value: off. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>on: Enabled.</description></item>
                /// <item><description>off: Disabled.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>on</para>
                /// </summary>
                [NameInMap("HstsIncludeSubdomains")]
                [Validation(Required=false)]
                public string HstsIncludeSubdomains { get; set; }

                /// <summary>
                /// <para>The expiration time of HSTS, in seconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>3600</para>
                /// </summary>
                [NameInMap("HstsMaxAge")]
                [Validation(Required=false)]
                public string HstsMaxAge { get; set; }

                /// <summary>
                /// <para>Specifies whether to enable HSTS preload. Default value: off. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>on: Enabled.</description></item>
                /// <item><description>off: Disabled.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>on</para>
                /// </summary>
                [NameInMap("HstsPreload")]
                [Validation(Required=false)]
                public string HstsPreload { get; set; }

                /// <summary>
                /// <para>Specifies whether to force HTTPS. Default value: off. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><para>on: Enabled.</para>
                /// </description></item>
                /// <item><description><para>off: Disabled.</para>
                /// </description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>on</para>
                /// </summary>
                [NameInMap("HttpsForce")]
                [Validation(Required=false)]
                public string HttpsForce { get; set; }

                /// <summary>
                /// <para>The HTTP status code for forced HTTPS redirection. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>301</description></item>
                /// <item><description>302</description></item>
                /// <item><description>307</description></item>
                /// <item><description>308</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>301</para>
                /// </summary>
                [NameInMap("HttpsForceCode")]
                [Validation(Required=false)]
                public string HttpsForceCode { get; set; }

                /// <summary>
                /// <para>The content of the rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>(http.host eq &quot;video.example.com&quot;)</para>
                /// </summary>
                [NameInMap("Rule")]
                [Validation(Required=false)]
                public string Rule { get; set; }

                /// <summary>
                /// <para>Specifies whether to enable the rule. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>on: Enabled.</description></item>
                /// <item><description>off: Disabled.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>on</para>
                /// </summary>
                [NameInMap("RuleEnable")]
                [Validation(Required=false)]
                public string RuleEnable { get; set; }

                /// <summary>
                /// <para>The name of the rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>rule_example</para>
                /// </summary>
                [NameInMap("RuleName")]
                [Validation(Required=false)]
                public string RuleName { get; set; }

                /// <summary>
                /// <para>The execution sequence of the rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("Sequence")]
                [Validation(Required=false)]
                public string Sequence { get; set; }

            }

            /// <summary>
            /// <para>The basic HTTPS configuration.</para>
            /// </summary>
            [NameInMap("HttpsBasicConfiguration")]
            [Validation(Required=false)]
            public List<ListSiteFunctionsResponseBodyConfigsHttpsBasicConfiguration> HttpsBasicConfiguration { get; set; }
            public class ListSiteFunctionsResponseBodyConfigsHttpsBasicConfiguration : TeaModel {
                /// <summary>
                /// <para>The custom cipher suite. This parameter specifies the specific encryption algorithm selected when CiphersuiteGroup is set to custom.</para>
                /// 
                /// <b>Example:</b>
                /// <para>TLS_ECDHE_ECDSA_WITH_CHACHA20_POLY1305_SHA256</para>
                /// </summary>
                [NameInMap("Ciphersuite")]
                [Validation(Required=false)]
                public string Ciphersuite { get; set; }

                /// <summary>
                /// <para>The cipher suite group. Default value: all. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>all: All cipher suites.</description></item>
                /// <item><description>strict: Strict cipher suites.</description></item>
                /// <item><description>custom: Custom cipher suites.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>all</para>
                /// </summary>
                [NameInMap("CiphersuiteGroup")]
                [Validation(Required=false)]
                public string CiphersuiteGroup { get; set; }

                /// <summary>
                /// <para>The configuration ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>391380266602496</para>
                /// </summary>
                [NameInMap("ConfigId")]
                [Validation(Required=false)]
                public long? ConfigId { get; set; }

                /// <summary>
                /// <para>Specifies whether to enable HTTP/2. Default value: on. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>on: Enabled.</description></item>
                /// <item><description>off: Disabled.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>on</para>
                /// </summary>
                [NameInMap("Http2")]
                [Validation(Required=false)]
                public string Http2 { get; set; }

                /// <summary>
                /// <para>Specifies whether to enable HTTP/3. Default value: on. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>on: Enabled.</description></item>
                /// <item><description>off: Disabled.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>on</para>
                /// </summary>
                [NameInMap("Http3")]
                [Validation(Required=false)]
                public string Http3 { get; set; }

                /// <summary>
                /// <para>Specifies whether to enable HTTPS. Default value: on. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><para>on: Enabled.</para>
                /// </description></item>
                /// <item><description><para>off: Disabled.</para>
                /// </description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>on</para>
                /// </summary>
                [NameInMap("Https")]
                [Validation(Required=false)]
                public string Https { get; set; }

                /// <summary>
                /// <para>Specifies whether to enable OCSP stapling. Default value: off. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>on: Enabled.</description></item>
                /// <item><description>off: Disabled.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>on</para>
                /// </summary>
                [NameInMap("OcspStapling")]
                [Validation(Required=false)]
                public string OcspStapling { get; set; }

                /// <summary>
                /// <para>The matching rule content.</para>
                /// 
                /// <b>Example:</b>
                /// <para>(http.host eq &quot;video.example.com&quot;)</para>
                /// </summary>
                [NameInMap("Rule")]
                [Validation(Required=false)]
                public string Rule { get; set; }

                /// <summary>
                /// <para>Specifies whether the rule is enabled. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>on: Enabled.</description></item>
                /// <item><description>off: Disabled.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>on</para>
                /// </summary>
                [NameInMap("RuleEnable")]
                [Validation(Required=false)]
                public string RuleEnable { get; set; }

                /// <summary>
                /// <para>The name of the rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>rule_example</para>
                /// </summary>
                [NameInMap("RuleName")]
                [Validation(Required=false)]
                public string RuleName { get; set; }

                /// <summary>
                /// <para>The execution sequence of the rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("Sequence")]
                [Validation(Required=false)]
                public string Sequence { get; set; }

                /// <summary>
                /// <para>Specifies whether to enable TLS 1.0. Default value: off. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>on: Enabled.</description></item>
                /// <item><description>off: Disabled.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>on</para>
                /// </summary>
                [NameInMap("Tls10")]
                [Validation(Required=false)]
                public string Tls10 { get; set; }

                /// <summary>
                /// <para>Specifies whether to enable TLS 1.1. Default value: on. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>on: Enabled.</description></item>
                /// <item><description>off: Disabled.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>on</para>
                /// </summary>
                [NameInMap("Tls11")]
                [Validation(Required=false)]
                public string Tls11 { get; set; }

                /// <summary>
                /// <para>Specifies whether to enable TLS 1.2. Default value: on. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>on: Enabled.</description></item>
                /// <item><description>off: Disabled.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>on</para>
                /// </summary>
                [NameInMap("Tls12")]
                [Validation(Required=false)]
                public string Tls12 { get; set; }

                /// <summary>
                /// <para>Specifies whether to enable TLS 1.3. Default value: on. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>on: Enabled.</description></item>
                /// <item><description>off: Disabled.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>on</para>
                /// </summary>
                [NameInMap("Tls13")]
                [Validation(Required=false)]
                public string Tls13 { get; set; }

            }

            /// <summary>
            /// <para>The image transformation configuration.</para>
            /// </summary>
            [NameInMap("ImageTransform")]
            [Validation(Required=false)]
            public List<ListSiteFunctionsResponseBodyConfigsImageTransform> ImageTransform { get; set; }
            public class ListSiteFunctionsResponseBodyConfigsImageTransform : TeaModel {
                /// <summary>
                /// <para>The adaptive AVIF configuration.</para>
                /// 
                /// <b>Example:</b>
                /// <para>on</para>
                /// </summary>
                [NameInMap("AutoAvif")]
                [Validation(Required=false)]
                public string AutoAvif { get; set; }

                /// <summary>
                /// <para>The adaptive WebP configuration.</para>
                /// 
                /// <b>Example:</b>
                /// <para>on</para>
                /// </summary>
                [NameInMap("AutoWebp")]
                [Validation(Required=false)]
                public string AutoWebp { get; set; }

                /// <summary>
                /// <para>The configuration ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>352816096987136</para>
                /// </summary>
                [NameInMap("ConfigId")]
                [Validation(Required=false)]
                public long? ConfigId { get; set; }

                /// <summary>
                /// <para>Specifies whether to enable image transformation. Default value: off. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>on: Enabled.</description></item>
                /// <item><description>off: Disabled.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>off</para>
                /// </summary>
                [NameInMap("Enable")]
                [Validation(Required=false)]
                public string Enable { get; set; }

                /// <summary>
                /// <para>The content of the rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>(http.host eq &quot;video.example.com&quot;)</para>
                /// </summary>
                [NameInMap("Rule")]
                [Validation(Required=false)]
                public string Rule { get; set; }

                /// <summary>
                /// <para>Specifies whether the rule is enabled. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>on: Enabled.</description></item>
                /// <item><description>off: Disabled.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>on</para>
                /// </summary>
                [NameInMap("RuleEnable")]
                [Validation(Required=false)]
                public string RuleEnable { get; set; }

                /// <summary>
                /// <para>The name of the rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>rule_example</para>
                /// </summary>
                [NameInMap("RuleName")]
                [Validation(Required=false)]
                public string RuleName { get; set; }

                /// <summary>
                /// <para>The execution sequence of the rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("Sequence")]
                [Validation(Required=false)]
                public string Sequence { get; set; }

            }

            /// <summary>
            /// <para>The IPv6 configuration.</para>
            /// </summary>
            [NameInMap("Ipv6")]
            [Validation(Required=false)]
            public List<ListSiteFunctionsResponseBodyConfigsIpv6> Ipv6 { get; set; }
            public class ListSiteFunctionsResponseBodyConfigsIpv6 : TeaModel {
                /// <summary>
                /// <para>The configuration ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>352816096987136</para>
                /// </summary>
                [NameInMap("ConfigId")]
                [Validation(Required=false)]
                public long? ConfigId { get; set; }

                /// <summary>
                /// <para>Specifies whether IPv6 is enabled. Default value: on. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>on: Enabled.</description></item>
                /// <item><description>off: Disabled.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>on</para>
                /// </summary>
                [NameInMap("Enable")]
                [Validation(Required=false)]
                public string Enable { get; set; }

                /// <summary>
                /// <para>The execution sequence of the rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("Sequence")]
                [Validation(Required=false)]
                public string Sequence { get; set; }

            }

            /// <summary>
            /// <para>The managed transforms.</para>
            /// </summary>
            [NameInMap("ManagedTransforms")]
            [Validation(Required=false)]
            public List<ListSiteFunctionsResponseBodyConfigsManagedTransforms> ManagedTransforms { get; set; }
            public class ListSiteFunctionsResponseBodyConfigsManagedTransforms : TeaModel {
                /// <summary>
                /// <para>Specifies whether to add the visitor geolocation header. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>on: Enabled.</description></item>
                /// <item><description>off: Disabled.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>on</para>
                /// </summary>
                [NameInMap("AddClientGeolocationHeaders")]
                [Validation(Required=false)]
                public string AddClientGeolocationHeaders { get; set; }

                /// <summary>
                /// <para>Specifies whether to add the &quot;ali-real-client-ip&quot; header that contains the originating IP address of the client. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>on: Enabled.</description></item>
                /// <item><description>off: Disabled.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>on</para>
                /// </summary>
                [NameInMap("AddRealClientIpHeader")]
                [Validation(Required=false)]
                public string AddRealClientIpHeader { get; set; }

                /// <summary>
                /// <para>The configuration ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>352816096987136</para>
                /// </summary>
                [NameInMap("ConfigId")]
                [Validation(Required=false)]
                public long? ConfigId { get; set; }

                /// <summary>
                /// <para>The execution sequence of the rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("Sequence")]
                [Validation(Required=false)]
                public string Sequence { get; set; }

            }

            /// <summary>
            /// <para>The Markdown for Agent feature configurations.</para>
            /// </summary>
            [NameInMap("MarkdownForAgent")]
            [Validation(Required=false)]
            public List<ListSiteFunctionsResponseBodyConfigsMarkdownForAgent> MarkdownForAgent { get; set; }
            public class ListSiteFunctionsResponseBodyConfigsMarkdownForAgent : TeaModel {
                /// <summary>
                /// <para>The configuration ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>352816096987136</para>
                /// </summary>
                [NameInMap("ConfigId")]
                [Validation(Required=false)]
                public long? ConfigId { get; set; }

                /// <summary>
                /// <para>Specifies whether to enable the feature. Valid values: on and off.</para>
                /// 
                /// <b>Example:</b>
                /// <para>on</para>
                /// </summary>
                [NameInMap("Enable")]
                [Validation(Required=false)]
                public string Enable { get; set; }

                /// <summary>
                /// <para>The content of the rule. A conditional expression is used to match requests.</para>
                /// 
                /// <b>Example:</b>
                /// <para>(http.host eq &quot;video.example.com&quot;)</para>
                /// </summary>
                [NameInMap("Rule")]
                [Validation(Required=false)]
                public string Rule { get; set; }

                /// <summary>
                /// <para>Specifies whether to enable the rule. Valid values: on and off.</para>
                /// 
                /// <b>Example:</b>
                /// <para>on</para>
                /// </summary>
                [NameInMap("RuleEnable")]
                [Validation(Required=false)]
                public string RuleEnable { get; set; }

                /// <summary>
                /// <para>The name of the rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>rule_example</para>
                /// </summary>
                [NameInMap("RuleName")]
                [Validation(Required=false)]
                public string RuleName { get; set; }

                /// <summary>
                /// <para>The execution sequence of the rule. A smaller value indicates a higher priority.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("Sequence")]
                [Validation(Required=false)]
                public string Sequence { get; set; }

            }

            /// <summary>
            /// <para>The network optimization configuration.</para>
            /// </summary>
            [NameInMap("NetworkOptimization")]
            [Validation(Required=false)]
            public List<ListSiteFunctionsResponseBodyConfigsNetworkOptimization> NetworkOptimization { get; set; }
            public class ListSiteFunctionsResponseBodyConfigsNetworkOptimization : TeaModel {
                /// <summary>
                /// <para>The configuration ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>395901755670528</para>
                /// </summary>
                [NameInMap("ConfigId")]
                [Validation(Required=false)]
                public long? ConfigId { get; set; }

                /// <summary>
                /// <para>Specifies whether to enable gRPC. Default value: off. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>on: Enabled.</description></item>
                /// <item><description>off: Disabled.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>on</para>
                /// </summary>
                [NameInMap("Grpc")]
                [Validation(Required=false)]
                public string Grpc { get; set; }

                /// <summary>
                /// <para>Specifies whether to enable HTTP/2 back-to-origin routing. Default value: off. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>on: Enabled.</description></item>
                /// <item><description>off: Disabled.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>on</para>
                /// </summary>
                [NameInMap("Http2Origin")]
                [Validation(Required=false)]
                public string Http2Origin { get; set; }

                /// <summary>
                /// <para>The content of the rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>(http.host eq &quot;video.example.com&quot;)</para>
                /// </summary>
                [NameInMap("Rule")]
                [Validation(Required=false)]
                public string Rule { get; set; }

                /// <summary>
                /// <para>Specifies whether to enable the rule. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>on: Enabled.</description></item>
                /// <item><description>off: Disabled.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>on</para>
                /// </summary>
                [NameInMap("RuleEnable")]
                [Validation(Required=false)]
                public string RuleEnable { get; set; }

                /// <summary>
                /// <para>The name of the rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>rule_example</para>
                /// </summary>
                [NameInMap("RuleName")]
                [Validation(Required=false)]
                public string RuleName { get; set; }

                /// <summary>
                /// <para>The execution sequence of the rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("Sequence")]
                [Validation(Required=false)]
                public string Sequence { get; set; }

                /// <summary>
                /// <para>Specifies whether to enable the smart routing service. Default value: off. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>on: Enabled.</description></item>
                /// <item><description>off: Disabled.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>on</para>
                /// </summary>
                [NameInMap("SmartRouting")]
                [Validation(Required=false)]
                public string SmartRouting { get; set; }

                /// <summary>
                /// <para>The maximum size of an uploaded file. Unit: MB. Valid values: 100 to 500.</para>
                /// 
                /// <b>Example:</b>
                /// <para>300</para>
                /// </summary>
                [NameInMap("UploadMaxFilesize")]
                [Validation(Required=false)]
                public string UploadMaxFilesize { get; set; }

                /// <summary>
                /// <para>Specifies whether to enable WebSocket. Default value: on. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>on: Enabled.</description></item>
                /// <item><description>off: Disabled.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>on</para>
                /// </summary>
                [NameInMap("Websocket")]
                [Validation(Required=false)]
                public string Websocket { get; set; }

            }

            /// <summary>
            /// <para>The back-to-origin rules.</para>
            /// </summary>
            [NameInMap("OriginRules")]
            [Validation(Required=false)]
            public List<ListSiteFunctionsResponseBodyConfigsOriginRules> OriginRules { get; set; }
            public class ListSiteFunctionsResponseBodyConfigsOriginRules : TeaModel {
                /// <summary>
                /// <para>The configuration ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>352816096987136</para>
                /// </summary>
                [NameInMap("ConfigId")]
                [Validation(Required=false)]
                public long? ConfigId { get; set; }

                /// <summary>
                /// <para>The DNS record rewritten for back-to-origin requests.</para>
                /// 
                /// <b>Example:</b>
                /// <para>test.example.com</para>
                /// </summary>
                [NameInMap("DnsRecord")]
                [Validation(Required=false)]
                public string DnsRecord { get; set; }

                /// <summary>
                /// <para>The Host header in the back-to-origin request.</para>
                /// 
                /// <b>Example:</b>
                /// <para>origin.example.com</para>
                /// </summary>
                [NameInMap("OriginHost")]
                [Validation(Required=false)]
                public string OriginHost { get; set; }

                /// <summary>
                /// <para>The origin server port accessed when using the HTTP protocol for back-to-origin requests.</para>
                /// 
                /// <b>Example:</b>
                /// <para>8080</para>
                /// </summary>
                [NameInMap("OriginHttpPort")]
                [Validation(Required=false)]
                public string OriginHttpPort { get; set; }

                /// <summary>
                /// <para>The origin server port accessed when using the HTTPS protocol for back-to-origin requests.</para>
                /// 
                /// <b>Example:</b>
                /// <para>4433</para>
                /// </summary>
                [NameInMap("OriginHttpsPort")]
                [Validation(Required=false)]
                public string OriginHttpsPort { get; set; }

                /// <summary>
                /// <para>Specifies whether to enable mutual TLS (mTLS) for back-to-origin requests. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>on: Enabled.</description></item>
                /// <item><description>off: Disabled.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>on</para>
                /// </summary>
                [NameInMap("OriginMtls")]
                [Validation(Required=false)]
                public string OriginMtls { get; set; }

                /// <summary>
                /// <para>The origin read timeout in seconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>300</para>
                /// </summary>
                [NameInMap("OriginReadTimeout")]
                [Validation(Required=false)]
                public string OriginReadTimeout { get; set; }

                /// <summary>
                /// <para>The protocol used for back-to-origin requests. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>http: Uses the HTTP protocol.</description></item>
                /// <item><description>https: Uses the HTTPS protocol.</description></item>
                /// <item><description>follow: Follows the client protocol.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>http</para>
                /// </summary>
                [NameInMap("OriginScheme")]
                [Validation(Required=false)]
                public string OriginScheme { get; set; }

                /// <summary>
                /// <para>The Server Name Indication (SNI) carried in the back-to-origin request.</para>
                /// 
                /// <b>Example:</b>
                /// <para>origin.example.com</para>
                /// </summary>
                [NameInMap("OriginSni")]
                [Validation(Required=false)]
                public string OriginSni { get; set; }

                /// <summary>
                /// <para>Specifies whether to enable origin server certificate verification. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>on: Enabled.</description></item>
                /// <item><description>off: Disabled.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>on</para>
                /// </summary>
                [NameInMap("OriginVerify")]
                [Validation(Required=false)]
                public string OriginVerify { get; set; }

                /// <summary>
                /// <para>Specifies whether to use range chunking to download files from the origin server. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>on: Enabled.</description></item>
                /// <item><description>off: Disabled.</description></item>
                /// <item><description>force: Forced.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>on</para>
                /// </summary>
                [NameInMap("Range")]
                [Validation(Required=false)]
                public string Range { get; set; }

                /// <summary>
                /// <para>The size of the range chunk. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>512KB</description></item>
                /// <item><description>1MB</description></item>
                /// <item><description>2MB</description></item>
                /// <item><description>4MB</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>512KB</para>
                /// </summary>
                [NameInMap("RangeChunkSize")]
                [Validation(Required=false)]
                public string RangeChunkSize { get; set; }

                /// <summary>
                /// <para>The content of the rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>(http.host eq &quot;video.example.com&quot;)</para>
                /// </summary>
                [NameInMap("Rule")]
                [Validation(Required=false)]
                public string Rule { get; set; }

                /// <summary>
                /// <para>Specifies whether the rule is enabled. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>on: Enabled.</description></item>
                /// <item><description>off: Disabled.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>on</para>
                /// </summary>
                [NameInMap("RuleEnable")]
                [Validation(Required=false)]
                public string RuleEnable { get; set; }

                /// <summary>
                /// <para>The name of the rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>rule_example</para>
                /// </summary>
                [NameInMap("RuleName")]
                [Validation(Required=false)]
                public string RuleName { get; set; }

                /// <summary>
                /// <para>The execution sequence of the rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("Sequence")]
                [Validation(Required=false)]
                public string Sequence { get; set; }

            }

            /// <summary>
            /// <para>The redirect rules.</para>
            /// </summary>
            [NameInMap("RedirectRules")]
            [Validation(Required=false)]
            public List<ListSiteFunctionsResponseBodyConfigsRedirectRules> RedirectRules { get; set; }
            public class ListSiteFunctionsResponseBodyConfigsRedirectRules : TeaModel {
                /// <summary>
                /// <para>The configuration ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>352816096987136</para>
                /// </summary>
                [NameInMap("ConfigId")]
                [Validation(Required=false)]
                public long? ConfigId { get; set; }

                /// <summary>
                /// <para>Specifies whether to retain the query string. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>on: Enabled.</description></item>
                /// <item><description>off: Disabled.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>on</para>
                /// </summary>
                [NameInMap("ReserveQueryString")]
                [Validation(Required=false)]
                public string ReserveQueryString { get; set; }

                /// <summary>
                /// <para>The content of the rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>(http.host eq &quot;video.example.com&quot;)</para>
                /// </summary>
                [NameInMap("Rule")]
                [Validation(Required=false)]
                public string Rule { get; set; }

                /// <summary>
                /// <para>Specifies whether the rule is enabled. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>on: Enabled.</description></item>
                /// <item><description>off: Disabled.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>on</para>
                /// </summary>
                [NameInMap("RuleEnable")]
                [Validation(Required=false)]
                public string RuleEnable { get; set; }

                /// <summary>
                /// <para>The name of the rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>rule_example</para>
                /// </summary>
                [NameInMap("RuleName")]
                [Validation(Required=false)]
                public string RuleName { get; set; }

                /// <summary>
                /// <para>The execution sequence of the rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("Sequence")]
                [Validation(Required=false)]
                public string Sequence { get; set; }

                /// <summary>
                /// <para>The HTTP status code used by the node when responding to the client with the redirect URL. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>301</description></item>
                /// <item><description>302</description></item>
                /// <item><description>303</description></item>
                /// <item><description>307</description></item>
                /// <item><description>308</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>301</para>
                /// </summary>
                [NameInMap("StatusCode")]
                [Validation(Required=false)]
                public string StatusCode { get; set; }

                /// <summary>
                /// <para>The target URL after redirection.</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="http://www.exapmle.com/index.html">http://www.exapmle.com/index.html</a></para>
                /// </summary>
                [NameInMap("TargetUrl")]
                [Validation(Required=false)]
                public string TargetUrl { get; set; }

                /// <summary>
                /// <para>The redirect type. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>static: Static mode.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>static</para>
                /// </summary>
                [NameInMap("Type")]
                [Validation(Required=false)]
                public string Type { get; set; }

            }

            /// <summary>
            /// <para>The URL rewrite rules.</para>
            /// </summary>
            [NameInMap("RewriteUrlRules")]
            [Validation(Required=false)]
            public List<ListSiteFunctionsResponseBodyConfigsRewriteUrlRules> RewriteUrlRules { get; set; }
            public class ListSiteFunctionsResponseBodyConfigsRewriteUrlRules : TeaModel {
                /// <summary>
                /// <para>The configuration ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>352816096987136</para>
                /// </summary>
                [NameInMap("ConfigId")]
                [Validation(Required=false)]
                public long? ConfigId { get; set; }

                /// <summary>
                /// <para>The query string after rewriting.</para>
                /// 
                /// <b>Example:</b>
                /// <para>example=123</para>
                /// </summary>
                [NameInMap("QueryString")]
                [Validation(Required=false)]
                public string QueryString { get; set; }

                /// <summary>
                /// <para>The query string rewrite type. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>static: Static mode.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>static</para>
                /// </summary>
                [NameInMap("RewriteQueryStringType")]
                [Validation(Required=false)]
                public string RewriteQueryStringType { get; set; }

                /// <summary>
                /// <para>The URI rewrite type. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>static: Static mode.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>static</para>
                /// </summary>
                [NameInMap("RewriteUriType")]
                [Validation(Required=false)]
                public string RewriteUriType { get; set; }

                /// <summary>
                /// <para>The content of the rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>(http.host eq &quot;video.example.com&quot;)</para>
                /// </summary>
                [NameInMap("Rule")]
                [Validation(Required=false)]
                public string Rule { get; set; }

                /// <summary>
                /// <para>Specifies whether the rule is enabled. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>on: Enabled.</description></item>
                /// <item><description>off: Disabled.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>on</para>
                /// </summary>
                [NameInMap("RuleEnable")]
                [Validation(Required=false)]
                public string RuleEnable { get; set; }

                /// <summary>
                /// <para>The name of the rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>rule_example</para>
                /// </summary>
                [NameInMap("RuleName")]
                [Validation(Required=false)]
                public string RuleName { get; set; }

                /// <summary>
                /// <para>The execution sequence of the rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("Sequence")]
                [Validation(Required=false)]
                public string Sequence { get; set; }

                /// <summary>
                /// <para>The destination URI after rewriting.</para>
                /// 
                /// <b>Example:</b>
                /// <para>/image.example.com/index.html</para>
                /// </summary>
                [NameInMap("Uri")]
                [Validation(Required=false)]
                public string Uri { get; set; }

            }

            /// <summary>
            /// <para>The search engine crawler bypass configuration.</para>
            /// </summary>
            [NameInMap("SeoBypass")]
            [Validation(Required=false)]
            public List<ListSiteFunctionsResponseBodyConfigsSeoBypass> SeoBypass { get; set; }
            public class ListSiteFunctionsResponseBodyConfigsSeoBypass : TeaModel {
                /// <summary>
                /// <para>The configuration ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>352816096987136</para>
                /// </summary>
                [NameInMap("ConfigId")]
                [Validation(Required=false)]
                public long? ConfigId { get; set; }

                /// <summary>
                /// <para>Specifies whether to enable the feature. Default value: off. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>on: Enabled.</description></item>
                /// <item><description>off: Disabled.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>on</para>
                /// </summary>
                [NameInMap("Enable")]
                [Validation(Required=false)]
                public string Enable { get; set; }

                /// <summary>
                /// <para>The execution sequence of the rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("Sequence")]
                [Validation(Required=false)]
                public string Sequence { get; set; }

            }

            /// <summary>
            /// <para>The exclusive site name configuration. After this feature is enabled, other accounts can no longer create sites or subsites with the same name as the current site.</para>
            /// </summary>
            [NameInMap("SiteNameExclusive")]
            [Validation(Required=false)]
            public List<ListSiteFunctionsResponseBodyConfigsSiteNameExclusive> SiteNameExclusive { get; set; }
            public class ListSiteFunctionsResponseBodyConfigsSiteNameExclusive : TeaModel {
                /// <summary>
                /// <para>The configuration ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>380858020294656</para>
                /// </summary>
                [NameInMap("ConfigId")]
                [Validation(Required=false)]
                public long? ConfigId { get; set; }

                /// <summary>
                /// <para>Specifies whether to enable the feature. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>on: Enabled.</description></item>
                /// <item><description>off: Disabled.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>on</para>
                /// </summary>
                [NameInMap("Enable")]
                [Validation(Required=false)]
                public string Enable { get; set; }

                /// <summary>
                /// <para>The execution sequence of the rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("Sequence")]
                [Validation(Required=false)]
                public string Sequence { get; set; }

            }

            /// <summary>
            /// <para>The site pause configuration. It is used to temporarily pause the proxy acceleration feature for the entire site. After it is enabled, all DNS records directly return record values to clients.</para>
            /// </summary>
            [NameInMap("SitePause")]
            [Validation(Required=false)]
            public List<ListSiteFunctionsResponseBodyConfigsSitePause> SitePause { get; set; }
            public class ListSiteFunctionsResponseBodyConfigsSitePause : TeaModel {
                /// <summary>
                /// <para>The configuration ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>302426190190592</para>
                /// </summary>
                [NameInMap("ConfigId")]
                [Validation(Required=false)]
                public long? ConfigId { get; set; }

                /// <summary>
                /// <para>Specifies whether to temporarily pause the proxy acceleration feature for the entire site. After this feature is enabled, all DNS records directly return record values to clients. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>true: Site acceleration is paused.</description></item>
                /// <item><description>false: Site acceleration is running normally.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("Paused")]
                [Validation(Required=false)]
                public string Paused { get; set; }

                /// <summary>
                /// <para>The execution sequence of the rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("Sequence")]
                [Validation(Required=false)]
                public string Sequence { get; set; }

            }

            /// <summary>
            /// <para>The tiered cache.</para>
            /// </summary>
            [NameInMap("TieredCache")]
            [Validation(Required=false)]
            public List<ListSiteFunctionsResponseBodyConfigsTieredCache> TieredCache { get; set; }
            public class ListSiteFunctionsResponseBodyConfigsTieredCache : TeaModel {
                /// <summary>
                /// <para>The tiered cache architecture mode. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>edge: Edge cache layer.</description></item>
                /// <item><description>edge_smart: Edge cache layer and smart cache layer.</description></item>
                /// <item><description>edge_regional: Edge cache layer and regional cache layer.</description></item>
                /// <item><description>edge_regional_smart: Edge cache layer, regional cache layer, and smart cache layer.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>edge_smart</para>
                /// </summary>
                [NameInMap("CacheArchitectureMode")]
                [Validation(Required=false)]
                public string CacheArchitectureMode { get; set; }

                /// <summary>
                /// <para>The configuration ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>352816096987136</para>
                /// </summary>
                [NameInMap("ConfigId")]
                [Validation(Required=false)]
                public long? ConfigId { get; set; }

                /// <summary>
                /// <para>The execution sequence of the rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("Sequence")]
                [Validation(Required=false)]
                public string Sequence { get; set; }

            }

            [NameInMap("URLAuthRules")]
            [Validation(Required=false)]
            public List<ListSiteFunctionsResponseBodyConfigsURLAuthRules> URLAuthRules { get; set; }
            public class ListSiteFunctionsResponseBodyConfigsURLAuthRules : TeaModel {
                /// <summary>
                /// <b>Example:</b>
                /// <para>type_f</para>
                /// </summary>
                [NameInMap("AuthType")]
                [Validation(Required=false)]
                public string AuthType { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>example</para>
                /// </summary>
                [NameInMap("BackupKey")]
                [Validation(Required=false)]
                public string BackupKey { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>5678</para>
                /// </summary>
                [NameInMap("ConfigId")]
                [Validation(Required=false)]
                public long? ConfigId { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>60</para>
                /// </summary>
                [NameInMap("ExpirationTime")]
                [Validation(Required=false)]
                public string ExpirationTime { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>example</para>
                /// </summary>
                [NameInMap("MainKey")]
                [Validation(Required=false)]
                public string MainKey { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>(http.host eq &quot;video.example.com&quot;)</para>
                /// </summary>
                [NameInMap("Rule")]
                [Validation(Required=false)]
                public string Rule { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>on</para>
                /// </summary>
                [NameInMap("RuleEnable")]
                [Validation(Required=false)]
                public string RuleEnable { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>rule_example</para>
                /// </summary>
                [NameInMap("RuleName")]
                [Validation(Required=false)]
                public string RuleName { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("Sequence")]
                [Validation(Required=false)]
                public string Sequence { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>dec</para>
                /// </summary>
                [NameInMap("TimestampFormat")]
                [Validation(Required=false)]
                public string TimestampFormat { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>timestamp</para>
                /// </summary>
                [NameInMap("TimestampName")]
                [Validation(Required=false)]
                public string TimestampName { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>token</para>
                /// </summary>
                [NameInMap("TokenName")]
                [Validation(Required=false)]
                public string TokenName { get; set; }

            }

            /// <summary>
            /// <para>The video processing configurations.</para>
            /// </summary>
            [NameInMap("VideoProcessing")]
            [Validation(Required=false)]
            public List<ListSiteFunctionsResponseBodyConfigsVideoProcessing> VideoProcessing { get; set; }
            public class ListSiteFunctionsResponseBodyConfigsVideoProcessing : TeaModel {
                /// <summary>
                /// <para>The configuration ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>455153377667072</para>
                /// </summary>
                [NameInMap("ConfigId")]
                [Validation(Required=false)]
                public long? ConfigId { get; set; }

                /// <summary>
                /// <para>The custom end parameter for FLV seeking.</para>
                /// 
                /// <b>Example:</b>
                /// <para>f_end</para>
                /// </summary>
                [NameInMap("FlvSeekEnd")]
                [Validation(Required=false)]
                public string FlvSeekEnd { get; set; }

                /// <summary>
                /// <para>The custom start parameter for FLV seeking.</para>
                /// 
                /// <b>Example:</b>
                /// <para>f_start</para>
                /// </summary>
                [NameInMap("FlvSeekStart")]
                [Validation(Required=false)]
                public string FlvSeekStart { get; set; }

                /// <summary>
                /// <para>The FLV video seeking mode. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>by_byte: Seek by byte.</description></item>
                /// <item><description>by_time: Seek by time.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>by_time</para>
                /// </summary>
                [NameInMap("FlvVideoSeekMode")]
                [Validation(Required=false)]
                public string FlvVideoSeekMode { get; set; }

                /// <summary>
                /// <para>The custom end parameter for MP4 seeking.</para>
                /// 
                /// <b>Example:</b>
                /// <para>m_end</para>
                /// </summary>
                [NameInMap("Mp4SeekEnd")]
                [Validation(Required=false)]
                public string Mp4SeekEnd { get; set; }

                /// <summary>
                /// <para>The custom start parameter for MP4 seeking.</para>
                /// 
                /// <b>Example:</b>
                /// <para>m_start</para>
                /// </summary>
                [NameInMap("Mp4SeekStart")]
                [Validation(Required=false)]
                public string Mp4SeekStart { get; set; }

                /// <summary>
                /// <para>The content of the rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>(http.host eq &quot;video.example.com&quot;)</para>
                /// </summary>
                [NameInMap("Rule")]
                [Validation(Required=false)]
                public string Rule { get; set; }

                /// <summary>
                /// <para>Specifies whether the rule is enabled. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>on: Enabled.</description></item>
                /// <item><description>off: Disabled.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>on</para>
                /// </summary>
                [NameInMap("RuleEnable")]
                [Validation(Required=false)]
                public string RuleEnable { get; set; }

                /// <summary>
                /// <para>The name of the rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>rule_example</para>
                /// </summary>
                [NameInMap("RuleName")]
                [Validation(Required=false)]
                public string RuleName { get; set; }

                /// <summary>
                /// <para>The execution sequence of the rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("Sequence")]
                [Validation(Required=false)]
                public string Sequence { get; set; }

                /// <summary>
                /// <para>Specifies whether to enable the video seeking feature. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><para>on: Enabled.</para>
                /// </description></item>
                /// <item><description><para>off: Disabled.</para>
                /// </description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>on</para>
                /// </summary>
                [NameInMap("VideoSeekEnable")]
                [Validation(Required=false)]
                public string VideoSeekEnable { get; set; }

            }

        }

        /// <summary>
        /// <para>The current page number.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of entries per page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>04F0F334-1335-436C-A1D7-6C044FE73368</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of records.</para>
        /// 
        /// <b>Example:</b>
        /// <para>16</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public int? TotalCount { get; set; }

        /// <summary>
        /// <para>The total number of pages.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("TotalPage")]
        [Validation(Required=false)]
        public int? TotalPage { get; set; }

    }

}
