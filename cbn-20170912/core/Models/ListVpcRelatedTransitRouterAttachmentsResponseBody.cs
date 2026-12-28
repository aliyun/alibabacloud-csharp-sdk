// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cbn20170912.Models
{
    public class ListVpcRelatedTransitRouterAttachmentsResponseBody : TeaModel {
        /// <summary>
        /// <para>The maximum number of entries per page used in this query. This value is consistent with the pagination limit in the request and does not represent the actual number of entries returned on the current page. The number of entries on the current page is the length of the RelatedTransitRouterAttachments array.</para>
        /// 
        /// <b>Example:</b>
        /// <para>100</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The token for querying the next page. A non-empty string indicates that there is a next page, and this value should be passed as is in the next request. An empty string indicates that the query is complete.</para>
        /// 
        /// <b>Example:</b>
        /// <para>97c506063332b770****************</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The list of transit router connections associated with the specified VPC.</para>
        /// </summary>
        [NameInMap("RelatedTransitRouterAttachments")]
        [Validation(Required=false)]
        public List<ListVpcRelatedTransitRouterAttachmentsResponseBodyRelatedTransitRouterAttachments> RelatedTransitRouterAttachments { get; set; }
        public class ListVpcRelatedTransitRouterAttachmentsResponseBodyRelatedTransitRouterAttachments : TeaModel {
            /// <summary>
            /// <para>The ID of the CEN instance to which the connection belongs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cen-nzj7********gw1j3</para>
            /// </summary>
            [NameInMap("CenId")]
            [Validation(Required=false)]
            public string CenId { get; set; }

            /// <summary>
            /// <para>The ID of the Alibaba Cloud account to which the Cloud Enterprise Network (CEN) instance of the connection belongs. This account may be different from the account to which the VPC belongs or the account of the caller.</para>
            /// 
            /// <b>Example:</b>
            /// <para>111527******5589</para>
            /// </summary>
            [NameInMap("CenOwnerId")]
            [Validation(Required=false)]
            public long? CenOwnerId { get; set; }

            /// <summary>
            /// <para>The time when the transit router connection was created. The time is displayed in ISO 8601 standard format and in UTC. Format: YYYY-MM-DDThh:mmZ.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-09-18T05:35Z</para>
            /// </summary>
            [NameInMap("CreationTime")]
            [Validation(Required=false)]
            public string CreationTime { get; set; }

            /// <summary>
            /// <para>The type of the resource associated with the connection. For example, VPC indicates a virtual private cloud.</para>
            /// 
            /// <b>Example:</b>
            /// <para>VPC</para>
            /// </summary>
            [NameInMap("ResourceType")]
            [Validation(Required=false)]
            public string ResourceType { get; set; }

            /// <summary>
            /// <para>The status of the transit router connection.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Attached</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The description of the transit router connection.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Transit router connection used to connect the business VPC</para>
            /// </summary>
            [NameInMap("TransitRouterAttachmentDescription")]
            [Validation(Required=false)]
            public string TransitRouterAttachmentDescription { get; set; }

            /// <summary>
            /// <para>The ID of the transit router connection.</para>
            /// 
            /// <b>Example:</b>
            /// <para>tr-attach-l6nm********q4dil</para>
            /// </summary>
            [NameInMap("TransitRouterAttachmentId")]
            [Validation(Required=false)]
            public string TransitRouterAttachmentId { get; set; }

            /// <summary>
            /// <para>The name of the transit router connection.</para>
            /// 
            /// <b>Example:</b>
            /// <para>business-vpc-attachment</para>
            /// </summary>
            [NameInMap("TransitRouterAttachmentName")]
            [Validation(Required=false)]
            public string TransitRouterAttachmentName { get; set; }

            /// <summary>
            /// <para>The ID of the transit router instance to which the connection belongs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>tr-hn3i********aau</para>
            /// </summary>
            [NameInMap("TransitRouterId")]
            [Validation(Required=false)]
            public string TransitRouterId { get; set; }

        }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>01A2AADB-<b><b>-</b></b>-****-********F820</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of connections that meet the query conditions. This value does not change with the current page size.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public int? TotalCount { get; set; }

    }

}
