// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Agency20250227.Models
{
    public class LeadsProcessRecordsResponseBody : TeaModel {
        /// <summary>
        /// <para>The details of the access denial when the RAM user does not have the required permissions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>None</para>
        /// </summary>
        [NameInMap("AccessDeniedDetail")]
        [Validation(Required=false)]
        public string AccessDeniedDetail { get; set; }

        /// <summary>
        /// <para>The status code of the response. A value of 200 indicates success.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The returned data.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[]</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public List<LeadsProcessRecordsResponseBodyData> Data { get; set; }
        public class LeadsProcessRecordsResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The outbound call summary.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;Communication script&quot;:&quot;Opening greeting, stating partner identity and ending with an apology&quot;,&quot;Customer intention&quot;:{&quot;Intention&quot;:&quot;None&quot;,&quot;Explicitly refused&quot;:&quot;No&quot;},&quot;Cloud resource status&quot;:&quot;Not mentioned&quot;,&quot;Contact information&quot;:{&quot;Provided&quot;:&quot;No&quot;,&quot;Contact information&quot;:&quot;None&quot;},&quot;Next steps&quot;:{&quot;Mentioned&quot;:&quot;No&quot;,&quot;Follow-up measures&quot;:&quot;None&quot;}}</para>
            /// </summary>
            [NameInMap("CallSummary")]
            [Validation(Required=false)]
            public string CallSummary { get; set; }

            /// <summary>
            /// <para>The feedback information.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Contacted the customer and obtained the contact information. The customer scenario is an office scenario. A customer visit will be arranged later</para>
            /// </summary>
            [NameInMap("FeedbackInfo")]
            [Validation(Required=false)]
            public string FeedbackInfo { get; set; }

            /// <summary>
            /// <para>The creation time. The value is a millisecond timestamp.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1765937045000</para>
            /// </summary>
            [NameInMap("GmtCreate")]
            [Validation(Required=false)]
            public long? GmtCreate { get; set; }

            /// <summary>
            /// <para>The status after the change.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("LeadsStatusAfter")]
            [Validation(Required=false)]
            public int? LeadsStatusAfter { get; set; }

            /// <summary>
            /// <para>The status before the change.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("LeadsStatusBefore")]
            [Validation(Required=false)]
            public int? LeadsStatusBefore { get; set; }

            /// <summary>
            /// <para>The reason for no intention. This field is filled when the status is 3. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>refuse: The customer explicitly refused to be contacted.</description></item>
            /// <item><description>competitor: The customer is already using a competitor&quot;s product.</description></item>
            /// <item><description>closed: The customer&quot;s business is closed.</description></item>
            /// <item><description>unreachable: The customer is unreachable.</description></item>
            /// <item><description>other: Other reasons.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>refuse</para>
            /// </summary>
            [NameInMap("NoIntentionReason")]
            [Validation(Required=false)]
            public string NoIntentionReason { get; set; }

            /// <summary>
            /// <para>The name of the operator.</para>
            /// <list type="bullet">
            /// <item><description>If the operation is performed by the Alibaba Cloud account, the value is the UID of the Alibaba Cloud account.</description></item>
            /// <item><description>If the operation is performed by a RAM user, the value is the UID of the RAM user.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para><a href="mailto:finance@cathay-ins.com.cn">finance@cathay-ins.com.cn</a></para>
            /// </summary>
            [NameInMap("OperatorName")]
            [Validation(Required=false)]
            public string OperatorName { get; set; }

            /// <summary>
            /// <para>The record type. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>create: The lead is created.</description></item>
            /// <item><description>change: The status is changed.</description></item>
            /// <item><description>update: The feedback information is updated.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>create</para>
            /// </summary>
            [NameInMap("RecordType")]
            [Validation(Required=false)]
            public string RecordType { get; set; }

        }

        /// <summary>
        /// <para>The HTTP status code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("HttpStatusCode")]
        [Validation(Required=false)]
        public int? HttpStatusCode { get; set; }

        /// <summary>
        /// <para>The message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Success</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        [NameInMap("Msg")]
        [Validation(Required=false)]
        public string Msg { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>9C14ADFE-DF0A-54D4-8BD5-45D0839246B4</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
