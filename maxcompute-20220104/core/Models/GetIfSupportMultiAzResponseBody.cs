// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class GetIfSupportMultiAzResponseBody : TeaModel {
        /// <summary>
        /// <para>Indicates whether multi-zone projects can be created. A value of true indicates that the tenant and region associated with the current call support this feature, and false indicates that they do not.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public bool? Data { get; set; }

        /// <summary>
        /// <para>The error code returned when the call fails. The example indicates an internal server error.</para>
        /// 
        /// <b>Example:</b>
        /// <para>INTERNAL_SERVER_ERROR</para>
        /// </summary>
        [NameInMap("errorCode")]
        [Validation(Required=false)]
        public string ErrorCode { get; set; }

        /// <summary>
        /// <para>The error message returned when the call fails. The example indicates an internal server error.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Internal Server Error</para>
        /// </summary>
        [NameInMap("errorMsg")]
        [Validation(Required=false)]
        public string ErrorMsg { get; set; }

        /// <summary>
        /// <para>The HTTP status code of the error response. The example indicates that the server encountered an unexpected exception.</para>
        /// 
        /// <b>Example:</b>
        /// <para>500</para>
        /// </summary>
        [NameInMap("httpCode")]
        [Validation(Required=false)]
        public int? HttpCode { get; set; }

        /// <summary>
        /// <para>The request ID of the API call. You can use this ID to query request logs and troubleshoot exceptions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>A9E5C7F4-42AC-4FFA-9019-B6B2B57983EF</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
