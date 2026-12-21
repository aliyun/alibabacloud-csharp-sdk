// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.QwenB2BChat20261219.Models
{
    public class OpenServiceResponseBody : TeaModel {
        /// <summary>
        /// <para>The details of a non-2xx error response. This field is mutually exclusive with the status, orderId, and spInstanceId fields in a normal response.</para>
        /// </summary>
        [NameInMap("error")]
        [Validation(Required=false)]
        public OpenServiceResponseBodyError Error { get; set; }
        public class OpenServiceResponseBodyError : TeaModel {
            /// <summary>
            /// <para>The error code that can be recognized by programs.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>INVALID_REQUEST</para>
            /// </summary>
            [NameInMap("code")]
            [Validation(Required=false)]
            public string Code { get; set; }

            /// <summary>
            /// <para>The error message.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>invalid request</para>
            /// </summary>
            [NameInMap("message")]
            [Validation(Required=false)]
            public string Message { get; set; }

            /// <summary>
            /// <para>The request ID of the current call.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>open-service-001</para>
            /// </summary>
            [NameInMap("requestId")]
            [Validation(Required=false)]
            public string RequestId { get; set; }

        }

        /// <summary>
        /// <para>The order ID returned when the status is OPENING or ACTIVE. This field is omitted for other statuses and has no default value.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2000000000000001</para>
        /// </summary>
        [NameInMap("orderId")]
        [Validation(Required=false)]
        public string OrderId { get; set; }

        /// <summary>
        /// <para>The ID of the service instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sp-example-001</para>
        /// </summary>
        [NameInMap("spInstanceId")]
        [Validation(Required=false)]
        public string SpInstanceId { get; set; }

        /// <summary>
        /// <para>The service activation status.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>OPENING</para>
        /// </summary>
        [NameInMap("status")]
        [Validation(Required=false)]
        public string Status { get; set; }

    }

}
