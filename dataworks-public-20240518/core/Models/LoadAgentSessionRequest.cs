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
        /// <para>The JSON-RPC version. The value is always <c>2.0</c>.</para>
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
                /// <para>The offset from which to retrieve subsequent SSE output when resuming an interrupted stream.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10000</para>
                /// </summary>
                [NameInMap("BeginLogOffset")]
                [Validation(Required=false)]
                public long? BeginLogOffset { get; set; }

                /// <summary>
                /// <para>Specifies whether to resume an interrupted SSE stream. For example, if an unstable network connection interrupts the stream, use this flag to retrieve the remaining data from the saved offset.</para>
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
