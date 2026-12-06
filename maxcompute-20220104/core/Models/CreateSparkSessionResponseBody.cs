// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class CreateSparkSessionResponseBody : TeaModel {
        /// <summary>
        /// <para>The ticket for the asynchronous creation request.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public CreateSparkSessionResponseBodyData Data { get; set; }
        public class CreateSparkSessionResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The ticket ID of the creation request. Pass this value when you call GetSparkSession.</para>
            /// 
            /// <b>Example:</b>
            /// <para>3f82546c-fc23-49cb-97b9-001d69cc5218</para>
            /// </summary>
            [NameInMap("ticketId")]
            [Validation(Required=false)]
            public string TicketId { get; set; }

        }

        /// <summary>
        /// <para>The error code returned when the API request fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Bad Request</para>
        /// </summary>
        [NameInMap("errorCode")]
        [Validation(Required=false)]
        public string ErrorCode { get; set; }

        /// <summary>
        /// <para>The error message returned when the API request fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Invalid request parameter.</para>
        /// </summary>
        [NameInMap("errorMsg")]
        [Validation(Required=false)]
        public string ErrorMsg { get; set; }

        /// <summary>
        /// <para>The HTTP status code of the API request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("httpCode")]
        [Validation(Required=false)]
        public int? HttpCode { get; set; }

        /// <summary>
        /// <para>The unique identifier of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>688003E1-D1B4-5468-957E-2FFB3AC8D79B</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
