// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class ListProjectDrProgressResponseBody : TeaModel {
        /// <summary>
        /// <para>The paging query results for the zone-disaster recovery transform progress of projects.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public ListProjectDrProgressResponseBodyData Data { get; set; }
        public class ListProjectDrProgressResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The list of project progress entries on the current page. If an empty list is returned, the pagination fields are omitted from the response.</para>
            /// </summary>
            [NameInMap("disasterRecoveriesProgress")]
            [Validation(Required=false)]
            public List<ListProjectDrProgressResponseBodyDataDisasterRecoveriesProgress> DisasterRecoveriesProgress { get; set; }
            public class ListProjectDrProgressResponseBodyDataDisasterRecoveriesProgress : TeaModel {
                /// <summary>
                /// <para>The storage disaster recovery status of the project. A value of preparing indicates that the feature is being enabled. A value of inuse indicates that the feature is enabled. A value of shrinking indicates that the feature is being disabled. A value of normal indicates that the storage is restored to normal. A value of failed indicates that the switchover failed. If progress data is missing for a project in the list, the system returns preparing for the project and sets the progress to 0.0.</para>
                /// 
                /// <b>Example:</b>
                /// <para>preparing</para>
                /// </summary>
                [NameInMap("drStatus")]
                [Validation(Required=false)]
                public string DrStatus { get; set; }

                /// <summary>
                /// <para>The completion percentage of the current enable or disable operation. Valid values: 0.0 to 1.0. For example, a value of 0.75 indicates that the current operation is 75% complete. The system returns 1.0 if the switchover succeeds, and 0.0 if the switchover fails. The system also returns 1.0 if no objects are included in the statistics during the switchover. You must determine the actual status by checking this value together with drStatus.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0.75</para>
                /// </summary>
                [NameInMap("progress")]
                [Validation(Required=false)]
                public double? Progress { get; set; }

                /// <summary>
                /// <para>The name of the project that corresponds to the progress record.</para>
                /// 
                /// <b>Example:</b>
                /// <para>demo_sales_prod</para>
                /// </summary>
                [NameInMap("projectName")]
                [Validation(Required=false)]
                public string ProjectName { get; set; }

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
            /// <para>The actual page size.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("pageSize")]
            [Validation(Required=false)]
            public long? PageSize { get; set; }

            /// <summary>
            /// <para>The total number of disaster recovery registration records that meet the filter conditions.</para>
            /// 
            /// <b>Example:</b>
            /// <para>12</para>
            /// </summary>
            [NameInMap("totalCount")]
            [Validation(Required=false)]
            public long? TotalCount { get; set; }

        }

        /// <summary>
        /// <para>The error code. This field is empty if the query succeeds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>NO_PERMISSION</para>
        /// </summary>
        [NameInMap("errorCode")]
        [Validation(Required=false)]
        public string ErrorCode { get; set; }

        /// <summary>
        /// <para>The error message. This field is empty if the query succeeds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Access denied.</para>
        /// </summary>
        [NameInMap("errorMsg")]
        [Validation(Required=false)]
        public string ErrorMsg { get; set; }

        /// <summary>
        /// <para>The HTTP status code in the response body. This field is empty if the query succeeds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("httpCode")]
        [Validation(Required=false)]
        public int? HttpCode { get; set; }

        /// <summary>
        /// <para>The unique identifier of the request. You can use this ID for troubleshooting.</para>
        /// 
        /// <b>Example:</b>
        /// <para>4C10A9B2-301D-4D8F-A772-7EC99C000001</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
