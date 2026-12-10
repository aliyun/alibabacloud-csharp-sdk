// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentCore20260804.Models
{
    public class GetAgentFileUsageResponseBody : TeaModel {
        /// <summary>
        /// <para>The business result code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SUCCESS</para>
        /// </summary>
        [NameInMap("code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The business result of querying the file space usage of the agent.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public GetAgentFileUsageResponseBodyData Data { get; set; }
        public class GetAgentFileUsageResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The list of operations allowed under the current capacity and availability state.</para>
            /// </summary>
            [NameInMap("allowedActions")]
            [Validation(Required=false)]
            public List<string> AllowedActions { get; set; }

            /// <summary>
            /// <para>The number of available bytes for the current agent after deducting the total used and reserved bytes.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2000000000</para>
            /// </summary>
            [NameInMap("availableBytes")]
            [Validation(Required=false)]
            public long? AvailableBytes { get; set; }

            /// <summary>
            /// <para>The time when the capacity was last successfully checked, in RFC 3339 format.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-11-30T01:00:00Z</para>
            /// </summary>
            [NameInMap("lastCheckedAt")]
            [Validation(Required=false)]
            public string LastCheckedAt { get; set; }

            /// <summary>
            /// <para>The byte limit shared by the current agent.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10000000000</para>
            /// </summary>
            [NameInMap("limitBytes")]
            [Validation(Required=false)]
            public long? LimitBytes { get; set; }

            /// <summary>
            /// <para>The URL of the storage management page.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="https://console.example.invalid/storage">https://console.example.invalid/storage</a></para>
            /// </summary>
            [NameInMap("manageUrl")]
            [Validation(Required=false)]
            public string ManageUrl { get; set; }

            /// <summary>
            /// <para>The identifier of the capacity recheck, which can be used to match the recheck in subsequent usage queries.</para>
            /// 
            /// <b>Example:</b>
            /// <para>r1</para>
            /// </summary>
            [NameInMap("refreshId")]
            [Validation(Required=false)]
            public string RefreshId { get; set; }

            /// <summary>
            /// <para>The state of the latest capacity recheck.</para>
            /// 
            /// <b>Example:</b>
            /// <para>IDLE</para>
            /// </summary>
            [NameInMap("refreshState")]
            [Validation(Required=false)]
            public string RefreshState { get; set; }

            /// <summary>
            /// <para>The total number of reserved bytes across all file spaces of the current agent.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("reservedBytes")]
            [Validation(Required=false)]
            public long? ReservedBytes { get; set; }

            /// <summary>
            /// <para>The number of bytes used in the currently selected space. This field is empty if the value is unknown.</para>
            /// 
            /// <b>Example:</b>
            /// <para>256</para>
            /// </summary>
            [NameInMap("scopeUsedBytes")]
            [Validation(Required=false)]
            public long? ScopeUsedBytes { get; set; }

            /// <summary>
            /// <para>The capacity availability state of the current agent.</para>
            /// 
            /// <b>Example:</b>
            /// <para>NEAR</para>
            /// </summary>
            [NameInMap("state")]
            [Validation(Required=false)]
            public string State { get; set; }

            /// <summary>
            /// <para>The storage mode of the file space.</para>
            /// 
            /// <b>Example:</b>
            /// <para>PLATFORM</para>
            /// </summary>
            [NameInMap("storageMode")]
            [Validation(Required=false)]
            public string StorageMode { get; set; }

            /// <summary>
            /// <para>The total number of bytes used across all file spaces of the current agent.</para>
            /// 
            /// <b>Example:</b>
            /// <para>8000000000</para>
            /// </summary>
            [NameInMap("usedBytes")]
            [Validation(Required=false)]
            public long? UsedBytes { get; set; }

        }

        /// <summary>
        /// <para>The HTTP status code returned by the operation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("httpStatusCode")]
        [Validation(Required=false)]
        public int? HttpStatusCode { get; set; }

        /// <summary>
        /// <para>The result description of the call.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The unique identifier of the request, which can be used to locate the call record.</para>
        /// 
        /// <b>Example:</b>
        /// <para>req-example</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the call was successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
