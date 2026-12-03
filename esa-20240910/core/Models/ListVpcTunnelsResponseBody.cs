// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ESA20240910.Models
{
    public class ListVpcTunnelsResponseBody : TeaModel {
        /// <summary>
        /// <para>The current page number.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of entries per page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>100</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>A1B2C3D4-1234-5678-9012-E1F2G3H4I5J6</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of entries.</para>
        /// 
        /// <b>Example:</b>
        /// <para>50</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public int? TotalCount { get; set; }

        /// <summary>
        /// <para>The total number of pages.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("TotalPage")]
        [Validation(Required=false)]
        public int? TotalPage { get; set; }

        /// <summary>
        /// <para>The VPC tunnel list.</para>
        /// </summary>
        [NameInMap("VpcTunnels")]
        [Validation(Required=false)]
        public List<ListVpcTunnelsResponseBodyVpcTunnels> VpcTunnels { get; set; }
        public class ListVpcTunnelsResponseBodyVpcTunnels : TeaModel {
            /// <summary>
            /// <para>The creation time in UTC.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2025-01-01T00:00:00Z</para>
            /// </summary>
            [NameInMap("CreateTime")]
            [Validation(Required=false)]
            public string CreateTime { get; set; }

            /// <summary>
            /// <para>The description.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Office VPC back-to-origin tunnel</para>
            /// </summary>
            [NameInMap("Description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>The VPC tunnel name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>my-vpc-tunnel</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The list of tunnel routes, where each route contains referenced resources.</para>
            /// </summary>
            [NameInMap("Routes")]
            [Validation(Required=false)]
            public List<ListVpcTunnelsResponseBodyVpcTunnelsRoutes> Routes { get; set; }
            public class ListVpcTunnelsResponseBodyVpcTunnelsRoutes : TeaModel {
                /// <summary>
                /// <para>The creation time in UTC.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2025-01-01T00:00:00Z</para>
                /// </summary>
                [NameInMap("CreateTime")]
                [Validation(Required=false)]
                public string CreateTime { get; set; }

                /// <summary>
                /// <para>The description.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Production cluster</para>
                /// </summary>
                [NameInMap("Description")]
                [Validation(Required=false)]
                public string Description { get; set; }

                /// <summary>
                /// <para>The cloud resource identity. For ECS, ALB, NLB, CLB, and ENI, the value is the instance ID. For OSS, the value is the bucket name. For IpTarget, the value is the destination IP address in the VPC. For VpcDomain, the value is the domain name that can be parsed in the VPC. For RDS, the value is the internal network connection domain name of the RDS instance.</para>
                /// 
                /// <b>Example:</b>
                /// <para>i-bp1xxxxxxxx</para>
                /// </summary>
                [NameInMap("Endpoint")]
                [Validation(Required=false)]
                public string Endpoint { get; set; }

                /// <summary>
                /// <para>The resources that reference the tunnel route, grouped by site. An empty array is returned if no resources reference the route.</para>
                /// </summary>
                [NameInMap("References")]
                [Validation(Required=false)]
                public List<ListVpcTunnelsResponseBodyVpcTunnelsRoutesReferences> References { get; set; }
                public class ListVpcTunnelsResponseBodyVpcTunnelsRoutesReferences : TeaModel {
                    /// <summary>
                    /// <para>The list of origin pools that reference the tunnel route.</para>
                    /// </summary>
                    [NameInMap("OriginPools")]
                    [Validation(Required=false)]
                    public List<ListVpcTunnelsResponseBodyVpcTunnelsRoutesReferencesOriginPools> OriginPools { get; set; }
                    public class ListVpcTunnelsResponseBodyVpcTunnelsRoutesReferencesOriginPools : TeaModel {
                        /// <summary>
                        /// <para>The origin pool ID.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>1234567893</para>
                        /// </summary>
                        [NameInMap("OriginPoolId")]
                        [Validation(Required=false)]
                        public long? OriginPoolId { get; set; }

                        /// <summary>
                        /// <para>The origin pool name.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>pool-1</para>
                        /// </summary>
                        [NameInMap("OriginPoolName")]
                        [Validation(Required=false)]
                        public string OriginPoolName { get; set; }

                    }

                    /// <summary>
                    /// <para>The list of DNS records that reference the tunnel route.</para>
                    /// </summary>
                    [NameInMap("Records")]
                    [Validation(Required=false)]
                    public List<ListVpcTunnelsResponseBodyVpcTunnelsRoutesReferencesRecords> Records { get; set; }
                    public class ListVpcTunnelsResponseBodyVpcTunnelsRoutesReferencesRecords : TeaModel {
                        /// <summary>
                        /// <para>The record ID.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>1234567892</para>
                        /// </summary>
                        [NameInMap("RecordId")]
                        [Validation(Required=false)]
                        public long? RecordId { get; set; }

                        /// <summary>
                        /// <para>The record name.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para><a href="http://www.example.com">www.example.com</a></para>
                        /// </summary>
                        [NameInMap("RecordName")]
                        [Validation(Required=false)]
                        public string RecordName { get; set; }

                    }

                    /// <summary>
                    /// <para>The site ID.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1234567894</para>
                    /// </summary>
                    [NameInMap("SiteId")]
                    [Validation(Required=false)]
                    public long? SiteId { get; set; }

                    /// <summary>
                    /// <para>The site name.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>example.com</para>
                    /// </summary>
                    [NameInMap("SiteName")]
                    [Validation(Required=false)]
                    public string SiteName { get; set; }

                }

                /// <summary>
                /// <para>The region where the cloud resource is located.</para>
                /// 
                /// <b>Example:</b>
                /// <para>cn-hangzhou</para>
                /// </summary>
                [NameInMap("Region")]
                [Validation(Required=false)]
                public string Region { get; set; }

                /// <summary>
                /// <para>The status of the tunnel route.</para>
                /// 
                /// <b>Example:</b>
                /// <para>active</para>
                /// </summary>
                [NameInMap("Status")]
                [Validation(Required=false)]
                public string Status { get; set; }

                /// <summary>
                /// <para>The tunnel route ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1234567891</para>
                /// </summary>
                [NameInMap("TunnelRouteId")]
                [Validation(Required=false)]
                public long? TunnelRouteId { get; set; }

                /// <summary>
                /// <para>The type of the cloud resource.</para>
                /// 
                /// <b>Example:</b>
                /// <para>ECS</para>
                /// </summary>
                [NameInMap("Type")]
                [Validation(Required=false)]
                public string Type { get; set; }

                /// <summary>
                /// <para>The update time in UTC.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2025-01-01T00:00:00Z</para>
                /// </summary>
                [NameInMap("UpdateTime")]
                [Validation(Required=false)]
                public string UpdateTime { get; set; }

                /// <summary>
                /// <para>The list of vSwitch IDs.</para>
                /// 
                /// <b>Example:</b>
                /// <para>[&quot;vsw-bp1xxxxxxxx&quot;]</para>
                /// </summary>
                [NameInMap("VSwitchIds")]
                [Validation(Required=false)]
                public List<string> VSwitchIds { get; set; }

                /// <summary>
                /// <para>The instance ID of the VPC where the cloud resource is located. This parameter is empty if not specified.</para>
                /// 
                /// <b>Example:</b>
                /// <para>vpc-bp1xxxxxxxx</para>
                /// </summary>
                [NameInMap("VpcId")]
                [Validation(Required=false)]
                public string VpcId { get; set; }

                /// <summary>
                /// <para>The parent VPC tunnel ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1234567890</para>
                /// </summary>
                [NameInMap("VpcTunnelId")]
                [Validation(Required=false)]
                public long? VpcTunnelId { get; set; }

            }

            /// <summary>
            /// <para>The status of the VPC tunnel.</para>
            /// 
            /// <b>Example:</b>
            /// <para>active</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The update time in UTC.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2025-01-01T00:00:00Z</para>
            /// </summary>
            [NameInMap("UpdateTime")]
            [Validation(Required=false)]
            public string UpdateTime { get; set; }

            /// <summary>
            /// <para>The VPC tunnel ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1234567890</para>
            /// </summary>
            [NameInMap("VpcTunnelId")]
            [Validation(Required=false)]
            public long? VpcTunnelId { get; set; }

        }

    }

}
