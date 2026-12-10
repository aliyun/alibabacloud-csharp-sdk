// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class GetAutoMvUtilityByProjectResponseBody : TeaModel {
        /// <summary>
        /// <para>The benefit summary of automatic materialized views within the specified range.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public GetAutoMvUtilityByProjectResponseBodyData Data { get; set; }
        public class GetAutoMvUtilityByProjectResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The number of times automatic materialized views are used to accelerate jobs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>12</para>
            /// </summary>
            [NameInMap("count")]
            [Validation(Required=false)]
            public long? Count { get; set; }

            /// <term><b>Obsolete</b></term>
            /// 
            /// <summary>
            /// <para><b>[Deprecated]</b> Do not rely on this field. This field is not populated for range summaries.</para>
            /// 
            /// <b>Example:</b>
            /// <para>null</para>
            /// </summary>
            [NameInMap("date")]
            [Validation(Required=false)]
            [Obsolete]
            public string Date { get; set; }

            /// <summary>
            /// <para>The amount of compute data saved. The unit is specified by savedCalculationUnit.</para>
            /// 
            /// <b>Example:</b>
            /// <para>180</para>
            /// </summary>
            [NameInMap("savedCalculation")]
            [Validation(Required=false)]
            public double? SavedCalculation { get; set; }

            /// <summary>
            /// <para>The compute costs saved. The currency is specified by savedCalculationPriceUnit.</para>
            /// 
            /// <b>Example:</b>
            /// <para>120</para>
            /// </summary>
            [NameInMap("savedCalculationPrice")]
            [Validation(Required=false)]
            public double? SavedCalculationPrice { get; set; }

            /// <summary>
            /// <para>The currency of the saved compute costs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>RMB</para>
            /// </summary>
            [NameInMap("savedCalculationPriceUnit")]
            [Validation(Required=false)]
            public string SavedCalculationPriceUnit { get; set; }

            /// <summary>
            /// <para>The unit of the saved compute data.</para>
            /// 
            /// <b>Example:</b>
            /// <para>GB</para>
            /// </summary>
            [NameInMap("savedCalculationUnit")]
            [Validation(Required=false)]
            public string SavedCalculationUnit { get; set; }

            /// <summary>
            /// <para>The amount of compute resources saved by automatic materialized views, in CU hours.</para>
            /// 
            /// <b>Example:</b>
            /// <para>23.5</para>
            /// </summary>
            [NameInMap("savedCu")]
            [Validation(Required=false)]
            public double? SavedCu { get; set; }

            /// <summary>
            /// <para>The job compute time saved, in seconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>4800</para>
            /// </summary>
            [NameInMap("savedTime")]
            [Validation(Required=false)]
            public double? SavedTime { get; set; }

            /// <summary>
            /// <para>The average storage occupied during the statistical period. The unit is specified by usedStorageUnit.</para>
            /// 
            /// <b>Example:</b>
            /// <para>50</para>
            /// </summary>
            [NameInMap("usedStorage")]
            [Validation(Required=false)]
            public double? UsedStorage { get; set; }

            /// <summary>
            /// <para>The unit of the average storage usage.</para>
            /// 
            /// <b>Example:</b>
            /// <para>GB</para>
            /// </summary>
            [NameInMap("usedStorageUnit")]
            [Validation(Required=false)]
            public string UsedStorageUnit { get; set; }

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
        /// <para>The unique identifier of the API request. Provide this identifier when troubleshooting call issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0be3e0aa16667684362147582e038f</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
