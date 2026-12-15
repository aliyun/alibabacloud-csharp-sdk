// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AccessAnalyzer20240201.Models
{
    public class GetArchiveRuleResponseBody : TeaModel {
        /// <summary>
        /// <para>The archive rule.</para>
        /// </summary>
        [NameInMap("ArchiveRule")]
        [Validation(Required=false)]
        public GetArchiveRuleResponseBodyArchiveRule ArchiveRule { get; set; }
        public class GetArchiveRuleResponseBodyArchiveRule : TeaModel {
            /// <summary>
            /// <para>The time when the archive rule was created. The time is in ISO 8601 format and in UTC.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-05-18T07:56:59Z</para>
            /// </summary>
            [NameInMap("CreatedTime")]
            [Validation(Required=false)]
            public string CreatedTime { get; set; }

            /// <summary>
            /// <para>The list of filter conditions.</para>
            /// </summary>
            [NameInMap("Filter")]
            [Validation(Required=false)]
            public List<GetArchiveRuleResponseBodyArchiveRuleFilter> Filter { get; set; }
            public class GetArchiveRuleResponseBodyArchiveRuleFilter : TeaModel {
                /// <summary>
                /// <para>The key used by the filter for matching.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Finding Type</para>
                /// </summary>
                [NameInMap("Key")]
                [Validation(Required=false)]
                public string Key { get; set; }

                /// <summary>
                /// <para>The match type.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Contains</para>
                /// </summary>
                [NameInMap("MatchType")]
                [Validation(Required=false)]
                public string MatchType { get; set; }

                /// <summary>
                /// <para>The list of match values. Each filter supports up to 20 values. This parameter is not required when MatchType is set to Exists.</para>
                /// </summary>
                [NameInMap("Values")]
                [Validation(Required=false)]
                public List<string> Values { get; set; }

            }

            /// <summary>
            /// <para>The name of the archive rule.</para>
            /// 
            /// <b>Example:</b>
            /// <para>rule-example</para>
            /// </summary>
            [NameInMap("RuleName")]
            [Validation(Required=false)]
            public string RuleName { get; set; }

            /// <summary>
            /// <para>The time when the archive rule was last updated. The time is in ISO 8601 format and in UTC.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-05-18T07:56:59Z</para>
            /// </summary>
            [NameInMap("UpdatedTime")]
            [Validation(Required=false)]
            public string UpdatedTime { get; set; }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>B04F3228-49E3-5777-8DC6-91B83A9485D3</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
