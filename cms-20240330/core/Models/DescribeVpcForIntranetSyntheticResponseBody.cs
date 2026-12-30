// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class DescribeVpcForIntranetSyntheticResponseBody : TeaModel {
        /// <summary>
        /// <para>The description of the processing result for this request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>successful</para>
        /// </summary>
        [NameInMap("message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The page number of the current query result. When queryAll is set to true, the page number of the merged result is 1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("pageNumber")]
        [Validation(Required=false)]
        public long? PageNumber { get; set; }

        /// <summary>
        /// <para>The page size of the current query result. When queryAll is set to true, this value indicates the number of VPCs returned in the merged result.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("pageSize")]
        [Validation(Required=false)]
        public long? PageSize { get; set; }

        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>4A1E9D3C-7B20-4F62-9450-3C4E8D7A1F2B</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the request was processed successfully. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: The request was processed successfully.</description></item>
        /// <item><description>false: The request failed.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

        /// <summary>
        /// <para>The total number of VPCs that meet the query conditions. When queryAll is set to true, this value indicates the number of VPCs returned in the merged result.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("totalCount")]
        [Validation(Required=false)]
        public long? TotalCount { get; set; }

        /// <summary>
        /// <para>The list of virtual private clouds (VPCs) returned by the query. Each item includes the VPC ID and name.</para>
        /// </summary>
        [NameInMap("vpcs")]
        [Validation(Required=false)]
        public List<DescribeVpcForIntranetSyntheticResponseBodyVpcs> Vpcs { get; set; }
        public class DescribeVpcForIntranetSyntheticResponseBodyVpcs : TeaModel {
            /// <summary>
            /// <para>The ID of the returned virtual private cloud (VPC).</para>
            /// 
            /// <b>Example:</b>
            /// <para>vpc-bp1k7m3n9p2q4r6s8t0uv</para>
            /// </summary>
            [NameInMap("vpcId")]
            [Validation(Required=false)]
            public string VpcId { get; set; }

            /// <summary>
            /// <para>The name of the returned virtual private cloud (VPC).</para>
            /// 
            /// <b>Example:</b>
            /// <para>vpc1</para>
            /// </summary>
            [NameInMap("vpcName")]
            [Validation(Required=false)]
            public string VpcName { get; set; }

        }

    }

}
