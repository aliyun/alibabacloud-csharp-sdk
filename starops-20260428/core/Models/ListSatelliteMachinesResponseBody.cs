// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.STAROps20260428.Models
{
    public class ListSatelliteMachinesResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of machines bound to the environment agent. Currently, an environment agent can be bound to at most one machine.</para>
        /// </summary>
        [NameInMap("machines")]
        [Validation(Required=false)]
        public List<ListSatelliteMachinesResponseBodyMachines> Machines { get; set; }
        public class ListSatelliteMachinesResponseBodyMachines : TeaModel {
            /// <summary>
            /// <para>The time when the machine was bound to the environment agent. The time is in ISO 8601 format (UTC) and accurate to seconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-10-13T08:00:00Z</para>
            /// </summary>
            [NameInMap("boundAt")]
            [Validation(Required=false)]
            public string BoundAt { get; set; }

            /// <summary>
            /// <para>The list of capabilities reported by the machine. This is an empty array if no capabilities are reported.</para>
            /// </summary>
            [NameInMap("capabilities")]
            [Validation(Required=false)]
            public List<Dictionary<string, object>> Capabilities { get; set; }

            /// <summary>
            /// <para>The time when the machine was last online. The time is in ISO 8601 format (UTC) and accurate to seconds. This is an empty string if the machine has never reported status.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-10-13T08:05:00Z</para>
            /// </summary>
            [NameInMap("lastSeenTime")]
            [Validation(Required=false)]
            public string LastSeenTime { get; set; }

            /// <summary>
            /// <para>The machine ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>c-0123456789abcdef</para>
            /// </summary>
            [NameInMap("machineId")]
            [Validation(Required=false)]
            public string MachineId { get; set; }

            /// <summary>
            /// <para>The basic information reported by the machine, such as the hostname, IP address, and operating system. This is an empty object if the machine has not reported any information.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;hostname&quot;:&quot;prod-host-01&quot;,&quot;os&quot;:&quot;linux&quot;,&quot;arch&quot;:&quot;amd64&quot;}</para>
            /// </summary>
            [NameInMap("machineInfo")]
            [Validation(Required=false)]
            public Dictionary<string, string> MachineInfo { get; set; }

            /// <summary>
            /// <para>The reason why the machine is offline. Valid values: NEVER_REPORTED (the machine has never reported status), DISCONNECTED (the connection is disconnected), and HEARTBEAT_TIMEOUT (the heartbeat timed out). This is an empty string when the machine is online.</para>
            /// 
            /// <b>Example:</b>
            /// <para>HEARTBEAT_TIMEOUT</para>
            /// </summary>
            [NameInMap("offlineReason")]
            [Validation(Required=false)]
            public string OfflineReason { get; set; }

            /// <summary>
            /// <para>Indicates whether the machine is currently online.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("online")]
            [Validation(Required=false)]
            public bool? Online { get; set; }

        }

        /// <summary>
        /// <para>The maximum number of entries per page used for this query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("maxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The pagination token for the next page. An empty string indicates that no more results are available.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example-next-token</para>
        /// </summary>
        [NameInMap("nextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0E5B3C2A-1D4F-4A6B-8C9D-7E1F2A3B4C5D</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of bound machines.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("total")]
        [Validation(Required=false)]
        public long? Total { get; set; }

    }

}
