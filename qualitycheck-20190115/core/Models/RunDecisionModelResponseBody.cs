// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Qualitycheck20190115.Models
{
    public class RunDecisionModelResponseBody : TeaModel {
        /// <summary>
        /// <para>The call result code. Returns the string <c>200</c> if the call is successful, or the corresponding error code if the call fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The structured results returned by the model. <c>model</c> indicates the model actually used, and <c>answers</c> stores the answers by question ID. For example, you can retrieve the refund status from <c>Data.answers.refund.choice</c>. <c>usage</c> indicates the token usage for the entire call, and <c>latency_ms</c> indicates the model processing duration in milliseconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;model&quot;:&quot;lingque-decision-model-pro&quot;,&quot;request_id&quot;:&quot;example-model-request-id&quot;,&quot;answers&quot;:{&quot;refund&quot;:{&quot;type&quot;:&quot;choice&quot;,&quot;choice&quot;:&quot;Refunded&quot;,&quot;confidence&quot;:0.98,&quot;probabilities&quot;:{&quot;Refunded&quot;:0.98,&quot;Not refunded&quot;:0.02}}},&quot;usage&quot;:{&quot;input_tokens&quot;:82,&quot;output_tokens&quot;:49},&quot;latency_ms&quot;:90}</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public object Data { get; set; }

        /// <summary>
        /// <para>The call result message. Returns <c>successful</c> if the call is successful, or the error details if the call fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>successful</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The request ID of the API call. Provide this value when troubleshooting call issues. <c>Data.request_id</c> is the model request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>63E8B702-7E3A-4E20-87F5-9091AD8C12B6</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the request is successful. <c>true</c> indicates success, and <c>false</c> indicates failure.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
