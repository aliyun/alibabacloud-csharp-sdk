// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class GetObjectScanEventResponseBody : TeaModel {
        /// <summary>
        /// <para>The data details.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public GetObjectScanEventResponseBodyData Data { get; set; }
        public class GetObjectScanEventResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The deep file analysis information. This field may be empty if no analysis records exist or the query fails.</para>
            /// </summary>
            [NameInMap("DeepAnalyzeInfo")]
            [Validation(Required=false)]
            public GetObjectScanEventResponseBodyDataDeepAnalyzeInfo DeepAnalyzeInfo { get; set; }
            public class GetObjectScanEventResponseBodyDataDeepAnalyzeInfo : TeaModel {
                /// <summary>
                /// <para>The time when the engine reports the analysis result, in the format of a UNIX timestamp in milliseconds. If the engine does not provide the time, the server receiving time is used.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1796646482017</para>
                /// </summary>
                [NameInMap("AnalyzedAt")]
                [Validation(Required=false)]
                public long? AnalyzedAt { get; set; }

                /// <summary>
                /// <para>The AI conclusion of the deep file analysis.</para>
                /// 
                /// <b>Example:</b>
                /// <para>The sample can pull and execute subsequent scripts by using PowerShell, which may cause external code to run on the terminal</para>
                /// </summary>
                [NameInMap("Conclusion")]
                [Validation(Required=false)]
                public string Conclusion { get; set; }

                /// <summary>
                /// <para>The duration of the deep file analysis, in milliseconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>100657</para>
                /// </summary>
                [NameInMap("DurationMs")]
                [Validation(Required=false)]
                public long? DurationMs { get; set; }

                /// <summary>
                /// <para>The temporary access URL of the deep analysis report for the current language. You can call this operation again to obtain a new URL after the link expires.</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="https://example.com/report.html">https://example.com/report.html</a></para>
                /// </summary>
                [NameInMap("ReportUrl")]
                [Validation(Required=false)]
                public string ReportUrl { get; set; }

                /// <summary>
                /// <para>The analysis and report status for the current language. ANALYZING indicates that the analysis is in progress, ANALYSIS_FAILED indicates that the analysis failed, EXPORTING indicates that the report is being generated, EXPORT_FAILED indicates that the report generation failed, and READY indicates that the report is generated.</para>
                /// 
                /// <b>Example:</b>
                /// <para>READY</para>
                /// </summary>
                [NameInMap("Status")]
                [Validation(Required=false)]
                public string Status { get; set; }

                /// <summary>
                /// <para>The handling suggestions for the deep file analysis. For English requests, English suggestions are prioritized. If no translation is available, the original text is returned. This field is empty if the engine does not provide suggestions.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Check the script execution records and the corresponding external network access on the terminal</para>
                /// </summary>
                [NameInMap("Suggestion")]
                [Validation(Required=false)]
                public string Suggestion { get; set; }

            }

            /// <summary>
            /// <para>The deep file analysis status, based on the Chinese report. NONE indicates that no analysis is accepted, ANALYZING indicates that the analysis is in progress, ANALYSIS_FAILED indicates that the analysis failed, EXPORTING indicates that the report is being generated, EXPORT_FAILED indicates that the report generation failed, and READY indicates that the report is ready.</para>
            /// 
            /// <b>Example:</b>
            /// <para>READY</para>
            /// </summary>
            [NameInMap("DeepAnalyzeStatus")]
            [Validation(Required=false)]
            public string DeepAnalyzeStatus { get; set; }

            /// <summary>
            /// <para>The details.</para>
            /// </summary>
            [NameInMap("Details")]
            [Validation(Required=false)]
            public List<GetObjectScanEventResponseBodyDataDetails> Details { get; set; }
            public class GetObjectScanEventResponseBodyDataDetails : TeaModel {
                /// <summary>
                /// <para>The type of the detail item.</para>
                /// 
                /// <b>Example:</b>
                /// <para>html</para>
                /// </summary>
                [NameInMap("InfoType")]
                [Validation(Required=false)]
                public string InfoType { get; set; }

                /// <summary>
                /// <para>The name of the detail item.</para>
                /// 
                /// <b>Example:</b>
                /// <para>DownloadUrl。</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The display name of the detail item.</para>
                /// 
                /// <b>Example:</b>
                /// <para>DownloadUrl。</para>
                /// </summary>
                [NameInMap("NameDisplay")]
                [Validation(Required=false)]
                public string NameDisplay { get; set; }

                /// <summary>
                /// <para>The type of the detail item.</para>
                /// 
                /// <b>Example:</b>
                /// <para>html</para>
                /// </summary>
                [NameInMap("Type")]
                [Validation(Required=false)]
                public string Type { get; set; }

                /// <summary>
                /// <para>The value of the detail item.</para>
                /// 
                /// <b>Example:</b>
                /// <para>http://****</para>
                /// </summary>
                [NameInMap("Value")]
                [Validation(Required=false)]
                public string Value { get; set; }

                /// <summary>
                /// <para>The displayed value of the detail item.</para>
                /// 
                /// <b>Example:</b>
                /// <para>http://****</para>
                /// </summary>
                [NameInMap("ValueDisplay")]
                [Validation(Required=false)]
                public string ValueDisplay { get; set; }

            }

            /// <summary>
            /// <para>The name of the alert metric.</para>
            /// 
            /// <b>Example:</b>
            /// <para>WebShell</para>
            /// </summary>
            [NameInMap("EventName")]
            [Validation(Required=false)]
            public string EventName { get; set; }

            /// <summary>
            /// <para>The file name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>sca_2023****</para>
            /// </summary>
            [NameInMap("FileName")]
            [Validation(Required=false)]
            public string FileName { get; set; }

            /// <summary>
            /// <para>The MD5 hash of the file.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0552c44e243abdea1729d4507bce****</para>
            /// </summary>
            [NameInMap("Md5")]
            [Validation(Required=false)]
            public string Md5 { get; set; }

        }

        /// <summary>
        /// <para>The ID of the request, which is generated by Alibaba Cloud to uniquely identify the request and can be used for troubleshooting.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30CBF632-109F-596F-97F2-451C8B2A****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
