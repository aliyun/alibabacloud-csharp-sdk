// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sls20201230.Models
{
    public class Index : TeaModel {
        /// <summary>
        /// <para>The field index configuration. The key is the field name, and the value is the field index configuration. At least one of the full-text index, field index, or scan index must be specified. Field index example:</para>
        /// <pre><c>{
        ///     &quot;region&quot;: {
        ///       &quot;doc_value&quot;: true,
        ///       &quot;alias&quot;: &quot;&quot;,
        ///       &quot;type&quot;: &quot;text&quot;,
        ///       &quot;caseSensitive&quot;: false,
        ///       &quot;chn&quot;: false,
        ///       &quot;token&quot;: [&quot;,&quot;,&quot; &quot;,&quot;\&quot;&quot;,&quot;\&quot;&quot;,&quot;;&quot;,&quot;=&quot;,&quot;(&quot;,&quot;)&quot;,&quot;[&quot;,&quot;]&quot;,&quot;{&quot;,&quot;}&quot;,&quot;?&quot;,&quot;@&quot;,&quot;&lt;&quot;,&quot;&amp;&quot;,&quot;/&quot;,&quot;:&quot;,&quot;\n&quot;,&quot;\t&quot;,&quot;\r&quot;]
        ///     },
        ///     &quot;end_time&quot;: {
        ///       &quot;doc_value&quot;: true,
        ///       &quot;alias&quot;: &quot;&quot;,
        ///       &quot;type&quot;: &quot;long&quot;
        ///     },
        ///     &quot;request_time&quot;: {
        ///       &quot;doc_value&quot;: true,
        ///       &quot;alias&quot;: &quot;&quot;,
        ///       &quot;type&quot;: &quot;double&quot;
        ///     }
        ///   }
        /// </c></pre>
        /// 
        /// <b>Example:</b>
        /// <para>{
        ///     &quot;region&quot;: {
        ///       &quot;doc_value&quot;: true,
        ///       &quot;alias&quot;: &quot;&quot;,
        ///       &quot;type&quot;: &quot;text&quot;,
        ///       &quot;caseSensitive&quot;: false,
        ///       &quot;chn&quot;: false,
        ///       &quot;token&quot;: [&quot;,&quot;,&quot; &quot;,&quot;&quot;&quot;,&quot;&quot;&quot;,&quot;;&quot;,&quot;=&quot;,&quot;(&quot;,&quot;)&quot;,&quot;[&quot;,&quot;]&quot;,&quot;{&quot;,&quot;}&quot;,&quot;?&quot;,&quot;@&quot;,&quot;&lt;&quot;,&quot;&amp;&quot;,&quot;/&quot;,&quot;:&quot;,&quot;\n&quot;,&quot;\t&quot;,&quot;\r&quot;]
        ///     },
        ///     &quot;end_time&quot;: {
        ///       &quot;doc_value&quot;: true,
        ///       &quot;alias&quot;: &quot;&quot;,
        ///       &quot;type&quot;: &quot;long&quot;
        ///     },
        ///     &quot;request_time&quot;: {
        ///       &quot;doc_value&quot;: true,
        ///       &quot;alias&quot;: &quot;&quot;,
        ///       &quot;type&quot;: &quot;double&quot;
        ///     }
        ///   }</para>
        /// </summary>
        [NameInMap("keys")]
        [Validation(Required=false)]
        public Dictionary<string, IndexKey> Keys { get; set; }

        /// <summary>
        /// <para>The full-text index configuration. At least one of the full-text index, field index, or scan index must be specified. Full-text index example:</para>
        /// <pre><c>{
        ///     &quot;chn&quot;: false,
        ///     &quot;caseSensitive&quot;: false,
        ///     &quot;token&quot;:[&quot;,&quot;,&quot; &quot;,&quot;\&quot;&quot;,&quot;\&quot;&quot;,&quot;;&quot;,&quot;=&quot;,&quot;(&quot;,&quot;)&quot;,&quot;[&quot;,&quot;]&quot;,&quot;{&quot;,&quot;}&quot;,&quot;?&quot;,&quot;@&quot;,&quot;&lt;&quot;,&quot;&amp;&quot;,&quot;/&quot;,&quot;:&quot;,&quot;\n&quot;,&quot;\t&quot;,&quot;\r&quot;]
        /// }
        /// </c></pre>
        /// 
        /// <b>Example:</b>
        /// <para>{
        ///     &quot;chn&quot;: false,
        ///     &quot;caseSensitive&quot;: false,
        ///     &quot;token&quot;:[&quot;,&quot;,&quot; &quot;,&quot;&quot;&quot;,&quot;&quot;&quot;,&quot;;&quot;,&quot;=&quot;,&quot;(&quot;,&quot;)&quot;,&quot;[&quot;,&quot;]&quot;,&quot;{&quot;,&quot;}&quot;,&quot;?&quot;,&quot;@&quot;,&quot;&lt;&quot;,&quot;&amp;&quot;,&quot;/&quot;,&quot;:&quot;,&quot;\n&quot;,&quot;\t&quot;,&quot;\r&quot;]
        /// }</para>
        /// </summary>
        [NameInMap("line")]
        [Validation(Required=false)]
        public IndexLine Line { get; set; }
        public class IndexLine : TeaModel {
            /// <summary>
            /// <para>Specifies whether to enable automatic index discovery. After this feature is enabled, fields without indexes in logs are automatically discovered and added to auto_text_keys (automatically discovered indexed fields). The automatically discovered indexed fields are of the text type, have the statistical analysis feature enabled, and inherit the case sensitivity and token configurations from the full-text index.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("auto_key_detect")]
            [Validation(Required=false)]
            public bool? AutoKeyDetect { get; set; }

            /// <summary>
            /// <para>The automatically discovered indexed fields. The automatically discovered indexed fields are of the text type, have the statistical analysis feature enabled, and inherit the case sensitivity and token configurations from the full-text index. After automatic index discovery is disabled, the previously discovered indexes are retained unless this field is explicitly cleared.</para>
            /// </summary>
            [NameInMap("auto_text_keys")]
            [Validation(Required=false)]
            public List<string> AutoTextKeys { get; set; }

            /// <summary>
            /// <para>Specifies whether the index is case-sensitive. Default value: false.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("caseSensitive")]
            [Validation(Required=false)]
            public bool? CaseSensitive { get; set; }

            /// <summary>
            /// <para>Specifies whether logs contain Chinese characters. Default value: false. After this feature is enabled, the write performance may decrease.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("chn")]
            [Validation(Required=false)]
            public bool? Chn { get; set; }

            /// <summary>
            /// <para>The list of excluded fields. This parameter cannot be specified at the same time as include_keys.</para>
            /// </summary>
            [NameInMap("exclude_keys")]
            [Validation(Required=false)]
            public List<string> ExcludeKeys { get; set; }

            /// <summary>
            /// <para>The list of included fields. This parameter cannot be specified at the same time as exclude_keys.</para>
            /// </summary>
            [NameInMap("include_keys")]
            [Validation(Required=false)]
            public List<string> IncludeKeys { get; set; }

            /// <summary>
            /// <para>The list of tokens. You can configure a token to specify the tokenization method for the field.</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("token")]
            [Validation(Required=false)]
            public List<string> Token { get; set; }

        }

        /// <summary>
        /// <para>Specifies whether to enable LogReduce. After this feature is enabled, at most one of the whitelist and blacklist takes effect. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: enables LogReduce.</description></item>
        /// <item><description>false: disables LogReduce. This is the default value.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("log_reduce")]
        [Validation(Required=false)]
        public bool? LogReduce { get; set; }

        /// <summary>
        /// <para>The blacklist for filtering LogReduce fields. This parameter takes effect only when LogReduce is enabled.</para>
        /// </summary>
        [NameInMap("log_reduce_black_list")]
        [Validation(Required=false)]
        public List<string> LogReduceBlackList { get; set; }

        /// <summary>
        /// <para>The whitelist for filtering LogReduce fields. This parameter takes effect only when LogReduce is enabled.</para>
        /// </summary>
        [NameInMap("log_reduce_white_list")]
        [Validation(Required=false)]
        public List<string> LogReduceWhiteList { get; set; }

        /// <summary>
        /// <para>By default, the maximum length of a field value in Simple Log Service is 2,048 bytes (2 KB). To modify the maximum length of a field value, you can set the maximum length of a text field for analytics. Valid values: 64 to 16384. Unit: bytes.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2048</para>
        /// </summary>
        [NameInMap("max_text_len")]
        [Validation(Required=false)]
        public int? MaxTextLen { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable the scan index. At least one of the full-text index, field index, or scan index must be specified.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("scan_index")]
        [Validation(Required=false)]
        public bool? ScanIndex { get; set; }

    }

}
