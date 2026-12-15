// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sls20201230.Models
{
    public class GetIndexResponseBody : TeaModel {
        /// <summary>
        /// <para>The index type.</para>
        /// 
        /// <b>Example:</b>
        /// <para>v2</para>
        /// </summary>
        [NameInMap("index_mode")]
        [Validation(Required=false)]
        public string IndexMode { get; set; }

        /// <summary>
        /// <para>The field index configurations. The key is the field name, and the value is the index configuration.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;key1&quot;:{&quot;alias&quot;:&quot;test&quot;}}</para>
        /// </summary>
        [NameInMap("keys")]
        [Validation(Required=false)]
        public Dictionary<string, IndexKey> Keys { get; set; }

        /// <summary>
        /// <para>The last time when the index was updated. The value is a UNIX timestamp representing the number of seconds that have elapsed since 00:00:00 UTC on January 1, 1970.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1524155379</para>
        /// </summary>
        [NameInMap("lastModifyTime")]
        [Validation(Required=false)]
        public long? LastModifyTime { get; set; }

        /// <summary>
        /// <para>The full-text index configurations.</para>
        /// </summary>
        [NameInMap("line")]
        [Validation(Required=false)]
        public GetIndexResponseBodyLine Line { get; set; }
        public class GetIndexResponseBodyLine : TeaModel {
            /// <summary>
            /// <para>Specifies whether the index is case-sensitive. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>true: The index is case-sensitive.</description></item>
            /// <item><description>false: The index is not case-sensitive.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("caseSensitive")]
            [Validation(Required=false)]
            public bool? CaseSensitive { get; set; }

            /// <summary>
            /// <para>Specifies whether the index contains Chinese characters. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>true: The index contains Chinese characters.</description></item>
            /// <item><description>false: The index does not contain Chinese characters.</description></item>
            /// </list>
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
            /// <para>The list of delimiters.</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("token")]
            [Validation(Required=false)]
            public List<string> Token { get; set; }

        }

        /// <summary>
        /// <para>Specifies whether LogReduce is enabled.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("log_reduce")]
        [Validation(Required=false)]
        public bool? LogReduce { get; set; }

        /// <summary>
        /// <para>The blacklist of fields filtered out by LogReduce. This parameter takes effect only when LogReduce is enabled.</para>
        /// </summary>
        [NameInMap("log_reduce_black_list")]
        [Validation(Required=false)]
        public List<string> LogReduceBlackList { get; set; }

        /// <summary>
        /// <para>The whitelist of fields filtered by LogReduce. This parameter takes effect only when LogReduce is enabled.</para>
        /// </summary>
        [NameInMap("log_reduce_white_list")]
        [Validation(Required=false)]
        public List<string> LogReduceWhiteList { get; set; }

        /// <summary>
        /// <para>The default maximum length of a field value in Simple Log Service is 2,048 bytes, which is 2 KB. To modify the maximum length of a field value, you can set the maximum length of a statistical field (text). Valid values: 64 to 16384. Unit: bytes.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2048</para>
        /// </summary>
        [NameInMap("max_text_len")]
        [Validation(Required=false)]
        public int? MaxTextLen { get; set; }

        /// <summary>
        /// <para>The storage type. The value is fixed as pg.</para>
        /// 
        /// <b>Example:</b>
        /// <para>pg</para>
        /// </summary>
        [NameInMap("storage")]
        [Validation(Required=false)]
        public string Storage { get; set; }

        /// <summary>
        /// <para>The lifecycle of the index file. Valid values: 7, 30, and 90. Unit: days.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30</para>
        /// </summary>
        [NameInMap("ttl")]
        [Validation(Required=false)]
        public int? Ttl { get; set; }

    }

}
