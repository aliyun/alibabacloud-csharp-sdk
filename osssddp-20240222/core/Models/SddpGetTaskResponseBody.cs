// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.OssSddp20240222.Models
{
    public class SddpGetTaskResponseBody : TeaModel {
        /// <summary>
        /// <para>The unique ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>7C1D2A98-8B6C-4213-9139-861EDF84EE39</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The task details, including the scheduling configuration, scan scope, enabling status, and run time.</para>
        /// </summary>
        [NameInMap("TaskDetail")]
        [Validation(Required=false)]
        public SddpGetTaskResponseBodyTaskDetail TaskDetail { get; set; }
        public class SddpGetTaskResponseBodyTaskDetail : TeaModel {
            /// <summary>
            /// <para>The number of concurrent scans configured for the task.</para>
            /// 
            /// <b>Example:</b>
            /// <para>4</para>
            /// </summary>
            [NameInMap("Concurrency")]
            [Validation(Required=false)]
            public int? Concurrency { get; set; }

            /// <summary>
            /// <para>The time when the task was created. The value is a UNIX timestamp in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1797552000000</para>
            /// </summary>
            [NameInMap("GmtCreate")]
            [Validation(Required=false)]
            public long? GmtCreate { get; set; }

            /// <summary>
            /// <para>The ID of the recognition task.</para>
            /// 
            /// <b>Example:</b>
            /// <para>452801</para>
            /// </summary>
            [NameInMap("Id")]
            [Validation(Required=false)]
            public long? Id { get; set; }

            /// <summary>
            /// <para>Specifies whether incremental scan is enabled for the task. A value of true indicates that incremental scan is enabled. A value of false indicates that incremental scan is disabled.</para>
            /// </summary>
            [NameInMap("IncrementScan")]
            [Validation(Required=false)]
            public bool? IncrementScan { get; set; }

            /// <summary>
            /// <para>The ID of the data asset instance. This operation returns the name of the bucket that corresponds to the task.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example-archive</para>
            /// </summary>
            [NameInMap("InstanceId")]
            [Validation(Required=false)]
            public string InstanceId { get; set; }

            /// <summary>
            /// <para>The saved immediate scan option. A value of true indicates that immediate scheduling is required when the configuration is saved.</para>
            /// </summary>
            [NameInMap("InstantlyScan")]
            [Validation(Required=false)]
            public bool? InstantlyScan { get; set; }

            /// <summary>
            /// <para>The end time of the last run. The value is a UNIX timestamp in milliseconds. If the end time is not recorded, the value is empty.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1797555600000</para>
            /// </summary>
            [NameInMap("LastEndTime")]
            [Validation(Required=false)]
            public long? LastEndTime { get; set; }

            /// <summary>
            /// <para>The completion time of the last run, which corresponds to LastEndTime. The value is a UNIX timestamp in milliseconds. If the completion time is not recorded, the value is empty.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1797555600000</para>
            /// </summary>
            [NameInMap("LastFinishTime")]
            [Validation(Required=false)]
            public long? LastFinishTime { get; set; }

            /// <summary>
            /// <para>The start time of the last run. The value is a UNIX timestamp in milliseconds. If no run records exist, the value is empty.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1797552000000</para>
            /// </summary>
            [NameInMap("LastStartTime")]
            [Validation(Required=false)]
            public long? LastStartTime { get; set; }

            /// <summary>
            /// <para>The name of the recognition task, which is the bucket name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example-archive</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The ID of the OSS region.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-hangzhou</para>
            /// </summary>
            [NameInMap("RegionId")]
            [Validation(Required=false)]
            public string RegionId { get; set; }

            /// <summary>
            /// <para>The saved periodic scheduling configuration, returned as a JSON object string. After parsing, intervalType is a string and can be EveryDay, EveryWeek, or EveryMonth. runHour and runMinute are integers. intervalDate is the date value within the period, ranging from 1 to 7 for weekly schedules and 1 to 28 for monthly schedules. For complete rules, see ScanPeriodConfig in SddpCreateTask.</para>
            /// <pre><code class="language-json">{
            ///   &quot;intervalType&quot;: &quot;EveryWeek&quot;,
            ///   &quot;intervalDate&quot;: &quot;1&quot;,
            ///   &quot;runHour&quot;: 2,
            ///   &quot;runMinute&quot;: 0
            /// }
            /// </c></pre>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;intervalType&quot;:&quot;EveryDay&quot;,&quot;runHour&quot;:2,&quot;runMinute&quot;:0}</para>
            /// </summary>
            [NameInMap("ScanPeriodConfig")]
            [Validation(Required=false)]
            public string ScanPeriodConfig { get; set; }

            /// <summary>
            /// <para>The scheduling switch of the recognition task. A value of 1 indicates that the task is enabled and allows periodic scheduling. A value of 2 indicates that the task is paused, and no subsequent periodic tasks are generated during the pause. You can modify the status by calling SddpUpdateTaskStatus.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public int? Status { get; set; }

            /// <summary>
            /// <para>The saved scan scope, returned as a JSON object string. After parsing, type is an integer. A value of 0 indicates the entire bucket, and 1 indicates filtering by conditions. bucketList is a string array. include and exclude are optional objects that contain the string keys path, prefix, and fileType. sampleRate and depth are optional integers. instantlyScan and incrementScan are booleans that record the immediate scan and incremental scan settings saved when the task is created or updated. For complete rules, see UnStructIdentifyRange in SddpCreateTask.</para>
            /// <pre><code class="language-json">{
            ///   &quot;type&quot;: 1,
            ///   &quot;bucketList&quot;: [
            ///     &quot;example-archive&quot;
            ///   ],
            ///   &quot;include&quot;: {
            ///     &quot;path&quot;: &quot;reports&quot;,
            ///     &quot;fileType&quot;: &quot;.pdf,.csv&quot;
            ///   },
            ///   &quot;exclude&quot;: {
            ///     &quot;path&quot;: &quot;reports/archive&quot;
            ///   },
            ///   &quot;sampleRate&quot;: 100,
            ///   &quot;depth&quot;: 3,
            ///   &quot;instantlyScan&quot;: false,
            ///   &quot;incrementScan&quot;: true
            /// }
            /// </c></pre>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;type&quot;:0,&quot;bucketList&quot;:[&quot;example-archive&quot;]}</para>
            /// </summary>
            [NameInMap("UnStructIdentifyRange")]
            [Validation(Required=false)]
            public string UnStructIdentifyRange { get; set; }

        }

    }

}
