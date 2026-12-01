// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Pai_dlc20201203.Models
{
    public class GetJobPagedEventsResponseBody : TeaModel {
        /// <summary>
        /// <para>The end time of the current event query. The time is in UTC.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2020-11-08T18:00:00Z</para>
        /// </summary>
        [NameInMap("EndTime")]
        [Validation(Required=false)]
        public string EndTime { get; set; }

        /// <summary>
        /// <para>The task events returned in the current query.</para>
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
        /// <para>The offset of the last event in the current query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>109</para>
        /// </summary>
        [NameInMap("LatestEventOffest")]
        [Validation(Required=false)]
        public int? LatestEventOffest { get; set; }

        /// <summary>
        /// <para>The number of events returned in the current query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>100</para>
        /// </summary>
        [NameInMap("MaxLines")]
        [Validation(Required=false)]
        public int? MaxLines { get; set; }

        /// <summary>
        /// <para>The IDs of the requested pods.</para>
        /// </summary>
        [NameInMap("Pods")]
        [Validation(Required=false)]
        public List<string> Pods { get; set; }

        /// <summary>
        /// <para>The ID of the request. You can use the ID for troubleshooting and diagnostics.</para>
        /// 
        /// <b>Example:</b>
        /// <para>473469C7-AA6F-4DC5-B3DB-A3DC0DE3C83E</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the events are sorted in descending order. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: The events are sorted in descending order.</description></item>
        /// <item><description><b>false</b>: The events are sorted in ascending order.</description></item>
        /// </list>
        /// </summary>
        [NameInMap("Reverse")]
        [Validation(Required=false)]
        public bool? Reverse { get; set; }

        /// <summary>
        /// <para>The start time of the current event query. The time is in UTC.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2020-11-08T16:00:00Z</para>
        /// </summary>
        [NameInMap("StartTime")]
        [Validation(Required=false)]
        public string StartTime { get; set; }

        /// <summary>
        /// <para>The total number of events that match the current query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1000</para>
        /// </summary>
        [NameInMap("TotalEventsCount")]
        [Validation(Required=false)]
        public int? TotalEventsCount { get; set; }

    }

}
