// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AccessAnalyzer20240201.Models
{
    public class GetAnalyzerResponseBody : TeaModel {
        /// <summary>
        /// <para>The Analyzer information.</para>
        /// </summary>
        [NameInMap("Analyzer")]
        [Validation(Required=false)]
        public GetAnalyzerResponseBodyAnalyzer Analyzer { get; set; }
        public class GetAnalyzerResponseBodyAnalyzer : TeaModel {
            /// <summary>
            /// <para>The fault error message of the Analyzer.</para>
            /// </summary>
            [NameInMap("AnalyzerError")]
            [Validation(Required=false)]
            public GetAnalyzerResponseBodyAnalyzerAnalyzerError AnalyzerError { get; set; }
            public class GetAnalyzerResponseBodyAnalyzerAnalyzerError : TeaModel {
                /// <summary>
                /// <para>The error code.</para>
                /// 
                /// <b>Example:</b>
                /// <para>DELEGATED_ADMINISTRATOR_DEREGISTERED</para>
                /// </summary>
                [NameInMap("Code")]
                [Validation(Required=false)]
                public string Code { get; set; }

                /// <summary>
                /// <para>The error message.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Access denied</para>
                /// </summary>
                [NameInMap("Message")]
                [Validation(Required=false)]
                public string Message { get; set; }

            }

            /// <summary>
            /// <para>The ARN of the Analyzer.</para>
            /// 
            /// <b>Example:</b>
            /// <para>acs:accessanalyzer:cn-hangzhou:123456789012:analyzer/analyser1</para>
            /// </summary>
            [NameInMap("Arn")]
            [Validation(Required=false)]
            public string Arn { get; set; }

            /// <summary>
            /// <para>The configuration of the Analyzer instance.</para>
            /// </summary>
            [NameInMap("Configuration")]
            [Validation(Required=false)]
            public GetAnalyzerResponseBodyAnalyzerConfiguration Configuration { get; set; }
            public class GetAnalyzerResponseBodyAnalyzerConfiguration : TeaModel {
                /// <summary>
                /// <para>The configuration for the OverPrivileged type.</para>
                /// </summary>
                [NameInMap("OverPrivilegedConfiguration")]
                [Validation(Required=false)]
                public GetAnalyzerResponseBodyAnalyzerConfigurationOverPrivilegedConfiguration OverPrivilegedConfiguration { get; set; }
                public class GetAnalyzerResponseBodyAnalyzerConfigurationOverPrivilegedConfiguration : TeaModel {
                    /// <summary>
                    /// <para>The time period used to calculate unused access.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>90</para>
                    /// </summary>
                    [NameInMap("UnusedAccessAge")]
                    [Validation(Required=false)]
                    public int? UnusedAccessAge { get; set; }

                }

            }

            /// <summary>
            /// <para>The creation time. The time is in ISO 8601 format in UTC.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-05-18T08:07:24Z</para>
            /// </summary>
            [NameInMap("CreatedTime")]
            [Validation(Required=false)]
            public string CreatedTime { get; set; }

            /// <summary>
            /// <para>The most recent resource analyzed by the Analyzer.</para>
            /// </summary>
            [NameInMap("LastAnalyzedResource")]
            [Validation(Required=false)]
            public GetAnalyzerResponseBodyAnalyzerLastAnalyzedResource LastAnalyzedResource { get; set; }
            public class GetAnalyzerResponseBodyAnalyzerLastAnalyzedResource : TeaModel {
                /// <summary>
                /// <para>The time when the analysis was last run. The time is in ISO 8601 format in UTC.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-05-18T08:07:24Z</para>
                /// </summary>
                [NameInMap("AnalyzedTime")]
                [Validation(Required=false)]
                public string AnalyzedTime { get; set; }

                /// <summary>
                /// <para>The ARN of the most recent resource analyzed by the Analyzer.</para>
                /// 
                /// <b>Example:</b>
                /// <para>acs:ram::1944809621972557:role/testrole</para>
                /// </summary>
                [NameInMap("ResourceArn")]
                [Validation(Required=false)]
                public string ResourceArn { get; set; }

            }

            /// <summary>
            /// <para>The Analyzer name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>analyzer1</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The scan scope of the Analyzer. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>Account: account.</description></item>
            /// <item><description>ResourceDirectory: resource directory.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Account</para>
            /// </summary>
            [NameInMap("Scope")]
            [Validation(Required=false)]
            public string Scope { get; set; }

            /// <summary>
            /// <para>The status of the Analyzer. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>Active: Running.</description></item>
            /// <item><description>Creating: Being created.</description></item>
            /// <item><description>Failed: Failed.</description></item>
            /// <item><description>Disabled: Disabled.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Active</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The type of the Analyzer. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>ExternalAccess: external access.</description></item>
            /// <item><description>OverPrivileged: over-privileged.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>ExternalAccess</para>
            /// </summary>
            [NameInMap("Type")]
            [Validation(Required=false)]
            public string Type { get; set; }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>29DC0726-CDA5-5D68-9723-5F3A044CB8ED</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
