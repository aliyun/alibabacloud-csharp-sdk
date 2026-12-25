// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Agency20250227.Models
{
    public class IntelligenceProcessRecordsResponseBody : TeaModel {
        /// <summary>
        /// <para>The details of the access denial when RAM permissions are insufficient.</para>
        /// 
        /// <b>Example:</b>
        /// <para>None</para>
        /// </summary>
        [NameInMap("AccessDeniedDetail")]
        [Validation(Required=false)]
        public string AccessDeniedDetail { get; set; }

        /// <summary>
        /// <para>The status code.</para>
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
        public List<IntelligenceProcessRecordsResponseBodyData> Data { get; set; }
        public class IntelligenceProcessRecordsResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The feedback information.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Interested. The customer has placed an order</para>
            /// </summary>
            [NameInMap("FeedbackInfo")]
            [Validation(Required=false)]
            public string FeedbackInfo { get; set; }

            /// <summary>
            /// <para>The creation time.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-05-07 10:27:46</para>
            /// </summary>
            [NameInMap("GmtCreate")]
            [Validation(Required=false)]
            public string GmtCreate { get; set; }

            /// <summary>
            /// <para>The reason for no intention.</para>
            /// </summary>
            [NameInMap("NoIntentionReason")]
            [Validation(Required=false)]
            public string NoIntentionReason { get; set; }

            /// <summary>
            /// <para>The operator.</para>
            /// <list type="bullet">
            /// <item><description>If the operation is performed by the primary account, the value is the UID of the primary account.</description></item>
            /// <item><description>If the operation is performed by an employee account, the value is the UID of the employee account.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>1928456199615678</para>
            /// </summary>
            [NameInMap("OperatorEmpId")]
            [Validation(Required=false)]
            public string OperatorEmpId { get; set; }

            /// <summary>
            /// <para>The name of the operator.</para>
            /// <list type="bullet">
            /// <item><description>If the operation is performed by the primary account, the value is the logon name of the primary account.</description></item>
            /// <item><description>If the operation is performed by an employee account, the value is the logon name of the employee account.</description></item>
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
            /// <item><description>create: creation</description></item>
            /// <item><description>update: update</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>create</para>
            /// </summary>
            [NameInMap("RecordType")]
            [Validation(Required=false)]
            public string RecordType { get; set; }

            /// <summary>
            /// <para>The status after the change.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("StatusAfter")]
            [Validation(Required=false)]
            public int? StatusAfter { get; set; }

            /// <summary>
            /// <para>The status before the change.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("StatusBefore")]
            [Validation(Required=false)]
            public int? StatusBefore { get; set; }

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
        /// <para>SUCCESS</para>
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
        /// <para>019F449A-85D2-5943-B7E1-B963D236BC09</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
