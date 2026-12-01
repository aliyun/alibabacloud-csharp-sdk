// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Pai_dlc20201203.Models
{
    public class GetPodPagedLogsRequest : TeaModel {
        /// <summary>
        /// <para>Filters logs for specified containers. Separate multiple container names with commas (,).</para>
        /// 
        /// <b>Example:</b>
        /// <para>pytorch,aimaster-worker</para>
        /// </summary>
        [NameInMap("Containers")]
        [Validation(Required=false)]
        public string Containers { get; set; }

        /// <summary>
        /// <para>The end time of the time range for the query. Logs within the [StartTime, EndTime) range are queried. The time is in UTC.
        /// If the job is running, the default value is the current time. If the job has finished or stopped, the default value is the end time of the job.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-11-09T16:00:00Z</para>
        /// </summary>
        [NameInMap("EndTime")]
        [Validation(Required=false)]
        public string EndTime { get; set; }

        /// <summary>
        /// <para>Specifies whether to ignore log truncation. If this parameter is set to false, single log entries that exceed a specific length threshold are truncated in the response. If this parameter is set to true, no log entries are truncated, but the logs may be returned early.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("IgnoreTruncate")]
        [Validation(Required=false)]
        public bool? IgnoreTruncate { get; set; }

        /// <summary>
        /// <para>The keyword for search. If this parameter is not empty, only logs that contain the keyword are returned. Default value: empty, which means all logs are retrieved. For more information about search rules, see <a href="https://www.alibabacloud.com/help/en/pai/view-training-jobs#2d60e12b946si">View node logs</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Error</para>
        /// </summary>
        [NameInMap("KeyWords")]
        [Validation(Required=false)]
        public string KeyWords { get; set; }

        /// <summary>
        /// <para>The number of log lines to return for a paging query. Valid values: 0 to 500. Default value: 100. A larger value results in a longer response time. Recommended value: 100.</para>
        /// 
        /// <b>Example:</b>
        /// <para>100</para>
        /// </summary>
        [NameInMap("MaxLines")]
        [Validation(Required=false)]
        public int? MaxLines { get; set; }

        /// <summary>
        /// <para>The offset for the paging query of logs. The starting value is 0. Default value: 0.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("Offset")]
        [Validation(Required=false)]
        public int? Offset { get; set; }

        /// <summary>
        /// <para>The list of UIDs of historical nodes to be aggregated. If this parameter is left empty, the aggregated logs of the current pod and historical pods are queried by default. Separate multiple UIDs with commas (,).</para>
        /// 
        /// <b>Example:</b>
        /// <para>5e4afefa-cc1e-49cf-bc87-xxxx,3ba4f9de-c4a8-45d3-972a-75645bxxxx</para>
        /// </summary>
        [NameInMap("PodUids")]
        [Validation(Required=false)]
        public string PodUids { get; set; }

        /// <summary>
        /// <para>Specifies whether to search logs in reverse order. If this parameter is set to true, logs with an offset less than the specified value are searched, and the returned logs are sorted in reverse chronological order. If this parameter is set to false, logs are returned in normal order.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("Reverse")]
        [Validation(Required=false)]
        public bool? Reverse { get; set; }

        /// <summary>
        /// <para>The log source. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>stdout: Standard output. </description></item>
        /// <item><description>stderr: Standard error.
        /// If this parameter is left empty, logs from all sources are queried.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>stderr</para>
        /// </summary>
        [NameInMap("Source")]
        [Validation(Required=false)]
        public string Source { get; set; }

        /// <summary>
        /// <para>The start time of the time range for the query. Logs within the [StartTime, EndTime) range are queried.
        /// If this parameter is left empty, the default value is the start time of the job.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-11-08T16:00:00Z</para>
        /// </summary>
        [NameInMap("StartTime")]
        [Validation(Required=false)]
        public string StartTime { get; set; }

        /// <summary>
        /// <para>The temporary token used for authentication.</para>
        /// 
        /// <b>Example:</b>
        /// <para>eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9*****</para>
        /// </summary>
        [NameInMap("Token")]
        [Validation(Required=false)]
        public string Token { get; set; }

    }

}
