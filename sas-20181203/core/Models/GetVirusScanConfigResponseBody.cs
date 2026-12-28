// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class GetVirusScanConfigResponseBody : TeaModel {
        /// <summary>
        /// <para>The data returned when the call is successful.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public GetVirusScanConfigResponseBodyData Data { get; set; }
        public class GetVirusScanConfigResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The extended scan types.</para>
            /// </summary>
            [NameInMap("AdditionType")]
            [Validation(Required=false)]
            public List<string> AdditionType { get; set; }

            /// <summary>
            /// <para>The ID of the configuration.</para>
            /// <remarks>
            /// <para>You can call the <a href="~~DescribeCycleTaskList~~">DescribeCycleTaskList</a> operation to query this parameter.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>97a1fed216908e417407344e1505xxxx</para>
            /// </summary>
            [NameInMap("ConfigId")]
            [Validation(Required=false)]
            public string ConfigId { get; set; }

            /// <summary>
            /// <para>Specifies whether the task is enabled. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>1</b>: Enabled.</description></item>
            /// <item><description><b>0</b>: Disabled.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("Enable")]
            [Validation(Required=false)]
            public int? Enable { get; set; }

            /// <summary>
            /// <para>The interval period.</para>
            /// 
            /// <b>Example:</b>
            /// <para>7</para>
            /// </summary>
            [NameInMap("IntervalPeriod")]
            [Validation(Required=false)]
            public int? IntervalPeriod { get; set; }

            /// <summary>
            /// <para>The unit of the scan period. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>day</b>: Day.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>day</para>
            /// </summary>
            [NameInMap("PeriodUnit")]
            [Validation(Required=false)]
            public string PeriodUnit { get; set; }

            /// <summary>
            /// <para>The scan path information required for a custom scan.</para>
            /// </summary>
            [NameInMap("ScanPath")]
            [Validation(Required=false)]
            public List<string> ScanPath { get; set; }

            /// <summary>
            /// <para>The scan type for virus scanning. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>system</b>: System scan.</description></item>
            /// <item><description><b>user</b>: Custom scan.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>user</para>
            /// </summary>
            [NameInMap("ScanType")]
            [Validation(Required=false)]
            public string ScanType { get; set; }

            /// <summary>
            /// <para>The key value that stores asset information.</para>
            /// <remarks>
            /// <para>You can call the <a href="~~GetAssetSelectionConfig~~">GetAssetSelectionConfig</a> operation to query this parameter.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>345ddbea-a57f-437e-832f-fb7a1202xxxx</para>
            /// </summary>
            [NameInMap("SelectionKey")]
            [Validation(Required=false)]
            public string SelectionKey { get; set; }

            /// <summary>
            /// <para>The end time of the task, in hours.</para>
            /// 
            /// <b>Example:</b>
            /// <para>6</para>
            /// </summary>
            [NameInMap("TargetEndTime")]
            [Validation(Required=false)]
            public int? TargetEndTime { get; set; }

            /// <summary>
            /// <para>The start time of the task, in hours.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("TargetStartTime")]
            [Validation(Required=false)]
            public int? TargetStartTime { get; set; }

            /// <summary>
            /// <para>The task type. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>VIRUS_VUL_SCHEDULE_SCAN</b>: Virus scan.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>VIRUS_VUL_SCHEDULE_SCAN</para>
            /// </summary>
            [NameInMap("TaskType")]
            [Validation(Required=false)]
            public string TaskType { get; set; }

        }

        /// <summary>
        /// <para>The ID of the request. This is a unique identifier generated by Alibaba Cloud for the request and can be used to troubleshoot and locate issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>028CF634-5268-5660-9575-48C9ED6BDEFC</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
