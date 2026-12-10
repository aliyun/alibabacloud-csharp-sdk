// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class GetMvRecommendationsUtilityResponseBody : TeaModel {
        /// <summary>
        /// <para>The job and compute volume statistics for materialized view recommendations.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public GetMvRecommendationsUtilityResponseBodyData Data { get; set; }
        public class GetMvRecommendationsUtilityResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The proportion of the compute volume of potentially benefiting jobs. Valid values: 0 to 1.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0.25</para>
            /// </summary>
            [NameInMap("calculationRate")]
            [Validation(Required=false)]
            public double? CalculationRate { get; set; }

            /// <summary>
            /// <para>The proportion of CU hours consumed by potentially benefiting jobs. Valid values: 0 to 1.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0.25</para>
            /// </summary>
            [NameInMap("costCuRate")]
            [Validation(Required=false)]
            public double? CostCuRate { get; set; }

            /// <summary>
            /// <para>The estimated compute volume required to create all recommended materialized views. For the unit, see cseTotalCalculationUnit.</para>
            /// 
            /// <b>Example:</b>
            /// <para>5</para>
            /// </summary>
            [NameInMap("cseTotalCalculation")]
            [Validation(Required=false)]
            public double? CseTotalCalculation { get; set; }

            /// <summary>
            /// <para>The unit of the estimated compute volume for creating all recommended views.</para>
            /// 
            /// <b>Example:</b>
            /// <para>GB</para>
            /// </summary>
            [NameInMap("cseTotalCalculationUnit")]
            [Validation(Required=false)]
            public string CseTotalCalculationUnit { get; set; }

            /// <summary>
            /// <para>The date of the recommendation statistics, in the yyyyMMdd format.</para>
            /// 
            /// <b>Example:</b>
            /// <para>20261120</para>
            /// </summary>
            [NameInMap("ds")]
            [Validation(Required=false)]
            public string Ds { get; set; }

            /// <summary>
            /// <para>The compute volume of potentially benefiting jobs. For the unit, see effectedCalculationUnit.</para>
            /// 
            /// <b>Example:</b>
            /// <para>50</para>
            /// </summary>
            [NameInMap("effectedCalculation")]
            [Validation(Required=false)]
            public double? EffectedCalculation { get; set; }

            /// <summary>
            /// <para>The unit of the compute volume for potentially benefiting jobs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>GB</para>
            /// </summary>
            [NameInMap("effectedCalculationUnit")]
            [Validation(Required=false)]
            public string EffectedCalculationUnit { get; set; }

            /// <summary>
            /// <para>The compute resource usage consumed by potentially benefiting jobs, in CU hours.</para>
            /// 
            /// <b>Example:</b>
            /// <para>125</para>
            /// </summary>
            [NameInMap("effectedCostCu")]
            [Validation(Required=false)]
            public double? EffectedCostCu { get; set; }

            /// <summary>
            /// <para>The number of job instances that may benefit from materialized view recommendations.</para>
            /// 
            /// <b>Example:</b>
            /// <para>25</para>
            /// </summary>
            [NameInMap("effectedInstanceCount")]
            [Validation(Required=false)]
            public long? EffectedInstanceCount { get; set; }

            /// <term><b>Obsolete</b></term>
            /// 
            /// <summary>
            /// <para><b>[Deprecated]</b> Do not rely on this field. This field is not populated for tenant-level summaries.</para>
            /// 
            /// <b>Example:</b>
            /// <para>null</para>
            /// </summary>
            [NameInMap("projectName")]
            [Validation(Required=false)]
            [Obsolete]
            public string ProjectName { get; set; }

            /// <summary>
            /// <para>The compute volume of jobs within the statistical scope. For the unit, see totalCalculationUnit.</para>
            /// 
            /// <b>Example:</b>
            /// <para>200</para>
            /// </summary>
            [NameInMap("totalCalculation")]
            [Validation(Required=false)]
            public double? TotalCalculation { get; set; }

            /// <summary>
            /// <para>The unit of the total compute volume.</para>
            /// 
            /// <b>Example:</b>
            /// <para>GB</para>
            /// </summary>
            [NameInMap("totalCalculationUnit")]
            [Validation(Required=false)]
            public string TotalCalculationUnit { get; set; }

            /// <summary>
            /// <para>The compute resource usage consumed by jobs, in CU hours.</para>
            /// 
            /// <b>Example:</b>
            /// <para>500</para>
            /// </summary>
            [NameInMap("totalCostCu")]
            [Validation(Required=false)]
            public double? TotalCostCu { get; set; }

            /// <summary>
            /// <para>The number of job instances within the statistical scope.</para>
            /// 
            /// <b>Example:</b>
            /// <para>100</para>
            /// </summary>
            [NameInMap("totalInstanceCount")]
            [Validation(Required=false)]
            public long? TotalInstanceCount { get; set; }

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
        /// <para>The unique identifier of the API request. Provide this identifier when troubleshooting issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0be3e0aa16667684362147582e038f</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
