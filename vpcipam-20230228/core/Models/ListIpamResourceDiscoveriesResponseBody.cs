// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.VpcIpam20230228.Models
{
    public class ListIpamResourceDiscoveriesResponseBody : TeaModel {
        /// <summary>
        /// <para>The number of entries returned for the current request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("Count")]
        [Validation(Required=false)]
        public int? Count { get; set; }

        /// <summary>
        /// <para>The resource discovery instances.</para>
        /// </summary>
        [NameInMap("IpamResourceDiscoveries")]
        [Validation(Required=false)]
        public List<ListIpamResourceDiscoveriesResponseBodyIpamResourceDiscoveries> IpamResourceDiscoveries { get; set; }
        public class ListIpamResourceDiscoveriesResponseBodyIpamResourceDiscoveries : TeaModel {
            /// <summary>
            /// <para>The time when the resource discovery was created. The time is displayed in the ISO 8601 standard in the UTC time zone.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2022-07-01T02:05:23Z</para>
            /// </summary>
            [NameInMap("CreateTime")]
            [Validation(Required=false)]
            public string CreateTime { get; set; }

            /// <summary>
            /// <para>The description of the resource discovery.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test description</para>
            /// </summary>
            [NameInMap("IpamResourceDiscoveryDescription")]
            [Validation(Required=false)]
            public string IpamResourceDiscoveryDescription { get; set; }

            /// <summary>
            /// <para>The instance ID of the resource discovery.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ipam-res-disco-jt5f2af2u6nk2z321****</para>
            /// </summary>
            [NameInMap("IpamResourceDiscoveryId")]
            [Validation(Required=false)]
            public string IpamResourceDiscoveryId { get; set; }

            /// <summary>
            /// <para>The name of the resource discovery.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test</para>
            /// </summary>
            [NameInMap("IpamResourceDiscoveryName")]
            [Validation(Required=false)]
            public string IpamResourceDiscoveryName { get; set; }

            /// <summary>
            /// <para>The status of the resource discovery instance. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>Creating</b>: The instance is being created.</description></item>
            /// <item><description><b>Created</b>: The instance is created.</description></item>
            /// <item><description><b>Modifying</b>: The instance is being modified.</description></item>
            /// <item><description><b>Deleting</b>: The instance is being deleted.</description></item>
            /// <item><description><b>Deleted</b>: The instance is deleted.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Created</para>
            /// </summary>
            [NameInMap("IpamResourceDiscoveryStatus")]
            [Validation(Required=false)]
            public string IpamResourceDiscoveryStatus { get; set; }

            /// <summary>
            /// <para>The operating regions of the resource discovery.</para>
            /// </summary>
            [NameInMap("OperatingRegionList")]
            [Validation(Required=false)]
            public List<string> OperatingRegionList { get; set; }

            /// <summary>
            /// <para>The Alibaba Cloud account ID of the owner of the resource discovery instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1210123456******</para>
            /// </summary>
            [NameInMap("OwnerId")]
            [Validation(Required=false)]
            public long? OwnerId { get; set; }

            /// <summary>
            /// <para>The region ID of the queried resource discovery instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-hangzhou</para>
            /// </summary>
            [NameInMap("RegionId")]
            [Validation(Required=false)]
            public string RegionId { get; set; }

            /// <summary>
            /// <para>The resource group ID of the resource discovery.</para>
            /// 
            /// <b>Example:</b>
            /// <para>rg-aek2sermdd6****</para>
            /// </summary>
            [NameInMap("ResourceGroupId")]
            [Validation(Required=false)]
            public string ResourceGroupId { get; set; }

            /// <summary>
            /// <para>The sharing status of the resource discovery.</para>
            /// <list type="bullet">
            /// <item><description><para>If the value is empty, the resource discovery is a regular instance.</para>
            /// </description></item>
            /// <item><description><para>If the value is Shared, the resource discovery is obtained through sharing.</para>
            /// </description></item>
            /// <item><description><para>If the value is Sharing, the resource discovery is being shared.</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Shared</para>
            /// </summary>
            [NameInMap("ShareType")]
            [Validation(Required=false)]
            public string ShareType { get; set; }

            /// <summary>
            /// <para>The tags.</para>
            /// </summary>
            [NameInMap("Tags")]
            [Validation(Required=false)]
            public List<ListIpamResourceDiscoveriesResponseBodyIpamResourceDiscoveriesTags> Tags { get; set; }
            public class ListIpamResourceDiscoveriesResponseBodyIpamResourceDiscoveriesTags : TeaModel {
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
                /// <para>FinanceJoshua</para>
                /// </summary>
                [NameInMap("Value")]
                [Validation(Required=false)]
                public string Value { get; set; }

            }

            /// <summary>
            /// <para>The type of the resource discovery.</para>
            /// 
            /// <b>Example:</b>
            /// <para>system</para>
            /// </summary>
            [NameInMap("Type")]
            [Validation(Required=false)]
            public string Type { get; set; }

        }

        /// <summary>
        /// <para>The maximum number of entries to return for a single request. Valid values: 1 to 100. Default value: 10.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The pagination token for the next query. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>If <b>NextToken</b> is empty, no subsequent query is available.</description></item>
        /// <item><description>If <b>NextToken</b> returns a value, the value indicates the token for the next query.</description></item>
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
        /// <para>86137597-443F-5B66-B9B6-8514E0C50B8F</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of entries that meet the query conditions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public long? TotalCount { get; set; }

    }

}
