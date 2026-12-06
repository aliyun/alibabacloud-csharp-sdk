// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class GetMaterializedViewsUtilityResponseBody : TeaModel {
        /// <summary>
        /// <para>The summary results of materialized view benefits.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public GetMaterializedViewsUtilityResponseBodyData Data { get; set; }
        public class GetMaterializedViewsUtilityResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The date of benefit statistics, in the yyyyMMdd format.</para>
            /// 
            /// <b>Example:</b>
            /// <para>20261124</para>
            /// </summary>
            [NameInMap("ds")]
            [Validation(Required=false)]
            public string Ds { get; set; }

            /// <summary>
            /// <para><b>[Deprecated]</b> A single project name is not populated during summarization.</para>
            /// 
            /// <b>Example:</b>
            /// <para>null</para>
            /// </summary>
            [NameInMap("projectName")]
            [Validation(Required=false)]
            public string ProjectName { get; set; }

            /// <summary>
            /// <para>The saved computing volume. For the unit, see savedCalculationUnit.</para>
            /// 
            /// <b>Example:</b>
            /// <para>5</para>
            /// </summary>
            [NameInMap("savedCalculation")]
            [Validation(Required=false)]
            public double? SavedCalculation { get; set; }

            /// <summary>
            /// <para>The estimated computing costs based on the saved computing volume. For the currency, see savedCalculationPriceUnit.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1.5</para>
            /// </summary>
            [NameInMap("savedCalculationPrice")]
            [Validation(Required=false)]
            public double? SavedCalculationPrice { get; set; }

            /// <summary>
            /// <para>The currency of the estimated saved computing costs. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>RMB: Chinese yuan.</description></item>
            /// <item><description>DOLLAR: US dollar.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>RMB</para>
            /// </summary>
            [NameInMap("savedCalculationPriceUnit")]
            [Validation(Required=false)]
            public string SavedCalculationPriceUnit { get; set; }

            /// <summary>
            /// <para>The unit of the computing volume. Valid values: B, KB, MB, GB, TB, and PB.</para>
            /// 
            /// <b>Example:</b>
            /// <para>GB</para>
            /// </summary>
            [NameInMap("savedCalculationUnit")]
            [Validation(Required=false)]
            public string SavedCalculationUnit { get; set; }

            /// <summary>
            /// <para>The saved usage of compute resources, in CU hours.</para>
            /// 
            /// <b>Example:</b>
            /// <para>14.5</para>
            /// </summary>
            [NameInMap("savedCu")]
            [Validation(Required=false)]
            public double? SavedCu { get; set; }

            /// <summary>
            /// <para><b>[Deprecated]</b> The backend does not populate this field. For the estimated saved computing costs, see savedCalculationPrice.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("savedPrice")]
            [Validation(Required=false)]
            public double? SavedPrice { get; set; }

            /// <summary>
            /// <para><b>[Deprecated]</b> The backend does not populate this field. For the currency, see savedCalculationPriceUnit.</para>
            /// 
            /// <b>Example:</b>
            /// <para>null</para>
            /// </summary>
            [NameInMap("savedPriceUnit")]
            [Validation(Required=false)]
            public string SavedPriceUnit { get; set; }

            /// <summary>
            /// <para>The saved computing duration of jobs. For the unit, see savedTimeUnit.</para>
            /// 
            /// <b>Example:</b>
            /// <para>35</para>
            /// </summary>
            [NameInMap("savedTime")]
            [Validation(Required=false)]
            public double? SavedTime { get; set; }

            /// <summary>
            /// <para>The duration unit. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>s: seconds.</description></item>
            /// <item><description>m: minutes.</description></item>
            /// <item><description>h: hours.</description></item>
            /// <item><description>d: days.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>m</para>
            /// </summary>
            [NameInMap("savedTimeUnit")]
            [Validation(Required=false)]
            public string SavedTimeUnit { get; set; }

            /// <summary>
            /// <para>The number of times the materialized view is used by jobs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>36</para>
            /// </summary>
            [NameInMap("usageNum")]
            [Validation(Required=false)]
            public long? UsageNum { get; set; }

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
