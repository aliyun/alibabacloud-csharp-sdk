// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.OssSddp20240222.Models
{
    public class SddpListTasksResponseBody : TeaModel {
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
        /// <para>The OSS identification tasks on the current page.</para>
        /// </summary>
        [NameInMap("Items")]
        [Validation(Required=false)]
        public List<SddpListTasksResponseBodyItems> Items { get; set; }
        public class SddpListTasksResponseBodyItems : TeaModel {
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
            /// <para>The ID of the identification task.</para>
            /// 
            /// <b>Example:</b>
            /// <para>452801</para>
            /// </summary>
            [NameInMap("Id")]
            [Validation(Required=false)]
            public long? Id { get; set; }

            /// <summary>
            /// <para>Indicates whether incremental scan is enabled for the task. A value of true indicates that incremental scan is enabled, and a value of false indicates that it is disabled.</para>
            /// </summary>
            [NameInMap("IncrementScan")]
            [Validation(Required=false)]
            public bool? IncrementScan { get; set; }

            /// <summary>
            /// <para>The ID of the data asset instance. This operation returns the name of the bucket associated with the task.</para>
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
            /// <para>The end time of the last run, which corresponds to LastEndTime. The value is a UNIX timestamp in milliseconds. This parameter is empty if the end time is not recorded.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1797555600000</para>
            /// </summary>
            [NameInMap("LastFinishTime")]
            [Validation(Required=false)]
            public long? LastFinishTime { get; set; }

            /// <summary>
            /// <para>The start time of the last run. The value is a UNIX timestamp in milliseconds. This parameter is empty if no run records are available.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1797552000000</para>
            /// </summary>
            [NameInMap("LastStartTime")]
            [Validation(Required=false)]
            public long? LastStartTime { get; set; }

            /// <summary>
            /// <para>The name of the identification task. The task name is the bucket name.</para>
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
            /// <para>The scheduling status of the identification task. Valid values: <c>1</c> (Enabled, which allows periodic scheduling) and <c>2</c> (Paused, during which no subsequent periodic tasks are generated). You can call the SddpUpdateTaskStatus operation to modify the status.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public int? Status { get; set; }

            /// <summary>
            /// <para>The saved scan scope, returned as a JSON object string. After parsing, type is an integer. A value of <c>0</c> indicates the entire bucket, and <c>1</c> indicates filtering by condition. bucketList is a string array. include and exclude are optional objects that contain the string keys path, prefix, and fileType. sampleRate and depth are optional integers. instantlyScan and incrementScan are booleans that record the immediate scan and incremental scan settings saved when the task is created or updated. For complete rules, see UnStructIdentifyRange in SddpCreateTask.</para>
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

        /// <summary>
        /// <para>The number of entries returned per page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>7C1D2A98-8B6C-4213-9139-861EDF84EE39</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of entries that meet the query conditions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>12</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public long? TotalCount { get; set; }

    }

}
