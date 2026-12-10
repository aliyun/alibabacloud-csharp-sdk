// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class ListMaterializedViewJobInfoResponseBody : TeaModel {
        /// <summary>
        /// <para>The details and pagination information of materialized view jobs.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public ListMaterializedViewJobInfoResponseBodyData Data { get; set; }
        public class ListMaterializedViewJobInfoResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The jobs that use the materialized view and the associated benefits.</para>
            /// </summary>
            [NameInMap("materializedViewJobInfoList")]
            [Validation(Required=false)]
            public List<ListMaterializedViewJobInfoResponseBodyDataMaterializedViewJobInfoList> MaterializedViewJobInfoList { get; set; }
            public class ListMaterializedViewJobInfoResponseBodyDataMaterializedViewJobInfoList : TeaModel {
                /// <summary>
                /// <para>The computation volume consumed by the job, which is calculated by multiplying the scanned data volume by the complexity.</para>
                /// 
                /// <b>Example:</b>
                /// <para>5368709120</para>
                /// </summary>
                [NameInMap("costCalculation")]
                [Validation(Required=false)]
                public long? CostCalculation { get; set; }

                /// <summary>
                /// <para>The amount of compute resources consumed by the job, in CU hours.</para>
                /// 
                /// <b>Example:</b>
                /// <para>30</para>
                /// </summary>
                [NameInMap("costCu")]
                [Validation(Required=false)]
                public double? CostCu { get; set; }

                /// <summary>
                /// <para>The running duration of the job, in seconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>420</para>
                /// </summary>
                [NameInMap("costTime")]
                [Validation(Required=false)]
                public long? CostTime { get; set; }

                /// <summary>
                /// <para>The node ID in the external scheduling system. This field can be omitted if no scheduling node is associated.</para>
                /// 
                /// <b>Example:</b>
                /// <para>12345678</para>
                /// </summary>
                [NameInMap("extNodeId")]
                [Validation(Required=false)]
                public string ExtNodeId { get; set; }

                /// <summary>
                /// <para>The project ID in the external scheduling system. This field can be omitted if no scheduling project is associated.</para>
                /// 
                /// <b>Example:</b>
                /// <para>12345</para>
                /// </summary>
                [NameInMap("extProjectId")]
                [Validation(Required=false)]
                public string ExtProjectId { get; set; }

                /// <summary>
                /// <para>The task ID in the external scheduling system. This field can be omitted if no scheduling task is associated.</para>
                /// 
                /// <b>Example:</b>
                /// <para>87654321</para>
                /// </summary>
                [NameInMap("extTaskId")]
                [Validation(Required=false)]
                public string ExtTaskId { get; set; }

                /// <summary>
                /// <para>The ID of the job instance that uses the materialized view.</para>
                /// 
                /// <b>Example:</b>
                /// <para>20261120000000000g1a2b3c4</para>
                /// </summary>
                [NameInMap("instId")]
                [Validation(Required=false)]
                public string InstId { get; set; }

                /// <summary>
                /// <para>The name of the materialized view.</para>
                /// 
                /// <b>Example:</b>
                /// <para>mv_sales_daily</para>
                /// </summary>
                [NameInMap("mvName")]
                [Validation(Required=false)]
                public string MvName { get; set; }

                /// <summary>
                /// <para>The name of the MaxCompute project.</para>
                /// 
                /// <b>Example:</b>
                /// <para>example_project</para>
                /// </summary>
                [NameInMap("mvProject")]
                [Validation(Required=false)]
                public string MvProject { get; set; }

                /// <summary>
                /// <para>The name of the schema to which the materialized view belongs.</para>
                /// 
                /// <b>Example:</b>
                /// <para>default</para>
                /// </summary>
                [NameInMap("mvSchema")]
                [Validation(Required=false)]
                public string MvSchema { get; set; }

                /// <summary>
                /// <para>The project to which the job instance belongs.</para>
                /// 
                /// <b>Example:</b>
                /// <para>example_project</para>
                /// </summary>
                [NameInMap("project")]
                [Validation(Required=false)]
                public string Project { get; set; }

                /// <summary>
                /// <para>The computation volume saved by using the materialized view, which is calculated by multiplying the scanned data volume by the complexity.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1073741824</para>
                /// </summary>
                [NameInMap("savedCalculation")]
                [Validation(Required=false)]
                public long? SavedCalculation { get; set; }

                /// <summary>
                /// <para>The amount of compute resources saved by using the view, in CU hours.</para>
                /// 
                /// <b>Example:</b>
                /// <para>12</para>
                /// </summary>
                [NameInMap("savedCu")]
                [Validation(Required=false)]
                public double? SavedCu { get; set; }

                /// <summary>
                /// <para>The job running duration saved by using the materialized view, in seconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>120</para>
                /// </summary>
                [NameInMap("savedTime")]
                [Validation(Required=false)]
                public long? SavedTime { get; set; }

                /// <term><b>Obsolete</b></term>
                /// 
                /// <summary>
                /// <para><b>[Deprecated]</b> Do not rely on this field. This API operation does not populate this field.</para>
                /// 
                /// <b>Example:</b>
                /// <para>null</para>
                /// </summary>
                [NameInMap("tenantId")]
                [Validation(Required=false)]
                [Obsolete]
                public string TenantId { get; set; }

            }

            /// <summary>
            /// <para>The current page number.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("pageNumber")]
            [Validation(Required=false)]
            public long? PageNumber { get; set; }

            /// <summary>
            /// <para>The current number of entries per page.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("pageSize")]
            [Validation(Required=false)]
            public long? PageSize { get; set; }

            /// <summary>
            /// <para>The total number of records that meet the specified conditions.</para>
            /// 
            /// <b>Example:</b>
            /// <para>12</para>
            /// </summary>
            [NameInMap("totalCount")]
            [Validation(Required=false)]
            public long? TotalCount { get; set; }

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
