// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Pai_dlc20201203.Models
{
    public class GetPodPagedLogsResponseBody : TeaModel {
        /// <summary>
        /// <para>The name of the container used to filter logs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>pytorch</para>
        /// </summary>
        [NameInMap("Container")]
        [Validation(Required=false)]
        public string Container { get; set; }

        /// <summary>
        /// <para>The information about the containers that may be associated with the node.</para>
        /// </summary>
        [NameInMap("ContainerInfo")]
        [Validation(Required=false)]
        public ContainerInfo ContainerInfo { get; set; }

        /// <summary>
        /// <para>The end time of the current log query. The time is in UTC.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2023-11-09T16:00:00Z</para>
        /// </summary>
        [NameInMap("EndTime")]
        [Validation(Required=false)]
        public string EndTime { get; set; }

        /// <summary>
        /// <para>The job ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>dlcxxxxxx</para>
        /// </summary>
        [NameInMap("JobId")]
        [Validation(Required=false)]
        public string JobId { get; set; }

        /// <summary>
        /// <para>The offset of the last log entry in the current query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>109</para>
        /// </summary>
        [NameInMap("LatestLogOffset")]
        [Validation(Required=false)]
        public int? LatestLogOffset { get; set; }

        /// <summary>
        /// <para>The list of DLC job logs returned in the current query.</para>
        /// </summary>
        [NameInMap("Logs")]
        [Validation(Required=false)]
        public List<LogInfo> Logs { get; set; }

        /// <summary>
        /// <para>The number of log entries returned in the current query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>100</para>
        /// </summary>
        [NameInMap("MaxLines")]
        [Validation(Required=false)]
        public int? MaxLines { get; set; }

        /// <summary>
        /// <para>The ID of the task node that contains the logs to query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>dlcxxxxxx-master-0</para>
        /// </summary>
        [NameInMap("PodId")]
        [Validation(Required=false)]
        public string PodId { get; set; }

        /// <summary>
        /// <para>The UIDs of the requested pods.</para>
        /// </summary>
        [NameInMap("PodUids")]
        [Validation(Required=false)]
        public List<string> PodUids { get; set; }

        /// <summary>
        /// <para>The request ID used for diagnostics and troubleshooting.</para>
        /// 
        /// <b>Example:</b>
        /// <para>473469C7-AA6F-4DC5-B3DB-A3DC0DE3C83E</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the logs are sorted in descending order. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: The logs are sorted in descending order.</description></item>
        /// <item><description><b>false</b>: The logs are sorted in ascending order.</description></item>
        /// </list>
        /// </summary>
        [NameInMap("Reverse")]
        [Validation(Required=false)]
        public bool? Reverse { get; set; }

        /// <summary>
        /// <para>The start time of the current log query. The time is in UTC.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2023-11-08T16:00:00Z</para>
        /// </summary>
        [NameInMap("StartTime")]
        [Validation(Required=false)]
        public string StartTime { get; set; }

        /// <summary>
        /// <para>The total number of aggregated log entries in the current query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1000</para>
        /// </summary>
        [NameInMap("TotalLogsCount")]
        [Validation(Required=false)]
        public int? TotalLogsCount { get; set; }

    }

}
