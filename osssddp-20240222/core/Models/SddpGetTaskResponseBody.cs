// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.OssSddp20240222.Models
{
    public class SddpGetTaskResponseBody : TeaModel {
        /// <summary>
        /// <para>The unique identifier of the request. You can use the ID to query call records.</para>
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
            /// <para>Specifies whether incremental scanning is enabled for the task. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>true: Enabled.</description></item>
            /// <item><description>false: Disabled.</description></item>
            /// </list>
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
            /// <para>The end time of the last run. The value is a UNIX timestamp in milliseconds. This parameter is empty if the end time is not recorded.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1797555600000</para>
            /// </summary>
            [NameInMap("LastEndTime")]
            [Validation(Required=false)]
            public long? LastEndTime { get; set; }

            /// <summary>
            /// <para>The completion time of the last run, which corresponds to LastEndTime. The value is a UNIX timestamp in milliseconds. This parameter is empty if the end time is not recorded.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1797555600000</para>
            /// </summary>
            [NameInMap("LastFinishTime")]
            [Validation(Required=false)]
            public long? LastFinishTime { get; set; }

            /// <summary>
            /// <para>The start time of the last run. The value is a UNIX timestamp in milliseconds. This parameter is empty if no run records exist.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1797552000000</para>
            /// </summary>
            [NameInMap("LastStartTime")]
            [Validation(Required=false)]
            public long? LastStartTime { get; set; }

            /// <summary>
            /// <para>The name of the recognition task, which uses the bucket name.</para>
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
            /// <para>The saved periodic scheduling configuration, returned as a JSON object string. After parsing, intervalType is a string and can be <c>EveryDay</c> (daily), <c>EveryWeek</c> (weekly), or <c>EveryMonth</c> (monthly). runHour and runMinute are integers. intervalDate is the day value within the period, ranging from 1 to 7 for weekly and 1 to 28 for monthly. For complete rules, see ScanPeriodConfig in SddpCreateTask.</para>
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
            /// <para>The scheduling switch of the recognition task. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><c>1</c>: Enabled. Periodic scheduling is allowed.</description></item>
            /// <item><description><c>2</c>: Paused. Subsequent periodic tasks are not generated during the pause period.
            /// You can modify the value by calling SddpUpdateTaskStatus.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public int? Status { get; set; }

            /// <summary>
            /// <para>The saved scan scope, returned as a JSON object string. After parsing, type is an integer. Valid values: <c>0</c> (the entire bucket) and <c>1</c> (filtered by conditions). bucketList is a string array. include and exclude are optional objects that contain the string keys path, prefix, and fileType. sampleRate and depth are optional integers. instantlyScan and incrementScan are booleans, which record the immediate scan and incremental scan settings saved when the task is created or updated. For complete rules, see UnStructIdentifyRange in SddpCreateTask.</para>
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
