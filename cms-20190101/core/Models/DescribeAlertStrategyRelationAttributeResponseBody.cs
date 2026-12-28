// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20190101.Models
{
    public class DescribeAlertStrategyRelationAttributeResponseBody : TeaModel {
        /// <summary>
        /// <para>The business result code. The string <c>200</c> is returned when the request is processed successfully. The success example for this field and the failure example with the business code <c>400</c> for <c>Message</c> correspond to two separate requests when you invoke the API. For success messages, refer to the response returned when you successfully invoke the API. The mixed example assembled by the supporting tool is provided only to demonstrate the values of each field.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The association record between the alert rule and the notification policy, which includes the alert rule name and the notification policy UUID.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public AlertStrategyRelation Data { get; set; }

        /// <summary>
        /// <para>The error message returned when the request fails. This field is usually omitted when the business processing succeeds. The field example applies to a parameter validation failure scenario where the HTTP status code is 200 and the business code is the string <c>400</c>. The business field snippet in this failure response is <c>{&quot;Code&quot;:&quot;400&quot;,&quot;Message&quot;:&quot;invalid request paramter&quot;}</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>invalid request paramter</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>12A3B456-C789-4D01-A2EF-3A45BC6DE789</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the request is processed successfully. A value of true indicates success, and a value of false indicates failure.</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
