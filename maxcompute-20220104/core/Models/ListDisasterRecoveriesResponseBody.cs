// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class ListDisasterRecoveriesResponseBody : TeaModel {
        /// <summary>
        /// <para>The paged query results of zone-disaster recovery projects returned by paging.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public ListDisasterRecoveriesResponseBodyData Data { get; set; }
        public class ListDisasterRecoveriesResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The list of projects on the current page, sorted by disaster recovery registration time in descending order. An empty list is returned if no matching registration records exist.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[]</para>
            /// </summary>
            [NameInMap("disasterRecoveries")]
            [Validation(Required=false)]
            public List<ListDisasterRecoveriesResponseBodyDataDisasterRecoveries> DisasterRecoveries { get; set; }
            public class ListDisasterRecoveriesResponseBodyDataDisasterRecoveries : TeaModel {
                /// <summary>
                /// <para>The disaster recovery status of each zone. The key is the zone ID, and the value is the corresponding storage and compute disaster recovery status.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{&quot;cn-hangzhou-h&quot;:{&quot;storageAzStatus&quot;:&quot;inuse&quot;,&quot;computeAzStatus&quot;:&quot;inuse&quot;}}</para>
                /// </summary>
                [NameInMap("azStatusDetail")]
                [Validation(Required=false)]
                public Dictionary<string, DataDisasterRecoveriesAzStatusDetailValue> AzStatusDetail { get; set; }

                /// <summary>
                /// <para>This field is not returned by the current list API operation.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-12-04T08:00:00Z</para>
                /// </summary>
                [NameInMap("createTime")]
                [Validation(Required=false)]
                public string CreateTime { get; set; }

                /// <summary>
                /// <para>The amount of data stored in the project.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1048576</para>
                /// </summary>
                [NameInMap("dataSize")]
                [Validation(Required=false)]
                public long? DataSize { get; set; }

                /// <summary>
                /// <para>The creation time of the project disaster recovery registration, represented as a UNIX timestamp in milliseconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1735689600000</para>
                /// </summary>
                [NameInMap("drCreateTime")]
                [Validation(Required=false)]
                public long? DrCreateTime { get; set; }

                /// <summary>
                /// <para>The storage disaster recovery status. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>preparing: The feature is being enabled.</description></item>
                /// <item><description>inuse: The feature is enabled.</description></item>
                /// <item><description>shrinking: The feature is being disabled.</description></item>
                /// <item><description>normal: Normal storage is restored.</description></item>
                /// <item><description>failed: The conversion failed.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>inuse</para>
                /// </summary>
                [NameInMap("drStatus")]
                [Validation(Required=false)]
                public string DrStatus { get; set; }

                /// <summary>
                /// <para>This field is not returned by the current list API operation.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("id")]
                [Validation(Required=false)]
                public long? Id { get; set; }

                /// <summary>
                /// <para>This field is not returned by the current list API operation.</para>
                /// </summary>
                [NameInMap("isComputeDr")]
                [Validation(Required=false)]
                public bool? IsComputeDr { get; set; }

                /// <summary>
                /// <para>This field is not returned by the current list API operation.</para>
                /// </summary>
                [NameInMap("isResourceDr")]
                [Validation(Required=false)]
                public bool? IsResourceDr { get; set; }

                /// <summary>
                /// <para>The time when the default compute quota of the project was last switched to another active zone, represented as a UNIX timestamp in milliseconds. This parameter is empty if there is no available time.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1735776000000</para>
                /// </summary>
                [NameInMap("lastSwitchTime")]
                [Validation(Required=false)]
                public long? LastSwitchTime { get; set; }

                /// <summary>
                /// <para>The project name.</para>
                /// 
                /// <b>Example:</b>
                /// <para>demo_sales_prod</para>
                /// </summary>
                [NameInMap("projectName")]
                [Validation(Required=false)]
                public string ProjectName { get; set; }

                /// <summary>
                /// <para>This field is not returned by the current list API operation.</para>
                /// 
                /// <b>Example:</b>
                /// <para>quota-demo</para>
                /// </summary>
                [NameInMap("quotaNickname")]
                [Validation(Required=false)]
                public string QuotaNickname { get; set; }

                /// <summary>
                /// <para>This field is not returned by the current list API operation.</para>
                /// 
                /// <b>Example:</b>
                /// <para>cn-hangzhou</para>
                /// </summary>
                [NameInMap("region")]
                [Validation(Required=false)]
                public string Region { get; set; }

                /// <summary>
                /// <para>This field is not returned by the current list API operation.</para>
                /// 
                /// <b>Example:</b>
                /// <para>inuse</para>
                /// </summary>
                [NameInMap("status")]
                [Validation(Required=false)]
                public string Status { get; set; }

                /// <summary>
                /// <para>The number of project tables recorded in the disaster recovery metadata.</para>
                /// 
                /// <b>Example:</b>
                /// <para>12</para>
                /// </summary>
                [NameInMap("tableCnt")]
                [Validation(Required=false)]
                public long? TableCnt { get; set; }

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
            /// <para>The actual number of entries per page.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("pageSize")]
            [Validation(Required=false)]
            public long? PageSize { get; set; }

            /// <summary>
            /// <para>The total number of disaster recovery registration records that meet the filtering conditions.</para>
            /// 
            /// <b>Example:</b>
            /// <para>12</para>
            /// </summary>
            [NameInMap("totalCount")]
            [Validation(Required=false)]
            public long? TotalCount { get; set; }

        }

        /// <summary>
        /// <para>The error code. This parameter is empty if the request is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>NO_PERMISSION</para>
        /// </summary>
        [NameInMap("errorCode")]
        [Validation(Required=false)]
        public string ErrorCode { get; set; }

        /// <summary>
        /// <para>The error message. This parameter is empty if the request is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Access denied.</para>
        /// </summary>
        [NameInMap("errorMsg")]
        [Validation(Required=false)]
        public string ErrorMsg { get; set; }

        /// <summary>
        /// <para>The HTTP status code in the response body. This parameter is empty if the query is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("httpCode")]
        [Validation(Required=false)]
        public int? HttpCode { get; set; }

        /// <summary>
        /// <para>The unique identifier of the request, which can be used for troubleshooting.</para>
        /// 
        /// <b>Example:</b>
        /// <para>4C10A9B2-301D-4D8F-A772-7EC99C000001</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
