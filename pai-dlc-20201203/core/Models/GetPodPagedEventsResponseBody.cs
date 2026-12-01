// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Pai_dlc20201203.Models
{
    public class GetPodPagedEventsResponseBody : TeaModel {
        /// <summary>
        /// <para>The end time of the event query. The time is in UTC.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2020-11-08T18:00:00Z</para>
        /// </summary>
        [NameInMap("EndTime")]
        [Validation(Required=false)]
        public string EndTime { get; set; }

        /// <summary>
        /// <para>The list of job events returned in this query.</para>
        /// </summary>
        [NameInMap("Events")]
        [Validation(Required=false)]
        public List<EventInfo> Events { get; set; }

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
        /// <para>The offset of the last event in this query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>109</para>
        /// </summary>
        [NameInMap("LatestEventOffset")]
        [Validation(Required=false)]
        public int? LatestEventOffset { get; set; }

        /// <summary>
        /// <para>The number of events returned in this query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>100</para>
        /// </summary>
        [NameInMap("MaxLines")]
        [Validation(Required=false)]
        public int? MaxLines { get; set; }

        /// <summary>
        /// <para>The ID of the job node to which the events to be queried belong.</para>
        /// 
        /// <b>Example:</b>
        /// <para>dlcxxxxxx-master-0</para>
        /// </summary>
        [NameInMap("PodId")]
        [Validation(Required=false)]
        public string PodId { get; set; }

        /// <summary>
        /// <para>The list of pod UIDs in the request.</para>
        /// </summary>
        [NameInMap("PodUids")]
        [Validation(Required=false)]
        public List<string> PodUids { get; set; }

        /// <summary>
        /// <para>The request ID, which is used for diagnostics and troubleshooting.</para>
        /// 
        /// <b>Example:</b>
        /// <para>473469C7-AA6F-4DC5-B3DB-A3DC0DE3C83E</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Specifies whether to sort events in descending order. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: Sorts events in descending order.</description></item>
        /// <item><description><b>false</b>: Sorts events in ascending order.</description></item>
        /// </list>
        /// </summary>
        [NameInMap("Reverse")]
        [Validation(Required=false)]
        public bool? Reverse { get; set; }

        /// <summary>
        /// <para>The start time of the event query. The time is in UTC.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2020-11-08T16:00:00Z</para>
        /// </summary>
        [NameInMap("StartTime")]
        [Validation(Required=false)]
        public string StartTime { get; set; }

        /// <summary>
        /// <para>The total number of events that match this query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1000</para>
        /// </summary>
        [NameInMap("TotalEventsCount")]
        [Validation(Required=false)]
        public int? TotalEventsCount { get; set; }

    }

}
