// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataphin_public20230630.Models
{
    public class OfflineBizConditionResponseBody : TeaModel {
        /// <summary>
        /// <para>The result code of the request. If the request fails, check Message together with this parameter to troubleshoot parameter, permission, or business validation errors.</para>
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
        public OfflineBizConditionResponseBodyData Data { get; set; }
        public class OfflineBizConditionResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The asynchronous query credential for this operation. Keep the S_ or T_ prefix and the subsequent characters intact, and pass the credential to GetModelAsyncResult along with the original ProjectId, tenant, and operating user.</para>
            /// 
            /// <b>Example:</b>
            /// <para>T_14146</para>
            /// </summary>
            [NameInMap("SubmissionId")]
            [Validation(Required=false)]
            public string SubmissionId { get; set; }

        }

        /// <summary>
        /// <para>The HTTP status code of the request. The success of the business operation is determined by Success and the specific operation result.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("HttpStatusCode")]
        [Validation(Required=false)]
        public int? HttpStatusCode { get; set; }

        /// <summary>
        /// <para>The result description of the request. For asynchronous operations, see Items[].ErrorMessage returned by GetModelAsyncResult for the failure cause of each object.</para>
        /// 
        /// <b>Example:</b>
        /// <para>successful</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The tracking ID of the request. Provide this value when you troubleshoot API errors. Do not use this value as a model ID or an asynchronous query credential.</para>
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
