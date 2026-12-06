// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class PublicCreateImageScanTaskResponseBody : TeaModel {
        /// <summary>
        /// <para>The data returned when the call is successful.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public PublicCreateImageScanTaskResponseBodyData Data { get; set; }
        public class PublicCreateImageScanTaskResponseBodyData : TeaModel {
            /// <summary>
            /// <para>Specifies whether you can continue to create scan tasks. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>true</b>: You can continue to create scan tasks.</description></item>
            /// <item><description><b>false</b>: You cannot continue to create scan tasks.</description></item>
            /// </list>
            /// <remarks>
            /// <para>By default, a maximum of 10 scan tasks can run concurrently. If the number of concurrent scan tasks exceeds 10, calls to this operation to create a scan task will fail. You must wait for at least one of the existing 10 scan tasks to complete before you can create a new scan task.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("CanCreate")]
            [Validation(Required=false)]
            public bool? CanCreate { get; set; }

            /// <summary>
            /// <para>The timestamp when the image information was collected. Unit: milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1644286364150</para>
            /// </summary>
            [NameInMap("CollectTime")]
            [Validation(Required=false)]
            public long? CollectTime { get; set; }

            /// <summary>
            /// <para>The timestamp when the scan task started to run. Unit: milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1644286364150</para>
            /// </summary>
            [NameInMap("ExecTime")]
            [Validation(Required=false)]
            public long? ExecTime { get; set; }

            /// <summary>
            /// <para>The number of images that have been scanned.</para>
            /// 
            /// <b>Example:</b>
            /// <para>5</para>
            /// </summary>
            [NameInMap("FinishCount")]
            [Validation(Required=false)]
            public int? FinishCount { get; set; }

            /// <summary>
            /// <para>The progress percentage of the scan task.</para>
            /// 
            /// <b>Example:</b>
            /// <para>100</para>
            /// </summary>
            [NameInMap("Progress")]
            [Validation(Required=false)]
            public int? Progress { get; set; }

            /// <summary>
            /// <para>The execution result of the scan task. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>SUCCESS</b>: The scan task is executed successfully.</description></item>
            /// <item><description><b>TASK_NOT_SUPPORT_REGION</b>: The image is in a region that does not support scanning.</description></item>
            /// </list>
            /// <remarks>
            /// <para>For the regions supported by image security scanning, refer to the &quot;Regions supported by image security scanning&quot; table after the response parameters table in this topic.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>SUCCESS</para>
            /// </summary>
            [NameInMap("Result")]
            [Validation(Required=false)]
            public string Result { get; set; }

            /// <summary>
            /// <para>The status of the scan task. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>INIT</b>: initializing</description></item>
            /// <item><description><b>PRE_ANALYZER</b>: pre-analyzing</description></item>
            /// <item><description><b>SUCCESS</b>: successful</description></item>
            /// <item><description><b>FAIL</b>: failed</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>SUCCESS</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The ID of the scan task.</para>
            /// 
            /// <b>Example:</b>
            /// <para>a410bb3e68c217a3368bc0238c66886d</para>
            /// </summary>
            [NameInMap("TaskId")]
            [Validation(Required=false)]
            public string TaskId { get; set; }

            /// <summary>
            /// <para>The total number of images scanned.</para>
            /// 
            /// <b>Example:</b>
            /// <para>5</para>
            /// </summary>
            [NameInMap("TotalCount")]
            [Validation(Required=false)]
            public int? TotalCount { get; set; }

            /// <summary>
            /// <para>The UUIDs of the image assets, separated by commas. The UUIDs are deduplicated and limited to a maximum of 100. The number of UUIDs may be less than the value of TotalCount when regions are excluded.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10e1ed98fff326b36e72602e2d6c779e</para>
            /// </summary>
            [NameInMap("Uuids")]
            [Validation(Required=false)]
            public string Uuids { get; set; }

        }

        /// <summary>
        /// <para>The ID of the request. The ID is a unique identifier generated by Alibaba Cloud for the request and can be used to troubleshoot issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>F9353221-40F4-5F98-B73C-2803DC804033</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
