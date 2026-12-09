// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Pai_dlc20201203.Models
{
    public class GetJobPagedEventsRequest : TeaModel {
        /// <summary>
        /// <para>The end time of the time range for the query. Events within the [StartTime, EndTime) interval are queried. The time is in UTC. If the job is running, the default value is the current time. If the job has finished or stopped, the default value is the end time of the job.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2020-11-08T18:00:00Z</para>
        /// </summary>
        [NameInMap("EndTime")]
        [Validation(Required=false)]
        public string EndTime { get; set; }

        /// <summary>
        /// <para>The search keyword. If this parameter is not empty, the searched events are returned. If this parameter is left empty, all events are returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Error</para>
        /// </summary>
        [NameInMap("KeyWords")]
        [Validation(Required=false)]
        public string KeyWords { get; set; }

        /// <summary>
        /// <para>The maximum number of events to return.</para>
        /// 
        /// <b>Example:</b>
        /// <para>100</para>
        /// </summary>
        [NameInMap("MaxLines")]
        [Validation(Required=false)]
        public int? MaxLines { get; set; }

        /// <summary>
        /// <para>The offset for paging events. The starting value is 0. Default value: 0.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("Offset")]
        [Validation(Required=false)]
        public int? Offset { get; set; }

        /// <summary>
        /// <para>The IDs of the job pods to query. Separate multiple pod IDs with commas (,). If this parameter is left empty, events of all nodes are returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>dlcxxxxxxx-master-0,dlcxxxxxxx-worker-0</para>
        /// </summary>
        [NameInMap("Pods")]
        [Validation(Required=false)]
        public string Pods { get; set; }

        /// <summary>
        /// <para>Specifies whether to search logs in reverse order. If this parameter is set to true, logs with an offset less than the specified offset are searched, and the returned logs are sorted in reverse chronological order. If this parameter is set to false, logs are returned in normal order.</para>
        /// </summary>
        [NameInMap("Reverse")]
        [Validation(Required=false)]
        public bool? Reverse { get; set; }

        /// <summary>
        /// <para>The start time of the time range for the query. Events within the [StartTime, EndTime) interval are queried. If this parameter is left empty, the start time of the job is used by default.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2020-11-08T16:00:00Z</para>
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
