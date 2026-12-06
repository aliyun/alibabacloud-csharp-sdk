// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class ExistLxResourcesResponseBody : TeaModel {
        /// <summary>
        /// <para>Indicates whether a matching commodity instance exists. A value of true indicates that the instance exists. A value of false indicates that the instance does not exist. The result may be empty if the account ownership or region is missing.</para>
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
        /// <para>The request ID of the call. You can use the ID to query request logs and troubleshoot exceptions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>A9E5C7F4-42AC-4FFA-9019-B6B2B57983EF</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
