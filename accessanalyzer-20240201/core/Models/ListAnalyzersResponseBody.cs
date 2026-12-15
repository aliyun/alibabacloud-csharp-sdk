// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AccessAnalyzer20240201.Models
{
    public class ListAnalyzersResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of analyzer summary information.</para>
        /// </summary>
        [NameInMap("Analyzers")]
        [Validation(Required=false)]
        public List<ListAnalyzersResponseBodyAnalyzers> Analyzers { get; set; }
        public class ListAnalyzersResponseBodyAnalyzers : TeaModel {
            /// <summary>
            /// <para>The analyzer fault message.</para>
            /// </summary>
            [NameInMap("AnalyzerError")]
            [Validation(Required=false)]
            public ListAnalyzersResponseBodyAnalyzersAnalyzerError AnalyzerError { get; set; }
            public class ListAnalyzersResponseBodyAnalyzersAnalyzerError : TeaModel {
                /// <summary>
                /// <para>The error code.</para>
                /// 
                /// <b>Example:</b>
                /// <para>RESOURCE_DIRECTORY_DELETED</para>
                /// </summary>
                [NameInMap("Code")]
                [Validation(Required=false)]
                public string Code { get; set; }

                /// <summary>
                /// <para>The error message.</para>
                /// 
                /// <b>Example:</b>
                /// <para>The resource directory is not enabled.</para>
                /// </summary>
                [NameInMap("Message")]
                [Validation(Required=false)]
                public string Message { get; set; }

            }

            /// <summary>
            /// <para>The ARN of the analyzer.</para>
            /// 
            /// <b>Example:</b>
            /// <para>acs:accessanalyzer:cn-hangzhou:1234567890:Analyzer/MyAnalyzer</para>
            /// </summary>
            [NameInMap("Arn")]
            [Validation(Required=false)]
            public string Arn { get; set; }

            /// <summary>
            /// <para>The creation time. The time format is ISO 8601, and the time zone is UTC.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2024-02-01T08:00:00Z</para>
            /// </summary>
            [NameInMap("CreatedTime")]
            [Validation(Required=false)]
            public string CreatedTime { get; set; }

            /// <summary>
            /// <para>The last resource analyzed by the analyzer.</para>
            /// </summary>
            [NameInMap("LastAnalyzedResource")]
            [Validation(Required=false)]
            public ListAnalyzersResponseBodyAnalyzersLastAnalyzedResource LastAnalyzedResource { get; set; }
            public class ListAnalyzersResponseBodyAnalyzersLastAnalyzedResource : TeaModel {
                /// <summary>
                /// <para>The time when the last analysis was run. The time format is ISO 8601, and the time zone is UTC.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2024-03-01T10:00:00Z</para>
                /// </summary>
                [NameInMap("AnalyzedTime")]
                [Validation(Required=false)]
                public string AnalyzedTime { get; set; }

                /// <summary>
                /// <para>The ARN of the last resource analyzed by the analyzer.</para>
                /// 
                /// <b>Example:</b>
                /// <para>acs:oss:oss-cn-hangzhou:1234567890:my-bucket</para>
                /// </summary>
                [NameInMap("ResourceArn")]
                [Validation(Required=false)]
                public string ResourceArn { get; set; }

            }

            /// <summary>
            /// <para>The name of the analyzer.</para>
            /// 
            /// <b>Example:</b>
            /// <para>MyAnalyzer</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The scan scope of the analyzer.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ResourceDirectory</para>
            /// </summary>
            [NameInMap("Scope")]
            [Validation(Required=false)]
            public string Scope { get; set; }

            /// <summary>
            /// <para>The current status of the analyzer.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Active</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The type of the analyzer.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ExternalAccess</para>
            /// </summary>
            [NameInMap("Type")]
            [Validation(Required=false)]
            public string Type { get; set; }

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
