// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.OssSddp20240222.Models
{
    public class SddpBatchCreateTasksRequest : TeaModel {
        /// <summary>
        /// <para>The list of bucket names, separated by commas. The names must be unique, and all buckets must reside in the region specified by BucketRegionId.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example-archive,example-logs</para>
        /// </summary>
        [NameInMap("BucketList")]
        [Validation(Required=false)]
        public string BucketList { get; set; }

        /// <summary>
        /// <para>The ID of the OSS region where the buckets reside. Specify this region when you call the operation.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("BucketRegionId")]
        [Validation(Required=false)]
        public string BucketRegionId { get; set; }

        /// <summary>
        /// <para>The number of concurrent scanning tasks. The value must be a positive integer. Default value: 4.</para>
        /// 
        /// <b>Example:</b>
        /// <para>4</para>
        /// </summary>
        [NameInMap("Concurrency")]
        [Validation(Required=false)]
        public int? Concurrency { get; set; }

        /// <summary>
        /// <para>Specifies whether to scan based on the incremental window. Set this parameter to true if the periodic task only needs to check new or modified objects within the window. Set this parameter to false or omit it if you want to scan the configured scope in each round. The sampling and directory depth configurations in UnStructIdentifyRange still apply.</para>
        /// </summary>
        [NameInMap("IncrementScan")]
        [Validation(Required=false)]
        public bool? IncrementScan { get; set; }

        /// <summary>
        /// <para>Specifies whether to start the first scan as soon as possible. Set this parameter to true if you enable the identification feature for the first time and want to obtain results as soon as possible. Set this parameter to false or omit it if you want the scan to start at the beginning of the scheduled period.</para>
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
        /// <para>The periodic scheduling configuration. Pass a serialized JSON object string when you call the operation.</para>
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
        /// <td>intervalType</td>
        /// <td>string</td>
        /// <td>Yes</td>
        /// <td>The scheduling interval. Valid values: EveryDay, EveryWeek, and EveryMonth.</td>
        /// </tr>
        /// <tr>
        /// <td>runHour</td>
        /// <td>integer</td>
        /// <td>Yes</td>
        /// <td>The hour at which the task is scheduled to run. Valid values: 0 to 23.</td>
        /// </tr>
        /// <tr>
        /// <td>runMinute</td>
        /// <td>integer</td>
        /// <td>Yes</td>
        /// <td>The minute at which the task is scheduled to run. Valid values: 0 to 59.</td>
        /// </tr>
        /// <tr>
        /// <td>intervalDate</td>
        /// <td>string</td>
        /// <td>Required for weekly or monthly schedules</td>
        /// <td>The day within the period. Specify a numeric string, such as &quot;1&quot;. This parameter can be omitted for daily schedules.</td>
        /// </tr>
        /// </tbody></table>
        /// <list type="bullet">
        /// <item><description>EveryDay: The task is scheduled at the specified time every day. This is suitable for buckets that are updated frequently. You can omit intervalDate.</description></item>
        /// <item><description>EveryWeek: The task is scheduled on the selected days of the week. This is suitable for weekly summary objects. Valid values for intervalDate: 1 to 7, which correspond to Monday to Sunday.</description></item>
        /// <item><description>EveryMonth: The task is scheduled on the selected days of the month. This is suitable for monthly archiving. Valid values for intervalDate: 1 to 28.</description></item>
        /// </list>
        /// <para>For example, schedule the task to run at 02:00 every Monday.</para>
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
        /// <para>The scanning scope. Pass a serialized JSON object string when you call the operation. The bucket names and their order in bucketList must exactly match those in BucketList. All buckets share the same scope and sampling configurations.</para>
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
        /// <td>type</td>
        /// <td>integer</td>
        /// <td>Yes</td>
        /// <td>The scope type. 0: the entire bucket. This is suitable for unified identification by bucket. 1: specific objects selected by using include and exclude. This is suitable for limiting business directories or excluding archive directories.</td>
        /// </tr>
        /// <tr>
        /// <td>bucketList</td>
        /// <td>string[]</td>
        /// <td>Yes</td>
        /// <td>The list of bucket names to scan.</td>
        /// </tr>
        /// <tr>
        /// <td>include</td>
        /// <td>object</td>
        /// <td>No</td>
        /// <td>Optional when type is set to 1. Retains only objects that meet the configured inclusion conditions. If omitted, no inclusion scope is specified.</td>
        /// </tr>
        /// <tr>
        /// <td>exclude</td>
        /// <td>object</td>
        /// <td>No</td>
        /// <td>Optional when type is set to 1. Excludes objects that match any of the configured exclusion conditions. If omitted, no objects are excluded.</td>
        /// </tr>
        /// <tr>
        /// <td>sampleRate</td>
        /// <td>integer</td>
        /// <td>No</td>
        /// <td>The denominator of the sampling ratio. Valid values: 10, 100, 1000, and 10000, which correspond to sampling ratios of 1/10, 1/100, 1/1000, and 1/10000. If omitted, a full scan is performed.</td>
        /// </tr>
        /// <tr>
        /// <td>depth</td>
        /// <td>integer</td>
        /// <td>No</td>
        /// <td>The maximum scanning depth. Valid values: 1 to 10. The depth of root-level objects is 1, and the depth of reports/a.pdf is 2. If omitted, all levels are scanned.</td>
        /// </tr>
        /// </tbody></table>
        /// <para>include and exclude use the same filtering structure. The following three keys are optional strings. Separate multiple values with commas, such as &quot;.pdf,.csv&quot;.</para>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>Key</th>
        /// <th>Matching method</th>
        /// <th>Example</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>path</td>
        /// <td>Matches any directory level where the object resides. Use directory names or relative paths without leading or trailing slashes.</td>
        /// <td>&quot;reports,finance/daily&quot;</td>
        /// </tr>
        /// <tr>
        /// <td>prefix</td>
        /// <td>Matches the file name prefix after the directory is removed.</td>
        /// <td>&quot;invoice-,report-&quot;</td>
        /// </tr>
        /// <tr>
        /// <td>fileType</td>
        /// <td>Matches the file name suffix. Use suffixes with a period to limit the file extensions.</td>
        /// <td>&quot;.pdf,.csv&quot;</td>
        /// </tr>
        /// </tbody></table>
        /// <para>For example, scan PDF and CSV files in the reports directory, exclude the reports/archive directory and its subdirectories, sample 1/100 of the files, and read up to the third level.</para>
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
