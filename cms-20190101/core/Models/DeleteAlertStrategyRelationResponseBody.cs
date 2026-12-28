// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20190101.Models
{
    public class DeleteAlertStrategyRelationResponseBody : TeaModel {
        /// <summary>
        /// <para>The business return code. A value of <c>200</c> indicates success. Business logic failure may also occur under HTTP <c>200</c>. For example, when the region to which the account belongs does not match the requested region, the business code is the string <c>403</c>. The success example of this field and the failure example of <c>Message</c> correspond to two independent calls. For field examples concatenated by supporting tools, check them item by item. The success response is based on the return of the same successful call.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The name of the alert returned when the notification policy is successfully dissociated. The value is the same as the <c>AlertName</c> in the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ecs-demo-cpu-001</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public string Data { get; set; }

        /// <summary>
        /// <para>The error message returned when the business logic fails. This field is usually omitted when the business logic succeeds. The example for this field applies only to business logic failure scenarios under HTTP <c>200</c>. When <c>Code</c> is the string <c>403</c> and <c>Message</c> contains <c>does not belong to this region</c>, it indicates that the region to which the account belongs does not match the requested region.</para>
        /// 
        /// <b>Example:</b>
        /// <para>user 1234*****<em><b>5678 does not belong to this region 12</b></em></para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The ID of the request. The field example shows a trace ID generated when the backend does not receive an upstream request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cms_1a234b56789c4d01a23456789abcdef0</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the business logic succeeded. A value of <c>true</c> indicates success, and a value of <c>false</c> indicates failure.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
