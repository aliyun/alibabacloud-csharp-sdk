// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.QwenCreate20261120.Models
{
    public class ActivateQwenCreateApiResponseBody : TeaModel {
        /// <summary>
        /// <para>The result code of the request. <c>OK</c> indicates that the API operation returned the activation result. To check whether the service is activated, refer to <c>data.status</c>. If an error occurs, the corresponding error code is returned, such as <c>BAD_REQUEST</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>OK</para>
        /// </summary>
        [NameInMap("code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The activation result for the Alibaba Cloud account to which the caller belongs, including the activation status and the reason if applicable. If a RAM user calls this operation, the result of the parent Alibaba Cloud account is returned.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public ActivateQwenCreateApiResponseBodyData Data { get; set; }
        public class ActivateQwenCreateApiResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The reason for failure or unsubscription when the status is <c>FAILED</c>, or the items to be verified when the status is <c>PENDING_CONFIRMATION</c>. This field is omitted when the status is <c>ACTIVE</c> or <c>ACTIVATING</c>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>The service has been unsubscribed and reactivation is not supported in the current period</para>
            /// </summary>
            [NameInMap("failMessage")]
            [Validation(Required=false)]
            public string FailMessage { get; set; }

            /// <summary>
            /// <para>The activation status. Valid values: <c>ACTIVATING</c>: The activation is in progress. <c>ACTIVE</c>: The service is activated. <c>FAILED</c>: The activation failed or the service is unsubscribed. <c>PENDING_CONFIRMATION</c>: The order or activation result is not confirmed. Contact technical support to verify the original order.</para>
            /// 
            /// <b>Example:</b>
            /// <para>FAILED</para>
            /// </summary>
            [NameInMap("status")]
            [Validation(Required=false)]
            public string Status { get; set; }

        }

        /// <summary>
        /// <para>The text description of <c>code</c>. If <c>code</c> is <c>OK</c>, the value is <c>success</c>. If the activation fails or the order needs to be verified, refer to <c>data.failMessage</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The ID of the request. Provide this value when you troubleshoot API call issues or contact technical support.</para>
        /// 
        /// <b>Example:</b>
        /// <para>demo-request-001</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
