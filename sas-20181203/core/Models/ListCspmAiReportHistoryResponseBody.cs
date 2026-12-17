// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class ListCspmAiReportHistoryResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of historical task records for AI-generated reports.</para>
        /// </summary>
        [NameInMap("List")]
        [Validation(Required=false)]
        public List<ListCspmAiReportHistoryResponseBodyList> List { get; set; }
        public class ListCspmAiReportHistoryResponseBodyList : TeaModel {
            /// <summary>
            /// <para>The check scope.</para>
            /// </summary>
            [NameInMap("CheckScope")]
            [Validation(Required=false)]
            public List<ListCspmAiReportHistoryResponseBodyListCheckScope> CheckScope { get; set; }
            public class ListCspmAiReportHistoryResponseBodyListCheckScope : TeaModel {
                /// <summary>
                /// <para>The secondary category of the check scope: the list of standard IDs. These values are obtained from the standard IDs returned by ListCheckStandard and represent a snapshot of the check scope when the report was submitted.</para>
                /// </summary>
                [NameInMap("StandardIds")]
                [Validation(Required=false)]
                public List<long?> StandardIds { get; set; }

                /// <summary>
                /// <para>The primary category of the check scope, which is the check item standard type. This value is obtained from the standard Type returned by ListCheckStandard and is driven by configuration. Valid values in the code: AISPM (AI security posture), IDENTITY_PERMISSION (identity and permissions), RISK (risk), and COMPLIANCE (compliance).</para>
                /// 
                /// <b>Example:</b>
                /// <para>IDENTITY_PERMISSION</para>
                /// </summary>
                [NameInMap("Type")]
                [Validation(Required=false)]
                public string Type { get; set; }

            }

            /// <summary>
            /// <para>The download URL.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="https://example-bucket.oss-cn-hangzhou.aliyuncs.com/cspm-report/example.pdf">https://example-bucket.oss-cn-hangzhou.aliyuncs.com/cspm-report/example.pdf</a></para>
            /// </summary>
            [NameInMap("DownloadUrl")]
            [Validation(Required=false)]
            public string DownloadUrl { get; set; }

            /// <summary>
            /// <para>The end time of the report data, in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1779178400000</para>
            /// </summary>
            [NameInMap("EndTime")]
            [Validation(Required=false)]
            public long? EndTime { get; set; }

            /// <summary>
            /// <para>The reason for the failure.</para>
            /// 
            /// <b>Example:</b>
            /// <para>GenerateEmail timeout</para>
            /// </summary>
            [NameInMap("FailReason")]
            [Validation(Required=false)]
            public string FailReason { get; set; }

            /// <summary>
            /// <para>The generation mode.</para>
            /// 
            /// <b>Example:</b>
            /// <para>HISTORY_DATA</para>
            /// </summary>
            [NameInMap("Mode")]
            [Validation(Required=false)]
            public string Mode { get; set; }

            /// <summary>
            /// <para>The ID of the report.</para>
            /// 
            /// <b>Example:</b>
            /// <para>e25d171bf21a487b819a96d607641e36</para>
            /// </summary>
            [NameInMap("ReportId")]
            [Validation(Required=false)]
            public string ReportId { get; set; }

            /// <summary>
            /// <para>The name of the report.</para>
            /// 
            /// <b>Example:</b>
            /// <para>CSPM AI-generated report</para>
            /// </summary>
            [NameInMap("ReportName")]
            [Validation(Required=false)]
            public string ReportName { get; set; }

            /// <summary>
            /// <para>The start time of the report data, in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1778573600000</para>
            /// </summary>
            [NameInMap("StartTime")]
            [Validation(Required=false)]
            public long? StartTime { get; set; }

            /// <summary>
            /// <para>The status of the report.</para>
            /// 
            /// <b>Example:</b>
            /// <para>SUCCESS</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The task type. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>1</b>: Manual, initiated by an API operation.</description></item>
            /// <item><description><b>2</b>: Automatic, triggered by a scheduled task.
            /// If the historical data is empty, 1 is returned.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("TaskType")]
            [Validation(Required=false)]
            public int? TaskType { get; set; }

            /// <summary>
            /// <para>The list of cloud providers covered by the report. This is a snapshot of the provider filter when the report was submitted. Valid values are the same as those of the Vendor request parameter, such as ALIYUN, AWS, and AZURE.</para>
            /// </summary>
            [NameInMap("Vendors")]
            [Validation(Required=false)]
            public List<string> Vendors { get; set; }

        }

        /// <summary>
        /// <para>The maximum number of entries per page for token-based pagination. This is a reserved field. The current implementation does not return this field, and it is always empty.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The token for fetching the next page. This is a reserved field. The current implementation does not return this field, and it is always empty. Use PageInfo for pagination.</para>
        /// 
        /// <b>Example:</b>
        /// <para>demo-next-token</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The pagination information.</para>
        /// </summary>
        [NameInMap("PageInfo")]
        [Validation(Required=false)]
        public ListCspmAiReportHistoryResponseBodyPageInfo PageInfo { get; set; }
        public class ListCspmAiReportHistoryResponseBodyPageInfo : TeaModel {
            /// <summary>
            /// <para>The actual number of entries returned on the current page.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("Count")]
            [Validation(Required=false)]
            public int? Count { get; set; }

            /// <summary>
            /// <para>The current page number.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("CurrentPage")]
            [Validation(Required=false)]
            public int? CurrentPage { get; set; }

            /// <summary>
            /// <para>The number of entries displayed per page. This value is the effective value of the PageSize parameter in the echo request.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("PageSize")]
            [Validation(Required=false)]
            public int? PageSize { get; set; }

            /// <summary>
            /// <para>The total number of reports that meet the filter conditions.</para>
            /// 
            /// <b>Example:</b>
            /// <para>30</para>
            /// </summary>
            [NameInMap("TotalCount")]
            [Validation(Required=false)]
            public int? TotalCount { get; set; }

        }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>E67A3BDF-934E-17FA-81EB-4A562465714B</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
