// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Wyota20210420.Models
{
    public class GetOrCreateAgwBindTokenResponseBody : TeaModel {
        /// <summary>
        /// <para>The status code that indicates the business processing result. If the call fails, you can use this code along with the error message for troubleshooting.</para>
        /// 
        /// <b>Example:</b>
        /// <para>PARAM_ERROR</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The gateway binding credential for the terminal group.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public GetOrCreateAgwBindTokenResponseBodyData Data { get; set; }
        public class GetOrCreateAgwBindTokenResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The expiration time of the credential.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-12-31 18:30:45:123</para>
            /// </summary>
            [NameInMap("ExpireTime")]
            [Validation(Required=false)]
            public string ExpireTime { get; set; }

            /// <summary>
            /// <para>The binding credential.</para>
            /// 
            /// <b>Example:</b>
            /// <para>AB12CD</para>
            /// </summary>
            [NameInMap("Ticket")]
            [Validation(Required=false)]
            public string Ticket { get; set; }

        }

        /// <summary>
        /// <para>The HTTP status code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>400</para>
        /// </summary>
        [NameInMap("HttpStatusCode")]
        [Validation(Required=false)]
        public int? HttpStatusCode { get; set; }

        /// <summary>
        /// <para>The error message returned when the call fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>parameter error</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The request ID used to locate the call.</para>
        /// 
        /// <b>Example:</b>
        /// <para>00000000-0000-4000-8000-000000000001</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the call was successful. A value of true indicates success, and a value of false indicates failure.</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
