// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Pai_dlc20201203.Models
{
    public class GetPodPagedEventsRequest : TeaModel {
        /// <summary>
        /// <para>The end time of the time range for the query. Events within the [StartTime, EndTime) range are queried. The time is in UTC. If the job is running, the default value is the current time. If the job has finished or stopped, the default value is the end time of the job.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2020-11-08T18:00:00Z</para>
        /// </summary>
        [NameInMap("EndTime")]
        [Validation(Required=false)]
        public string EndTime { get; set; }

        /// <summary>
        /// <para>The search keyword. If this parameter is specified, the filtered events are returned. By default, this parameter is empty and all events are retrieved.</para>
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
        /// <para>The bias for paging in the paged query of events. The starting value is 0. Default value: 0.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("Offset")]
        [Validation(Required=false)]
        public int? Offset { get; set; }

        /// <summary>
        /// <para>The list of UIDs of the historical nodes to query. If this parameter is left empty, the events of the current pod and historical pods are queried by default. Multiple UIDs are concatenated into a string with commas (,).</para>
        /// 
        /// <b>Example:</b>
        /// <para>5e4afefa-cc1e-49cf-bc87-xxxx,3ba4f9de-c4a8-45d3-972a-75645bxxxx</para>
        /// </summary>
        [NameInMap("PodUids")]
        [Validation(Required=false)]
        public string PodUids { get; set; }

        /// <summary>
        /// <para>Specifies whether to search logs in reverse order. If this parameter is set to true, logs with an offset less than the specified value are searched, and the returned logs are sorted in reverse chronological order. If this parameter is set to false, logs are returned in normal order.</para>
        /// </summary>
        [NameInMap("Reverse")]
        [Validation(Required=false)]
        public bool? Reverse { get; set; }

        /// <summary>
        /// <para>The start time of the time range for the query. Events within the [StartTime, EndTime) range are queried. If this parameter is left empty, the start time of the job is used by default.</para>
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
