// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.QwenCreate20261120.Models
{
    public class ActivateQwenCreateApiResponseBody : TeaModel {
        /// <summary>
        /// <para>The result code of the request. <c>OK</c> indicates that the API operation has returned the activation result. Check <c>data.status</c> to determine whether the service is activated. If an error occurs, the corresponding error code is returned, such as <c>BAD_REQUEST</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>OK</para>
        /// </summary>
        [NameInMap("code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The activation result for the Alibaba Cloud account to which the caller belongs. This includes the activation status and the reason description if applicable. If a RAM user calls the operation, the result of the parent Alibaba Cloud account is returned.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public ActivateQwenCreateApiResponseBodyData Data { get; set; }
        public class ActivateQwenCreateApiResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The reason for the failure or unsubscription when the status is <c>FAILED</c>, or the items to be verified when the status is <c>PENDING_CONFIRMATION</c>. This field is omitted when the status is <c>ACTIVE</c> or <c>ACTIVATING</c>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>The service has been unsubscribed and cannot be reactivated in the current period</para>
            /// </summary>
            [NameInMap("failMessage")]
            [Validation(Required=false)]
            public string FailMessage { get; set; }

            /// <summary>
            /// <para>The activation status. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><c>ACTIVATING</c>: The activation is being processed.</description></item>
            /// <item><description><c>ACTIVE</c>: The service is activated.</description></item>
            /// <item><description><c>FAILED</c>: The activation failed or the service has been unsubscribed.</description></item>
            /// <item><description><c>PENDING_CONFIRMATION</c>: The order placement or activation result is not confirmed. Contact technical support to verify the original order.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>FAILED</para>
            /// </summary>
            [NameInMap("status")]
            [Validation(Required=false)]
            public string Status { get; set; }

        }

        /// <summary>
        /// <para>The text description of <c>code</c>. The value is <c>success</c> when <c>code</c> is <c>OK</c>. If the activation fails or the order needs to be verified, check <c>data.failMessage</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The request ID of the API call. Provide this value when you troubleshoot call issues or contact technical support.</para>
        /// 
        /// <b>Example:</b>
        /// <para>demo-request-001</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
