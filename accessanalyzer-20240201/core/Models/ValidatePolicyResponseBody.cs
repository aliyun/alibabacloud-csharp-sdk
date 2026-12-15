// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AccessAnalyzer20240201.Models
{
    public class ValidatePolicyResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of issues found during policy validation.</para>
        /// </summary>
        [NameInMap("Findings")]
        [Validation(Required=false)]
        public List<ValidatePolicyResponseBodyFindings> Findings { get; set; }
        public class ValidatePolicyResponseBodyFindings : TeaModel {
            /// <summary>
            /// <para>The type of the analysis result.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Error</para>
            /// </summary>
            [NameInMap("FindingType")]
            [Validation(Required=false)]
            public string FindingType { get; set; }

            /// <summary>
            /// <para>The unique code of the issue that identifies the specific validation rule.</para>
            /// 
            /// <b>Example:</b>
            /// <para>INVALID_EFFECT</para>
            /// </summary>
            [NameInMap("IssueCode")]
            [Validation(Required=false)]
            public string IssueCode { get; set; }

            /// <summary>
            /// <para>The list of path locations of the issue in the policy document.</para>
            /// </summary>
            [NameInMap("Paths")]
            [Validation(Required=false)]
            public List<string> Paths { get; set; }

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
