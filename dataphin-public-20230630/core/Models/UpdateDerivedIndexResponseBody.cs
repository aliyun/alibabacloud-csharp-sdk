// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataphin_public20230630.Models
{
    public class UpdateDerivedIndexResponseBody : TeaModel {
        /// <summary>
        /// <para>The result code of the request. If the request fails, check Message along with this code to troubleshoot parameter, permission, or business validation errors.</para>
        /// 
        /// <b>Example:</b>
        /// <para>OK</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The identifier of the derived metric draft saved in this request.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public UpdateDerivedIndexResponseBodyData Data { get; set; }
        public class UpdateDerivedIndexResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The ID of the derived metric. Add this ID to the DerivedIndexIdList array when calling SubmitDerivedIndex.</para>
            /// 
            /// <b>Example:</b>
            /// <para>223556</para>
            /// </summary>
            [NameInMap("DerivedIndexId")]
            [Validation(Required=false)]
            public long? DerivedIndexId { get; set; }

        }

        /// <summary>
        /// <para>The HTTP status code of the request. The success of the business operation depends on the Success field and the specific operation result.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("HttpStatusCode")]
        [Validation(Required=false)]
        public int? HttpStatusCode { get; set; }

        /// <summary>
        /// <para>The result message of the request. If the request fails, use this message along with Code and RequestId to locate the issue.</para>
        /// 
        /// <b>Example:</b>
        /// <para>successful</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The trace ID of the request. Provide this value when troubleshooting API errors. Do not use it as a model ID or an asynchronous query credential.</para>
        /// 
        /// <b>Example:</b>
        /// <para>75DD06F8-1661-5A6E-B0A6-7E23133BDC60</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the request is successful. If the value is false, check Code and Message. If the value is true, read Data.</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
