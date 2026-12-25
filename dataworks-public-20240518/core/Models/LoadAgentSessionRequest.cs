// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class LoadAgentSessionRequest : TeaModel {
        /// <summary>
        /// <para>The ID provided by the requester, which is echoed back as is.</para>
        /// 
        /// <b>Example:</b>
        /// <para>4as3dasf654a</para>
        /// </summary>
        [NameInMap("Id")]
        [Validation(Required=false)]
        public string Id { get; set; }

        /// <summary>
        /// <para>The JSON-RPC version. Set the value to 2.0.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2.0</para>
        /// </summary>
        [NameInMap("Jsonrpc")]
        [Validation(Required=false)]
        public string Jsonrpc { get; set; }

        /// <summary>
        /// <para>The business parameters.</para>
        /// </summary>
        [NameInMap("Params")]
        [Validation(Required=false)]
        public LoadAgentSessionRequestParams Params { get; set; }
        public class LoadAgentSessionRequestParams : TeaModel {
            /// <summary>
            /// <para>The ACP extension parameters for DataWorks.</para>
            /// </summary>
            [NameInMap("Meta")]
            [Validation(Required=false)]
            public LoadAgentSessionRequestParamsMeta Meta { get; set; }
            public class LoadAgentSessionRequestParamsMeta : TeaModel {
                /// <summary>
                /// <para>In a resumable transfer scenario, pulls subsequent SSE output from the specified position.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10000</para>
                /// </summary>
                [NameInMap("BeginLogOffset")]
                [Validation(Required=false)]
                public long? BeginLogOffset { get; set; }

                /// <summary>
                /// <para>Specifies whether to query the pending interaction status. If you set this parameter to true, the system attempts to return hasActivePrompt and pendingInteractions in the Result._meta of the final history frame to verify unanswered questions or pending approval requests when resuming a session. If this parameter is omitted or set to false, the original loading behavior applies. The history can still be returned when the status query is unavailable. The absence of status fields indicates that the status is unknown. An empty list in an archived snapshot does not indicate that there are no pending interaction requests.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("IncludePendingInteractions")]
                [Validation(Required=false)]
                public bool? IncludePendingInteractions { get; set; }

                /// <summary>
                /// <para>Specifies whether the scenario is a resumable transfer. In scenarios where the SSE stream is unstable, such as network instability causing the SSE stream to be interrupted, you can use this flag to indicate that SSE return data should be repulled from the breakpoint position.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("IsReload")]
                [Validation(Required=false)]
                public bool? IsReload { get; set; }

            }

            /// <summary>
            /// <para>The ID of the target session. If the session does not exist, an SSE error frame is returned.</para>
            /// 
            /// <b>Example:</b>
            /// <para>sess_0f12abc34</para>
            /// </summary>
            [NameInMap("SessionId")]
            [Validation(Required=false)]
            public string SessionId { get; set; }

        }

    }

}
