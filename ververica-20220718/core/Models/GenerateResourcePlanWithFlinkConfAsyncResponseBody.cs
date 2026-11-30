// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ververica20220718.Models
{
    public class GenerateResourcePlanWithFlinkConfAsyncResponseBody : TeaModel {
        /// <summary>
        /// <list type="bullet">
        /// <item><description><para>If success is true, the asynchronous operation result information is returned.</para>
        /// </description></item>
        /// <item><description><para>If success is false, a null value is returned.</para>
        /// </description></item>
        /// </list>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public GenerateResourcePlanWithFlinkConfAsyncResponseBodyData Data { get; set; }
        public class GenerateResourcePlanWithFlinkConfAsyncResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The ticket ID used to query the asynchronous operation result.</para>
            /// 
            /// <b>Example:</b>
            /// <para>b3dcdb25-bf36-457d-92ba-a36077e8****</para>
            /// </summary>
            [NameInMap("ticketId")]
            [Validation(Required=false)]
            public string TicketId { get; set; }

        }

        /// <summary>
        /// <list type="bullet">
        /// <item><description><para>If success is false, the business error code is returned.</para>
        /// </description></item>
        /// <item><description><para>If success is true, a null value is returned.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>&quot;&quot;</para>
        /// </summary>
        [NameInMap("errorCode")]
        [Validation(Required=false)]
        public string ErrorCode { get; set; }

        /// <summary>
        /// <list type="bullet">
        /// <item><description><para>If success is false, the business error message is returned.</para>
        /// </description></item>
        /// <item><description><para>If success is true, a null value is returned.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>&quot;&quot;</para>
        /// </summary>
        [NameInMap("errorMessage")]
        [Validation(Required=false)]
        public string ErrorMessage { get; set; }

        /// <summary>
        /// <para>The fixed value 200.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("httpCode")]
        [Validation(Required=false)]
        public int? HttpCode { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>CBC799F0-AS7S-1D30-8A4F-882ED4DD****</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the business request is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
