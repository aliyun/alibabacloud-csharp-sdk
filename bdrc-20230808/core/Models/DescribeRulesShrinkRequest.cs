// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.BDRC20230808.Models
{
    public class DescribeRulesShrinkRequest : TeaModel {
        /// <summary>
        /// <para>The maximum number of entries per page for a paged query. Maximum value: 50. Default value: 10.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The pagination token. Valid values: If NextToken is empty, no next query exists. If NextToken is returned, the value indicates the token for the next query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cae**********699</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The resource category ID. Filters the resource calculation results by the specified resource category. If this parameter is not specified, no filtering is applied. You can specify multiple resource category IDs separated by commas (,).</para>
        /// 
        /// <b>Example:</b>
        /// <para>rc-000***123</para>
        /// </summary>
        [NameInMap("ResourceCategoryId")]
        [Validation(Required=false)]
        public string ResourceCategoryId { get; set; }

        /// <summary>
        /// <para>The list of resource owner IDs, used in cross-account unified management. Filters the resource calculation results by the specified accounts. If this parameter is not specified, data of the current logon account is returned.</para>
        /// </summary>
        [NameInMap("ResourceOwnerIds")]
        [Validation(Required=false)]
        public string ResourceOwnerIdsShrink { get; set; }

        /// <summary>
        /// <para>The region ID of the resource. Filters the resource calculation results by the specified region. If this parameter is not specified, no filtering is applied. You can specify multiple region IDs separated by commas (,).</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("ResourceRegionId")]
        [Validation(Required=false)]
        public string ResourceRegionId { get; set; }

        /// <summary>
        /// <para>The resource type.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ACS::ECS::Instance</para>
        /// </summary>
        [NameInMap("ResourceType")]
        [Validation(Required=false)]
        public string ResourceType { get; set; }

    }

}
