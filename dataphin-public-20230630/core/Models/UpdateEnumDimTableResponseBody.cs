// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataphin_public20230630.Models
{
    public class UpdateEnumDimTableResponseBody : TeaModel {
        /// <summary>
        /// <para>The result code of the request. If the request fails, use this code together with Message to troubleshoot parameter, permission, or business validation errors.</para>
        /// 
        /// <b>Example:</b>
        /// <para>OK</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The identifier of the enumeration dimension table draft saved in the current request.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public UpdateEnumDimTableResponseBodyData Data { get; set; }
        public class UpdateEnumDimTableResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The ID of the enumeration dimension table. Pass this value to ModelId when calling SubmitDimTable.</para>
            /// 
            /// <b>Example:</b>
            /// <para>223501</para>
            /// </summary>
            [NameInMap("ModelId")]
            [Validation(Required=false)]
            public long? ModelId { get; set; }

        }

        /// <summary>
        /// <para>The HTTP status code of the current request. The success of the business operation is determined by Success and the specific operation result.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("HttpStatusCode")]
        [Validation(Required=false)]
        public int? HttpStatusCode { get; set; }

        /// <summary>
        /// <para>The result message of the request. If the request fails, use this message together with Code and RequestId to locate the issue.</para>
        /// 
        /// <b>Example:</b>
        /// <para>successful</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The tracking ID of the current request. Provide this value when troubleshooting API errors. Do not use it as a model ID or an asynchronous query credential.</para>
        /// 
        /// <b>Example:</b>
        /// <para>75DD06F8-1661-5A6E-B0A6-7E23133BDC60</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the current request is successful. If the value is false, check Code and Message. If the value is true, read Data.</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
