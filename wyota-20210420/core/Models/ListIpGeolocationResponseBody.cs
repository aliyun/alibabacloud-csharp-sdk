// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Wyota20210420.Models
{
    public class ListIpGeolocationResponseBody : TeaModel {
        /// <summary>
        /// <para>The status code that indicates the business processing result. You can use this code along with the error message for troubleshooting when a call fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>PARAM_ERROR</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The query result for the location of the public IP address of the terminal.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public ListIpGeolocationResponseBodyData Data { get; set; }
        public class ListIpGeolocationResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The list of locations for the public IP addresses of terminals.</para>
            /// </summary>
            [NameInMap("LocationLists")]
            [Validation(Required=false)]
            public List<string> LocationLists { get; set; }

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
        /// <para>Indicates whether the call is successful. Valid values: true: The call is successful. false: The call failed.</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
