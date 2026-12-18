// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ebs20210730.Models
{
    public class DescribeDiagnoseReportResponseBody : TeaModel {
        /// <summary>
        /// <para>The pagination token returned by this call.</para>
        /// 
        /// <b>Example:</b>
        /// <para>f07b150eadfa1d7a</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The diagnostic report ID.</para>
        /// </summary>
        [NameInMap("Reports")]
        [Validation(Required=false)]
        public List<DescribeDiagnoseReportResponseBodyReports> Reports { get; set; }
        public class DescribeDiagnoseReportResponseBodyReports : TeaModel {
            /// <summary>
            /// <para>The user ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>196380451****</para>
            /// </summary>
            [NameInMap("AliUid")]
            [Validation(Required=false)]
            public long? AliUid { get; set; }

            /// <summary>
            /// <para>The creation time of the diagnostic report. The value is a UNIX timestamp in seconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1727239294</para>
            /// </summary>
            [NameInMap("CreationTime")]
            [Validation(Required=false)]
            public long? CreationTime { get; set; }

            /// <summary>
            /// <para>The end timestamp of the resource diagnosis.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1727239294</para>
            /// </summary>
            [NameInMap("DiagnoseEndTime")]
            [Validation(Required=false)]
            public long? DiagnoseEndTime { get; set; }

            /// <summary>
            /// <para>The start timestamp of the resource diagnosis.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1727229294</para>
            /// </summary>
            [NameInMap("DiagnoseStartTime")]
            [Validation(Required=false)]
            public long? DiagnoseStartTime { get; set; }

            /// <summary>
            /// <para>The diagnosis type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Performance</para>
            /// </summary>
            [NameInMap("DiagnoseType")]
            [Validation(Required=false)]
            public string DiagnoseType { get; set; }

            /// <summary>
            /// <para>The list of diagnosed issues.</para>
            /// </summary>
            [NameInMap("Events")]
            [Validation(Required=false)]
            public List<DescribeDiagnoseReportResponseBodyReportsEvents> Events { get; set; }
            public class DescribeDiagnoseReportResponseBodyReportsEvents : TeaModel {
                /// <summary>
                /// <para>The event description.</para>
                /// 
                /// <b>Example:</b>
                /// <para>test</para>
                /// </summary>
                [NameInMap("Description")]
                [Validation(Required=false)]
                public string Description { get; set; }

                /// <summary>
                /// <para>The issue name. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>NoSnapshot: Data protection.</description></item>
                /// <item><description>BurstIOTriggered: I/O burst.</description></item>
                /// <item><description>CostOptimizationNeeded: Cost optimization.</description></item>
                /// <item><description>DiskSpecNotMatchedWithInstance: Instance and disk specifications mismatch.</description></item>
                /// <item><description>DiskIONo4kAligned: Non-4K aligned read and write.</description></item>
                /// <item><description>DiskIOHang: Disk I/O hang.</description></item>
                /// <item><description>InstanceIOPSExceedInstanceMaxLimit: Instance IOPS reaches the upper limit.</description></item>
                /// <item><description>InstanceBPSExceedInstanceMaxLimit: Instance BPS reaches the upper limit.</description></item>
                /// <item><description>DiskIOPSExceedInstanceMaxLimit: Disk IOPS reaches the instance upper limit.</description></item>
                /// <item><description>DiskBPSExceedInstanceMaxLimit: Disk BPS reaches the instance upper limit.</description></item>
                /// <item><description>DiskIOPSExceedDiskMaxLimit: Disk IOPS reaches the disk upper limit.</description></item>
                /// <item><description>DiskBPSExceedDiskMaxLimit: Disk BPS reaches the disk upper limit.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>DiskIOPSExceedDiskMaxLimit</para>
                /// </summary>
                [NameInMap("EventName")]
                [Validation(Required=false)]
                public string EventName { get; set; }

                /// <summary>
                /// <para>The recommended action after the event occurs. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>ModifyDiskSpec: Change specifications.</description></item>
                /// <item><description>CreateSnapshot: Create a snapshot.</description></item>
                /// <item><description>ResizeDisk: Expand the capacity.</description></item>
                /// <item><description>AdjustProvision: Adjust provisioned performance.</description></item>
                /// <item><description>ModifyInstanceSpec: Change instance specifications.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>ResizeDisk</para>
                /// </summary>
                [NameInMap("RecommendAction")]
                [Validation(Required=false)]
                public string RecommendAction { get; set; }

                /// <summary>
                /// <para>The parameters for the recommended action after the event occurs.</para>
                /// 
                /// <b>Example:</b>
                /// <para>4096</para>
                /// </summary>
                [NameInMap("RecommendParams")]
                [Validation(Required=false)]
                public string RecommendParams { get; set; }

                /// <summary>
                /// <para>The severity level of the diagnosed issue. The severity levels in ascending order are:</para>
                /// <list type="bullet">
                /// <item><description>Info: Associated information that may be related to an exception.</description></item>
                /// <item><description>Warn: Associated information that may cause an exception.</description></item>
                /// <item><description>Critical: A critical exception.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>Warn</para>
                /// </summary>
                [NameInMap("Severity")]
                [Validation(Required=false)]
                public string Severity { get; set; }

                /// <summary>
                /// <para>The start timestamp of the event in milliseconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1755756214000</para>
                /// </summary>
                [NameInMap("StartTime")]
                [Validation(Required=false)]
                public long? StartTime { get; set; }

            }

            /// <summary>
            /// <para>The end time of the diagnostic report. The value is a UNIX timestamp in seconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1727239295</para>
            /// </summary>
            [NameInMap("FinishedTime")]
            [Validation(Required=false)]
            public long? FinishedTime { get; set; }

            /// <summary>
            /// <para>The region ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-zhangjiakou</para>
            /// </summary>
            [NameInMap("RegionId")]
            [Validation(Required=false)]
            public string RegionId { get; set; }

            /// <summary>
            /// <para>The diagnostic report IDs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>report-sag8d****</para>
            /// </summary>
            [NameInMap("ReportId")]
            [Validation(Required=false)]
            public string ReportId { get; set; }

            /// <summary>
            /// <para>The resource IDs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>d-wz95ycu****</para>
            /// </summary>
            [NameInMap("ResourceId")]
            [Validation(Required=false)]
            public string ResourceId { get; set; }

            /// <summary>
            /// <para>The resource type. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>Disk</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Disk</para>
            /// </summary>
            [NameInMap("ResourceType")]
            [Validation(Required=false)]
            public string ResourceType { get; set; }

            /// <summary>
            /// <para>The severity level of the diagnosis. The severity levels in ascending order are:</para>
            /// <list type="bullet">
            /// <item><description>Info: Associated information that may be related to an exception.</description></item>
            /// <item><description>Warn: Associated information that may cause an exception.</description></item>
            /// <item><description>Critical: A critical exception.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Warn</para>
            /// </summary>
            [NameInMap("Severity")]
            [Validation(Required=false)]
            public string Severity { get; set; }

            /// <summary>
            /// <para>The status of the diagnostic report. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>Running</description></item>
            /// <item><description>Success</description></item>
            /// <item><description>TimeOut</description></item>
            /// <item><description>Fail</description></item>
            /// </list>
            /// <para>The Severity and Events fields are valid only when Status is set to Success.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Success</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>AAA478A0-BEE6-1D42-BEB6-A9CFEAD6****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of returned entries.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public int? TotalCount { get; set; }

    }

}
