// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class GetMaterializedViewsUtilityByProjectResponseBody : TeaModel {
        /// <summary>
        /// <para>The summary of the actual usage benefits of materialized views.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public GetMaterializedViewsUtilityByProjectResponseBodyData Data { get; set; }
        public class GetMaterializedViewsUtilityByProjectResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The date when the benefits are calculated, in the yyyyMMdd format.</para>
            /// 
            /// <b>Example:</b>
            /// <para>20261120</para>
            /// </summary>
            [NameInMap("ds")]
            [Validation(Required=false)]
            public string Ds { get; set; }

            /// <summary>
            /// <para>The name of the MaxCompute project.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example_project</para>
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
            /// <para>The estimated computing cost based on the saved computing volume. For the currency, see savedCalculationPriceUnit.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1.5</para>
            /// </summary>
            [NameInMap("savedCalculationPrice")]
            [Validation(Required=false)]
            public double? SavedCalculationPrice { get; set; }

            /// <summary>
            /// <para>The currency of the saved computing cost. The server returns RMB or DOLLAR.</para>
            /// 
            /// <b>Example:</b>
            /// <para>RMB</para>
            /// </summary>
            [NameInMap("savedCalculationPriceUnit")]
            [Validation(Required=false)]
            public string SavedCalculationPriceUnit { get; set; }

            /// <summary>
            /// <para>The unit of the saved computing volume.</para>
            /// 
            /// <b>Example:</b>
            /// <para>GB</para>
            /// </summary>
            [NameInMap("savedCalculationUnit")]
            [Validation(Required=false)]
            public string SavedCalculationUnit { get; set; }

            /// <summary>
            /// <para>The saved compute resource usage, in CU hours.</para>
            /// 
            /// <b>Example:</b>
            /// <para>14.5</para>
            /// </summary>
            [NameInMap("savedCu")]
            [Validation(Required=false)]
            public double? SavedCu { get; set; }

            /// <term><b>Obsolete</b></term>
            /// 
            /// <summary>
            /// <para><b>[Deprecated]</b> Do not rely on this field. This API operation does not populate this field.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("savedPrice")]
            [Validation(Required=false)]
            [Obsolete]
            public double? SavedPrice { get; set; }

            /// <term><b>Obsolete</b></term>
            /// 
            /// <summary>
            /// <para><b>[Deprecated]</b> Do not rely on this field. This API operation does not populate this field.</para>
            /// 
            /// <b>Example:</b>
            /// <para>null</para>
            /// </summary>
            [NameInMap("savedPriceUnit")]
            [Validation(Required=false)]
            [Obsolete]
            public string SavedPriceUnit { get; set; }

            /// <summary>
            /// <para>The saved computing duration of jobs. For the unit, see savedTimeUnit.</para>
            /// 
            /// <b>Example:</b>
            /// <para>80</para>
            /// </summary>
            [NameInMap("savedTime")]
            [Validation(Required=false)]
            public double? SavedTime { get; set; }

            /// <summary>
            /// <para>The unit of the saved computing duration. Valid values: s (seconds), m (minutes), h (hours), and d (days).</para>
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
        /// <para>The unique identifier of the API request. You can provide this identifier to troubleshoot API call issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0be3e0aa16667684362147582e038f</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
