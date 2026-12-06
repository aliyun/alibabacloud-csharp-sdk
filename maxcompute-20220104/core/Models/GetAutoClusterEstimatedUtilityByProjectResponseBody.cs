// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class GetAutoClusterEstimatedUtilityByProjectResponseBody : TeaModel {
        /// <summary>
        /// <para>The query results for the estimated benefits of automatic clustering for the project.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public GetAutoClusterEstimatedUtilityByProjectResponseBodyData Data { get; set; }
        public class GetAutoClusterEstimatedUtilityByProjectResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The number of job instances that meet the current conditions and are estimated to benefit from clustering optimization.</para>
            /// 
            /// <b>Example:</b>
            /// <para>12</para>
            /// </summary>
            [NameInMap("benefitJobCount")]
            [Validation(Required=false)]
            public long? BenefitJobCount { get; set; }

            /// <term><b>Obsolete</b></term>
            /// 
            /// <summary>
            /// <para><b>[Deprecated]</b> This field is deprecated and is no longer returned. Do not rely on it. The example is provided only to illustrate the data type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>48.5</para>
            /// </summary>
            [NameInMap("cuUsage")]
            [Validation(Required=false)]
            [Obsolete]
            public double? CuUsage { get; set; }

            /// <summary>
            /// <para>The actual date of the analysis batch used to aggregate the estimated benefits, in the yyyyMMdd format.</para>
            /// 
            /// <b>Example:</b>
            /// <para>20251123</para>
            /// </summary>
            [NameInMap("date")]
            [Validation(Required=false)]
            public string Date { get; set; }

            /// <term><b>Obsolete</b></term>
            /// 
            /// <summary>
            /// <para><b>[Deprecated]</b> This field is deprecated and is no longer returned. Do not rely on it. The example is provided only to illustrate the data type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>8.5</para>
            /// </summary>
            [NameInMap("savedCu")]
            [Validation(Required=false)]
            [Obsolete]
            public double? SavedCu { get; set; }

            /// <summary>
            /// <para>The total estimated volume of saved shuffle data for the job instances that meet the conditions, in GB.</para>
            /// 
            /// <b>Example:</b>
            /// <para>9.75</para>
            /// </summary>
            [NameInMap("savedShuffle")]
            [Validation(Required=false)]
            public double? SavedShuffle { get; set; }

            /// <term><b>Obsolete</b></term>
            /// 
            /// <summary>
            /// <para><b>[Deprecated]</b> This field is deprecated and is no longer returned. Do not rely on it. The example is provided only to illustrate the data type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>15.5</para>
            /// </summary>
            [NameInMap("savedTime")]
            [Validation(Required=false)]
            [Obsolete]
            public double? SavedTime { get; set; }

        }

        /// <summary>
        /// <para>The error code returned when the request fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>InvalidArgument</para>
        /// </summary>
        [NameInMap("errorCode")]
        [Validation(Required=false)]
        public string ErrorCode { get; set; }

        /// <summary>
        /// <para>The error message returned when the request fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>The specified parameter is invalid.</para>
        /// </summary>
        [NameInMap("errorMsg")]
        [Validation(Required=false)]
        public string ErrorMsg { get; set; }

        /// <summary>
        /// <para>The HTTP status code of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("httpCode")]
        [Validation(Required=false)]
        public int? HttpCode { get; set; }

        /// <summary>
        /// <para>The unique identifier of the API request. Provide this identifier when troubleshooting API call issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0be3e0aa16667684362147582e038f</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
