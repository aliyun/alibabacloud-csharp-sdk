// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.APIG20240327.Models
{
    public class GetGatewayWebsocketUsageResponseBody : TeaModel {
        /// <summary>
        /// <para>The business response code. Ok is returned when the request is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Ok</para>
        /// </summary>
        [NameInMap("code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The query result that contains the WebSocket usage records for the current period.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{}</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public GetGatewayWebsocketUsageResponseBodyData Data { get; set; }
        public class GetGatewayWebsocketUsageResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The statistical basis for the usage data, such as redis_period.</para>
            /// 
            /// <b>Example:</b>
            /// <para>redis_period</para>
            /// </summary>
            [NameInMap("basis")]
            [Validation(Required=false)]
            public string Basis { get; set; }

            /// <summary>
            /// <para>Indicates whether a next page of data exists.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("hasMore")]
            [Validation(Required=false)]
            public bool? HasMore { get; set; }

            /// <summary>
            /// <para>The list of WebSocket usage records within the current metering period.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[]</para>
            /// </summary>
            [NameInMap("items")]
            [Validation(Required=false)]
            public List<Dictionary<string, object>> Items { get; set; }

        }

        /// <summary>
        /// <para>The error message. It can be omitted if the request is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>The specified gateway does not exist.</para>
        /// </summary>
        [NameInMap("message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>D0A6A1A0-8793-4C10-AB1A-2C03E770A912</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
