// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class GetStorageSummaryComparedResponseBody : TeaModel {
        /// <summary>
        /// <para>The response data.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public GetStorageSummaryComparedResponseBodyData Data { get; set; }
        public class GetStorageSummaryComparedResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The start date.
            /// The format is YYYYMMDD.</para>
            /// 
            /// <b>Example:</b>
            /// <para>20250601</para>
            /// </summary>
            [NameInMap("beginDate")]
            [Validation(Required=false)]
            public string BeginDate { get; set; }

            /// <summary>
            /// <para>The end date.
            /// The format is YYYYMMDD.</para>
            /// 
            /// <b>Example:</b>
            /// <para>20250604</para>
            /// </summary>
            [NameInMap("endDate")]
            [Validation(Required=false)]
            public string EndDate { get; set; }

            /// <summary>
            /// <para>The year-over-year changes in storage volumes from the start date to the end date. Includes the following metrics:</para>
            /// <list type="bullet">
            /// <item><description>lowFreqStorageRate</description></item>
            /// <item><description>totalStorageRate</description></item>
            /// <item><description>standardStorageRate</description></item>
            /// <item><description>longTermStorageRate</description></item>
            /// </list>
            /// </summary>
            [NameInMap("rate")]
            [Validation(Required=false)]
            public Dictionary<string, double?> Rate { get; set; }

            /// <summary>
            /// <para>The units of the changes in storage volumes from the start date to the end date. Includes the following metrics:</para>
            /// <list type="bullet">
            /// <item><description>lowFreqStorageUnit</description></item>
            /// <item><description>totalStorageUnit</description></item>
            /// <item><description>standardStorageUnit</description></item>
            /// <item><description>longTermStorageUnit</description></item>
            /// </list>
            /// </summary>
            [NameInMap("unit")]
            [Validation(Required=false)]
            public Dictionary<string, string> Unit { get; set; }

            /// <summary>
            /// <para>The changes in storage volumes from the start date to the end date. Includes the following metrics:</para>
            /// <list type="bullet">
            /// <item><description>lowFreqStorage</description></item>
            /// <item><description>totalStorage</description></item>
            /// <item><description>standardStorage</description></item>
            /// <item><description>longTermStorage</description></item>
            /// </list>
            /// </summary>
            [NameInMap("value")]
            [Validation(Required=false)]
            public Dictionary<string, double?> Value { get; set; }

        }

        /// <summary>
        /// <para>The error code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("errorCode")]
        [Validation(Required=false)]
        public string ErrorCode { get; set; }

        /// <summary>
        /// <para>The error message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>plan &quot;***&quot; does not exist</para>
        /// </summary>
        [NameInMap("errorMsg")]
        [Validation(Required=false)]
        public string ErrorMsg { get; set; }

        /// <summary>
        /// <para>The HTTP status code. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>1xx: Informational response. The request was received and is being processed.</description></item>
        /// <item><description>2xx: Success. The request was successfully received, understood, and accepted by the server.</description></item>
        /// <item><description>3xx: Redirection. The request was redirected, and further action is required to complete the request.</description></item>
        /// <item><description>4xx: Client error. The request contains invalid parameters, bad syntax, or cannot be fulfilled due to specific conditions.</description></item>
        /// <item><description>5xx: Server error. The server failed to fulfill the request due to other reasons.</description></item>
        /// </list>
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
        /// <para>0bc3b4b016674434996033675e71ee</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
