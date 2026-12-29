// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.OssSddp20240222.Models
{
    public class SddpBatchCreateTasksRequest : TeaModel {
        /// <summary>
        /// <para>The list of bucket names, separated by commas. The names must be unique, and all buckets must be located in the region specified by BucketRegionId.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example-archive,example-logs</para>
        /// </summary>
        [NameInMap("BucketList")]
        [Validation(Required=false)]
        public string BucketList { get; set; }

        /// <summary>
        /// <para>The region ID of the OSS region to which the buckets belong. Specify this region when you call the operation.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("BucketRegionId")]
        [Validation(Required=false)]
        public string BucketRegionId { get; set; }

        /// <summary>
        /// <para>The number of concurrent scans. The value must be a positive integer. Default value: 4.</para>
        /// 
        /// <b>Example:</b>
        /// <para>4</para>
        /// </summary>
        [NameInMap("Concurrency")]
        [Validation(Required=false)]
        public int? Concurrency { get; set; }

        /// <summary>
        /// <para>Specifies whether to scan based on the incremental window. Set to true if the periodic task only needs to check newly added or modified objects within the window. Set to false or omit this parameter if you want to scan the configured scope in each round. The sampling and directory depth configurations in UnStructIdentifyRange still apply.</para>
        /// </summary>
        [NameInMap("IncrementScan")]
        [Validation(Required=false)]
        public bool? IncrementScan { get; set; }

        /// <summary>
        /// <para>Specifies whether to start the first scan as soon as possible. Set to true if you are enabling recognition for the first time and want to obtain results as soon as possible. Set to false or omit this parameter if you want to start at the scheduled time.</para>
        /// </summary>
        [NameInMap("InstantlyScan")]
        [Validation(Required=false)]
        public bool? InstantlyScan { get; set; }

        /// <summary>
        /// <para>The language of the localizable text in the response. Common values are zh_cn (Simplified Chinese) and en_us (English).</para>
        /// 
        /// <b>Example:</b>
        /// <para>zh_cn</para>
        /// </summary>
        [NameInMap("Lang")]
        [Validation(Required=false)]
        public string Lang { get; set; }

        /// <summary>
        /// <para>The periodic scheduling configuration. Specify a serialized JSON object string when you call the operation.</para>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>Key</th>
        /// <th>JSON type</th>
        /// <th>Required</th>
        /// <th>Description</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td><c>intervalType</c></td>
        /// <td>string</td>
        /// <td>Yes</td>
        /// <td>The scheduling interval. Valid values: <c>EveryDay</c>, <c>EveryWeek</c>, and <c>EveryMonth</c>.</td>
        /// </tr>
        /// <tr>
        /// <td><c>runHour</c></td>
        /// <td>integer</td>
        /// <td>Yes</td>
        /// <td>The hour of the scheduled execution, ranging from 0 to 23.</td>
        /// </tr>
        /// <tr>
        /// <td><c>runMinute</c></td>
        /// <td>integer</td>
        /// <td>Yes</td>
        /// <td>The minute of the scheduled execution, ranging from 0 to 59.</td>
        /// </tr>
        /// <tr>
        /// <td><c>intervalDate</c></td>
        /// <td>string</td>
        /// <td>Required for weekly or monthly scheduling</td>
        /// <td>The day within the interval. Specify a numeric string, such as <c>&quot;1&quot;</c>. This parameter can be omitted for daily scheduling.</td>
        /// </tr>
        /// </tbody></table>
        /// <list type="bullet">
        /// <item><description><c>EveryDay</c>: Schedules the task at the specified time every day. This is suitable for buckets with high-frequency updates. You can omit intervalDate.</description></item>
        /// <item><description><c>EveryWeek</c>: Schedules the task on the selected days of the week. This is suitable for weekly aggregated objects. The value of intervalDate ranges from 1 to 7, which correspond to Monday to Sunday.</description></item>
        /// <item><description><c>EveryMonth</c>: Schedules the task on the selected days of the month. This is suitable for monthly archiving. The value of intervalDate ranges from 1 to 28.</description></item>
        /// </list>
        /// <para>For example, to schedule the task at 02:00 every Monday:</para>
        /// <pre><code class="language-json">{
        ///   &quot;intervalType&quot;: &quot;EveryWeek&quot;,
        ///   &quot;intervalDate&quot;: &quot;1&quot;,
        ///   &quot;runHour&quot;: 2,
        ///   &quot;runMinute&quot;: 0
        /// }
        /// </c></pre>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;intervalType&quot;:&quot;EveryDay&quot;,&quot;runHour&quot;:2,&quot;runMinute&quot;:0}</para>
        /// </summary>
        [NameInMap("ScanPeriodConfig")]
        [Validation(Required=false)]
        public string ScanPeriodConfig { get; set; }

        /// <summary>
        /// <para>The scan scope. Specify a serialized JSON object string when you call the operation. The bucket names and their order in bucketList must exactly match those in BucketList. All buckets share the same scope and sampling configuration.</para>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>Key</th>
        /// <th>JSON type</th>
        /// <th>Required</th>
        /// <th>Description</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td><c>type</c></td>
        /// <td>integer</td>
        /// <td>Yes</td>
        /// <td>The scope type. A value of <c>0</c> specifies the entire bucket, which is suitable for unified recognition by bucket. A value of <c>1</c> specifies objects based on include and exclude, which is suitable for limiting business directories or excluding archive directories.</td>
        /// </tr>
        /// <tr>
        /// <td><c>bucketList</c></td>
        /// <td>string[]</td>
        /// <td>Yes</td>
        /// <td>The list of bucket names to scan.</td>
        /// </tr>
        /// <tr>
        /// <td><c>include</c></td>
        /// <td>object</td>
        /// <td>No</td>
        /// <td>Optional when <c>type=1</c>. Retains only objects that meet the configured inclusion conditions. If omitted, the inclusion scope is not limited.</td>
        /// </tr>
        /// <tr>
        /// <td><c>exclude</c></td>
        /// <td>object</td>
        /// <td>No</td>
        /// <td>Optional when <c>type=1</c>. Excludes objects that match any configured exclusion conditions. If omitted, no objects are excluded.</td>
        /// </tr>
        /// <tr>
        /// <td><c>sampleRate</c></td>
        /// <td>integer</td>
        /// <td>No</td>
        /// <td>The denominator of the sampling ratio. Valid values: <c>10</c>, <c>100</c>, <c>1000</c>, and <c>10000</c>, which correspond to sampling ratios of 1/10, 1/100, 1/1000, and 1/10000. If omitted, a full scan is performed.</td>
        /// </tr>
        /// <tr>
        /// <td><c>depth</c></td>
        /// <td>integer</td>
        /// <td>No</td>
        /// <td>The maximum scan depth, ranging from 1 to 10. The depth of root-level objects is 1, and the depth of <c>reports/a.pdf</c> is 2. If omitted, all levels are scanned.</td>
        /// </tr>
        /// </tbody></table>
        /// <para>include and exclude use the same filtering structure. The following three keys are optional strings. Separate multiple values with commas, such as <c>&quot;.pdf,.csv&quot;</c>.</para>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>Key</th>
        /// <th>Matching method</th>
        /// <th>Example</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td><c>path</c></td>
        /// <td>Matches any directory level where the object is located. Use directory names or relative paths without leading or trailing slashes.</td>
        /// <td><c>&quot;reports,finance/daily&quot;</c></td>
        /// </tr>
        /// <tr>
        /// <td><c>prefix</c></td>
        /// <td>Matches the file name prefix after the directory is removed.</td>
        /// <td><c>&quot;invoice-,report-&quot;</c></td>
        /// </tr>
        /// <tr>
        /// <td><c>fileType</c></td>
        /// <td>Matches the file name extension. Use extensions with a period to restrict the file type.</td>
        /// <td><c>&quot;.pdf,.csv&quot;</c></td>
        /// </tr>
        /// </tbody></table>
        /// <para>For example, to scan PDF and CSV files in the reports directory, exclude the reports/archive directory and its subdirectories, sample 1/100 of the files, and read up to the third level:</para>
        /// <pre><code class="language-json">{
        ///   &quot;type&quot;: 1,
        ///   &quot;bucketList&quot;: [
        ///     &quot;example-archive&quot;,
        ///     &quot;example-logs&quot;
        ///   ],
        ///   &quot;include&quot;: {
        ///     &quot;path&quot;: &quot;reports&quot;,
        ///     &quot;fileType&quot;: &quot;.pdf,.csv&quot;
        ///   },
        ///   &quot;exclude&quot;: {
        ///     &quot;path&quot;: &quot;reports/archive&quot;
        ///   },
        ///   &quot;sampleRate&quot;: 100,
        ///   &quot;depth&quot;: 3
        /// }
        /// </c></pre>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;type&quot;:0,&quot;bucketList&quot;:[&quot;example-archive&quot;,&quot;example-logs&quot;]}</para>
        /// </summary>
        [NameInMap("UnStructIdentifyRange")]
        [Validation(Required=false)]
        public string UnStructIdentifyRange { get; set; }

    }

}
