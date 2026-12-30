// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class DescribeVpcForIntranetSyntheticRequest : TeaModel {
        /// <summary>
        /// <para>The maximum number of data records to return in this request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("maxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The optional string query parameter for pagination. The example value demonstrates the string format only and cannot be used directly for pagination. To query VPCs by page, omit this parameter and use pageNumber and pageSize to specify the page number and page size.</para>
        /// 
        /// <b>Example:</b>
        /// <para>VGhpcy1pcy1hLXNhbXBsZQ==</para>
        /// </summary>
        [NameInMap("nextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The page number to query. This parameter takes effect only when queryAll is set to false. Default value: 1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("pageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The maximum number of VPCs to return per page. This parameter takes effect only when queryAll is set to false. Valid values: 1 to 50. Default value: 10.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("pageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>Specifies whether to merge the query results of all pages. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: Merges the results of all pages.</description></item>
        /// <item><description>false: Queries results by page.
        /// Default value: false.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("queryAll")]
        [Validation(Required=false)]
        public bool? QueryAll { get; set; }

        /// <summary>
        /// <para>The ID of the region where the VPCs to query are located.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("region")]
        [Validation(Required=false)]
        public string Region { get; set; }

        /// <summary>
        /// <para>The ID of the virtual private cloud (VPC) to query. This parameter is used to filter results by VPC.</para>
        /// 
        /// <b>Example:</b>
        /// <para>vpc-bp1k7m3n9p2q4r6s8t0uv</para>
        /// </summary>
        [NameInMap("vpcId")]
        [Validation(Required=false)]
        public string VpcId { get; set; }

    }

}
