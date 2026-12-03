// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class QueryDataAnalysisGraphResponseBody : TeaModel {
        /// <summary>
        /// <para>The payload of the graph query result. A full graph query returns an object that contains the ok and data fields. The data field contains the nodes (node list) and edges (edge list) fields. An incremental operation returns the result of the corresponding operation. For example, the datasources operation returns a pagination structure that includes the records, total, size, and page fields, and the domains operation returns a domains list.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;ok&quot;:true,&quot;data&quot;:{&quot;nodes&quot;:[],&quot;edges&quot;:[]}}</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public object Data { get; set; }

        /// <summary>
        /// <para>The error code. This field is not returned if the call is successful. If the call fails, a specific error code is returned to help identify the cause of the error.</para>
        /// 
        /// <b>Example:</b>
        /// <para>InvalidParameter</para>
        /// </summary>
        [NameInMap("errorCode")]
        [Validation(Required=false)]
        public string ErrorCode { get; set; }

        /// <summary>
        /// <para>The error message. This field is not returned if the call is successful. If the call fails, a readable error description is returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>The specified parameter is invalid.</para>
        /// </summary>
        [NameInMap("errorMsg")]
        [Validation(Required=false)]
        public string ErrorMsg { get; set; }

        /// <summary>
        /// <para>The business status code. This field is not returned if the call is successful. If the call fails, the corresponding HTTP error code is returned, such as 400, 403, 404, or 500.</para>
        /// 
        /// <b>Example:</b>
        /// <para>400</para>
        /// </summary>
        [NameInMap("httpCode")]
        [Validation(Required=false)]
        public int? HttpCode { get; set; }

        /// <summary>
        /// <para>Indicates whether the call is successful. A value of true indicates success, and a value of false indicates failure. If the call fails, use the errorCode and errorMsg fields to identify the cause.</para>
        /// </summary>
        [NameInMap("isSuccess")]
        [Validation(Required=false)]
        public bool? IsSuccess { get; set; }

        /// <summary>
        /// <para>Indicates whether the graph query is successful. A value of true indicates that the upstream graph service returned a successful result.</para>
        /// </summary>
        [NameInMap("ok")]
        [Validation(Required=false)]
        public bool? Ok { get; set; }

        /// <summary>
        /// <para>The request ID. This ID uniquely identifies the request and can be used for troubleshooting and log association.</para>
        /// 
        /// <b>Example:</b>
        /// <para>A3F5B7C9-1D2E-4F6A-8B9C-0D1E2F3A4B5C</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
