// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentCore20260804.Models
{
    public class RefreshAgentFileUsageResponseBody : TeaModel {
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
        /// <para>The business result of refreshing the file space usage of the agent.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public RefreshAgentFileUsageResponseBodyData Data { get; set; }
        public class RefreshAgentFileUsageResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The identifier of the capacity refresh, which can be used to match the refresh in subsequent usage queries.</para>
            /// 
            /// <b>Example:</b>
            /// <para>r1</para>
            /// </summary>
            [NameInMap("refreshId")]
            [Validation(Required=false)]
            public string RefreshId { get; set; }

        }

        /// <summary>
        /// <para>The HTTP status code returned by the operation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>202</para>
        /// </summary>
        [NameInMap("httpStatusCode")]
        [Validation(Required=false)]
        public int? HttpStatusCode { get; set; }

        /// <summary>
        /// <para>The description of the call result.</para>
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
