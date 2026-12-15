// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AccessAnalyzer20240201.Models
{
    public class ListArchiveRulesResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of archive rules.</para>
        /// </summary>
        [NameInMap("ArchiveRules")]
        [Validation(Required=false)]
        public List<ListArchiveRulesResponseBodyArchiveRules> ArchiveRules { get; set; }
        public class ListArchiveRulesResponseBodyArchiveRules : TeaModel {
            /// <summary>
            /// <para>The time when the archive rule was created. The time is in ISO 8601 format in UTC.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2024-02-01T08:00:00Z</para>
            /// </summary>
            [NameInMap("CreatedTime")]
            [Validation(Required=false)]
            public string CreatedTime { get; set; }

            /// <summary>
            /// <para>The list of filter conditions for the rule.</para>
            /// </summary>
            [NameInMap("Filter")]
            [Validation(Required=false)]
            public List<ListArchiveRulesResponseBodyArchiveRulesFilter> Filter { get; set; }
            public class ListArchiveRulesResponseBodyArchiveRulesFilter : TeaModel {
                /// <summary>
                /// <para>The field name of the filter condition.</para>
                /// 
                /// <b>Example:</b>
                /// <para>ResourceType</para>
                /// </summary>
                [NameInMap("Key")]
                [Validation(Required=false)]
                public string Key { get; set; }

                /// <summary>
                /// <para>The match type.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Equals</para>
                /// </summary>
                [NameInMap("MatchType")]
                [Validation(Required=false)]
                public string MatchType { get; set; }

                /// <summary>
                /// <para>The list of values for the filter condition.</para>
                /// </summary>
                [NameInMap("Values")]
                [Validation(Required=false)]
                public List<string> Values { get; set; }

            }

            /// <summary>
            /// <para>The name of the archive rule.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ArchivePublicAccess</para>
            /// </summary>
            [NameInMap("RuleName")]
            [Validation(Required=false)]
            public string RuleName { get; set; }

            /// <summary>
            /// <para>The time when the archive rule was last updated. The time is in ISO 8601 format in UTC.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2024-03-01T10:00:00Z</para>
            /// </summary>
            [NameInMap("UpdatedTime")]
            [Validation(Required=false)]
            public string UpdatedTime { get; set; }

        }

        /// <summary>
        /// <para>The pagination token.</para>
        /// 
        /// <b>Example:</b>
        /// <para>eyJpbmRleCI6IjIifQ==</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>A1B2C3D4-E5F6-7890-ABCD-EF1234567890</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
