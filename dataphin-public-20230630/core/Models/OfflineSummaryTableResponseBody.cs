// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataphin_public20230630.Models
{
    public class OfflineSummaryTableResponseBody : TeaModel {
        /// <summary>
        /// <para>The request result code. If the request fails, check Message together with this code to troubleshoot parameter, permission, or business validation errors.</para>
        /// 
        /// <b>Example:</b>
        /// <para>OK</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The acceptance result. Save SubmissionId and call GetModelAsyncResult to query the final status.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public OfflineSummaryTableResponseBodyData Data { get; set; }
        public class OfflineSummaryTableResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The asynchronous query credential for this operation. Keep the S_ or T_ prefix and subsequent characters intact, and pass it to GetModelAsyncResult along with the original ProjectId, tenant, and operating user.</para>
            /// 
            /// <b>Example:</b>
            /// <para>T_14139</para>
            /// </summary>
            [NameInMap("SubmissionId")]
            [Validation(Required=false)]
            public string SubmissionId { get; set; }

        }

        /// <summary>
        /// <para>The HTTP status code of this request. The business success depends on Success and the specific operation result.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("HttpStatusCode")]
        [Validation(Required=false)]
        public int? HttpStatusCode { get; set; }

        /// <summary>
        /// <para>The request result description. For the failure reasons of each object in asynchronous operations, see Items[].ErrorMessage returned by GetModelAsyncResult.</para>
        /// 
        /// <b>Example:</b>
        /// <para>successful</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The tracking ID of this request. Provide this value when troubleshooting API errors. Do not use it as a model ID or asynchronous query credential.</para>
        /// 
        /// <b>Example:</b>
        /// <para>75DD06F8-1661-5A6E-B0A6-7E23133BDC60</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the request is successful. If the value is false, check Code and Message. After an asynchronous operation is accepted, you must still query the final status.</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
