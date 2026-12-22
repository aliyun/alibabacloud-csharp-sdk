// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataphin_public20230630.Models
{
    public class UpdateDerivedAtomicIndexResponseBody : TeaModel {
        /// <summary>
        /// <para>The result code of the request. If the request fails, check Message to troubleshoot parameter, permission, or business validation errors.</para>
        /// 
        /// <b>Example:</b>
        /// <para>OK</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The identifier of the derived atomic metric draft saved in this request.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public UpdateDerivedAtomicIndexResponseBodyData Data { get; set; }
        public class UpdateDerivedAtomicIndexResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The ID of the derived atomic metric. Pass it to AtomicIndexId when calling SubmitAtomicIndex.</para>
            /// 
            /// <b>Example:</b>
            /// <para>223538</para>
            /// </summary>
            [NameInMap("AtomicIndexId")]
            [Validation(Required=false)]
            public long? AtomicIndexId { get; set; }

        }

        /// <summary>
        /// <para>The HTTP status code of the request. Business success is determined by Success and the specific operation result.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("HttpStatusCode")]
        [Validation(Required=false)]
        public int? HttpStatusCode { get; set; }

        /// <summary>
        /// <para>The result message of the request. If the request fails, use Code and RequestId to locate the issue.</para>
        /// 
        /// <b>Example:</b>
        /// <para>successful</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The tracking ID of the request. Provide this value when troubleshooting API errors. Do not use it as a model ID or asynchronous query credential.</para>
        /// 
        /// <b>Example:</b>
        /// <para>75DD06F8-1661-5A6E-B0A6-7E23133BDC60</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the request is successful. If false, check Code and Message. If true, read Data.</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
