// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cbn20170912.Models
{
    public class ListVpcRelatedTransitRouterAttachmentsRequest : TeaModel {
        /// <summary>
        /// <para>The maximum number of entries to return per page in a paged query. Valid values: 1 to 100. Default value: 100.</para>
        /// 
        /// <b>Example:</b>
        /// <para>100</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The paging token for a paged query. For the first query, you can omit this parameter or pass an empty character string. To query the next page, pass the non-empty NextToken returned in the previous response as is. Do not construct or modify the token.</para>
        /// 
        /// <b>Example:</b>
        /// <para>97c506063332b770****************</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        [NameInMap("OwnerAccount")]
        [Validation(Required=false)]
        public string OwnerAccount { get; set; }

        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public long? OwnerId { get; set; }

        /// <summary>
        /// <para>The ID of the region where the transit router is deployed. The example value cn-shanghai applies to the China (Shanghai) region.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-shanghai</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>The ID of the virtual private cloud (VPC) instance for which you want to query associated connections.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>vpc-hn3d********ml8i43</para>
        /// </summary>
        [NameInMap("ResourceId")]
        [Validation(Required=false)]
        public string ResourceId { get; set; }

        [NameInMap("ResourceOwnerAccount")]
        [Validation(Required=false)]
        public string ResourceOwnerAccount { get; set; }

        [NameInMap("ResourceOwnerId")]
        [Validation(Required=false)]
        public long? ResourceOwnerId { get; set; }

        /// <summary>
        /// <para>The status used to filter transit router connections.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Attached</para>
        /// </summary>
        [NameInMap("Status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <para>The ID of the transit router instance used to filter connections.</para>
        /// 
        /// <b>Example:</b>
        /// <para>tr-hn3i********aau</para>
        /// </summary>
        [NameInMap("TrInstanceId")]
        [Validation(Required=false)]
        public string TrInstanceId { get; set; }

        /// <summary>
        /// <para>The ID of the transit router connection to query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>tr-attach-l6nm********q4dil</para>
        /// </summary>
        [NameInMap("TransitRouterAttachmentId")]
        [Validation(Required=false)]
        public string TransitRouterAttachmentId { get; set; }

    }

}
