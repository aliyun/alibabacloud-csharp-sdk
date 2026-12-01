// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.VpcIpam20230228.Models
{
    public class ListIpamScopesResponseBody : TeaModel {
        /// <summary>
        /// <para>The number of entries returned for the paginated query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("Count")]
        [Validation(Required=false)]
        public long? Count { get; set; }

        /// <summary>
        /// <para>The list of IPAM scopes.</para>
        /// </summary>
        [NameInMap("IpamScopes")]
        [Validation(Required=false)]
        public List<ListIpamScopesResponseBodyIpamScopes> IpamScopes { get; set; }
        public class ListIpamScopesResponseBodyIpamScopes : TeaModel {
            /// <summary>
            /// <para>The time when the IPAM scope was created. The time is displayed in the ISO 8601 standard in the UTC time zone.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2022-04-18T03:12:37Z</para>
            /// </summary>
            [NameInMap("CreateTime")]
            [Validation(Required=false)]
            public string CreateTime { get; set; }

            /// <summary>
            /// <para>The instance ID of the IPAM.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ipam-ccxbnsbhew0d6t****</para>
            /// </summary>
            [NameInMap("IpamId")]
            [Validation(Required=false)]
            public string IpamId { get; set; }

            /// <summary>
            /// <para>The description of the IPAM scope.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test description</para>
            /// </summary>
            [NameInMap("IpamScopeDescription")]
            [Validation(Required=false)]
            public string IpamScopeDescription { get; set; }

            /// <summary>
            /// <para>The instance ID of the IPAM scope.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ipam-scope-glfmcyldpm8lsy****</para>
            /// </summary>
            [NameInMap("IpamScopeId")]
            [Validation(Required=false)]
            public string IpamScopeId { get; set; }

            /// <summary>
            /// <para>The name of the IPAM scope.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test</para>
            /// </summary>
            [NameInMap("IpamScopeName")]
            [Validation(Required=false)]
            public string IpamScopeName { get; set; }

            /// <summary>
            /// <para>The scope type of the IPAM scope. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>public</b>: Indicates the public network type.</description></item>
            /// <item><description><b>private</b>: Indicates the private network type.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>private</para>
            /// </summary>
            [NameInMap("IpamScopeType")]
            [Validation(Required=false)]
            public string IpamScopeType { get; set; }

            /// <summary>
            /// <para>Indicates whether the IPAM scope is the default scope. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>true</b>: The IPAM scope is the default scope.</description></item>
            /// <item><description><b>false</b>: The IPAM scope is not the default scope.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("IsDefault")]
            [Validation(Required=false)]
            public bool? IsDefault { get; set; }

            /// <summary>
            /// <para>The Alibaba Cloud account of the resource owner of the IPAM scope.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1210123456******</para>
            /// </summary>
            [NameInMap("OwnerId")]
            [Validation(Required=false)]
            public long? OwnerId { get; set; }

            /// <summary>
            /// <para>The number of IPAM pools in the IPAM scope.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("PoolCount")]
            [Validation(Required=false)]
            public int? PoolCount { get; set; }

            /// <summary>
            /// <para>The region ID of the queried IPAM scope.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-hangzhou</para>
            /// </summary>
            [NameInMap("RegionId")]
            [Validation(Required=false)]
            public string RegionId { get; set; }

            /// <summary>
            /// <para>The ID of the resource group to which the IPAM scope belongs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>rg-acfmxazb4ph6aiy****</para>
            /// </summary>
            [NameInMap("ResourceGroupId")]
            [Validation(Required=false)]
            public string ResourceGroupId { get; set; }

            /// <summary>
            /// <para>The status of the IPAM scope. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>Creating</b>: The IPAM scope is being created.</description></item>
            /// <item><description><b>Created</b>: The IPAM scope is created.</description></item>
            /// <item><description><b>Deleting</b>: The IPAM scope is being deleted.</description></item>
            /// <item><description><b>Deleted</b>: The IPAM scope is deleted.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Created</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The list of tags.</para>
            /// </summary>
            [NameInMap("Tags")]
            [Validation(Required=false)]
            public List<ListIpamScopesResponseBodyIpamScopesTags> Tags { get; set; }
            public class ListIpamScopesResponseBodyIpamScopesTags : TeaModel {
                /// <summary>
                /// <para>The tag key.</para>
                /// 
                /// <b>Example:</b>
                /// <para>FinanceDept</para>
                /// </summary>
                [NameInMap("Key")]
                [Validation(Required=false)]
                public string Key { get; set; }

                /// <summary>
                /// <para>The tag value.</para>
                /// 
                /// <b>Example:</b>
                /// <para>FinanceDept</para>
                /// </summary>
                [NameInMap("Value")]
                [Validation(Required=false)]
                public string Value { get; set; }

            }

            /// <summary>
            /// <para>Indicates whether the vSwitch CIDR conflict detection feature is enabled in the custom scope.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("VSwitchConflictDetection")]
            [Validation(Required=false)]
            public bool? VSwitchConflictDetection { get; set; }

        }

        /// <summary>
        /// <para>The maximum number of entries to return for a paginated query. Valid values: 1 to 100. Default value: 10.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public long? MaxResults { get; set; }

        /// <summary>
        /// <para>The token for the next query. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>If <b>NextToken</b> is empty, no next query is required.</description></item>
        /// <item><description>If <b>NextToken</b> has a return value, the value is the token for the next query.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>FFmyTO70tTpLG6I3FmYAXGKPd****</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>8859C501-97E7-53D4-B94B-2A9E16003B22</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of queried entries.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1000</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public long? TotalCount { get; set; }

    }

}
