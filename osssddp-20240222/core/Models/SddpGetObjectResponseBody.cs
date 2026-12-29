// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.OssSddp20240222.Models
{
    public class SddpGetObjectResponseBody : TeaModel {
        /// <summary>
        /// <para>The details of rule hits for the current object.</para>
        /// </summary>
        [NameInMap("OssObjectDetail")]
        [Validation(Required=false)]
        public SddpGetObjectResponseBodyOssObjectDetail OssObjectDetail { get; set; }
        public class SddpGetObjectResponseBodyOssObjectDetail : TeaModel {
            /// <summary>
            /// <para>The hit details sorted by rule ID. An empty list is returned if no rules are hit for the object.</para>
            /// </summary>
            [NameInMap("RuleList")]
            [Validation(Required=false)]
            public List<SddpGetObjectResponseBodyOssObjectDetailRuleList> RuleList { get; set; }
            public class SddpGetObjectResponseBodyOssObjectDetailRuleList : TeaModel {
                /// <summary>
                /// <para>The categorization name of the rule hits.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Contact information</para>
                /// </summary>
                [NameInMap("CategoryName")]
                [Validation(Required=false)]
                public string CategoryName { get; set; }

                /// <summary>
                /// <para>The number of times the rule is hit.</para>
                /// 
                /// <b>Example:</b>
                /// <para>12</para>
                /// </summary>
                [NameInMap("Count")]
                [Validation(Required=false)]
                public long? Count { get; set; }

                /// <summary>
                /// <para>The list of tags associated with the hit model.</para>
                /// </summary>
                [NameInMap("ModelTags")]
                [Validation(Required=false)]
                public List<SddpGetObjectResponseBodyOssObjectDetailRuleListModelTags> ModelTags { get; set; }
                public class SddpGetObjectResponseBodyOssObjectDetailRuleListModelTags : TeaModel {
                    /// <summary>
                    /// <para>The ID of the model tag.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>101</para>
                    /// </summary>
                    [NameInMap("Id")]
                    [Validation(Required=false)]
                    public long? Id { get; set; }

                    /// <summary>
                    /// <para>The name of the model tag. This field is available only when the name is included in the response.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Sensitive data</para>
                    /// </summary>
                    [NameInMap("Name")]
                    [Validation(Required=false)]
                    public string Name { get; set; }

                }

                /// <summary>
                /// <para>The risk level of the rule hits. The risk level ID. An ID of <c>1</c> corresponds to <c>S0</c>, and IDs <c>2</c> to <c>11</c> correspond to <c>S1</c> to <c>S10</c> in sequence. A larger number indicates a higher risk level.</para>
                /// 
                /// <b>Example:</b>
                /// <para>3</para>
                /// </summary>
                [NameInMap("RiskLevelId")]
                [Validation(Required=false)]
                public long? RiskLevelId { get; set; }

                /// <summary>
                /// <para>The name of the hit recognition rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Email address</para>
                /// </summary>
                [NameInMap("RuleName")]
                [Validation(Required=false)]
                public string RuleName { get; set; }

                /// <summary>
                /// <para>The list of hit samples returned for the rule.</para>
                /// </summary>
                [NameInMap("SampleList")]
                [Validation(Required=false)]
                public List<string> SampleList { get; set; }

                /// <summary>
                /// <para>The original JSON array string of the hit samples. After parsing, it becomes a string array where each string represents a sample. For example, the following array contains one email sample. You can directly use the parsed SampleList field.</para>
                /// <pre><code class="language-json">[
                ///   &quot;name@example.com&quot;
                /// ]
                /// </c></pre>
                /// 
                /// <b>Example:</b>
                /// <para>[&quot;<a href="mailto:name@example.com">name@example.com</a>&quot;]</para>
                /// </summary>
                [NameInMap("SampleListString")]
                [Validation(Required=false)]
                public string SampleListString { get; set; }

            }

        }

        /// <summary>
        /// <para>The unique identifier of the request. You can use this ID to query call records.</para>
        /// 
        /// <b>Example:</b>
        /// <para>7C1D2A98-8B6C-4213-9139-861EDF84EE39</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
