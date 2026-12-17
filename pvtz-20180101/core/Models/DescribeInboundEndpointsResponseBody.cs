// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Pvtz20180101.Models
{
    public class DescribeInboundEndpointsResponseBody : TeaModel {
        [NameInMap("InboundEndpoints")]
        [Validation(Required=false)]
        public DescribeInboundEndpointsResponseBodyInboundEndpoints InboundEndpoints { get; set; }
        public class DescribeInboundEndpointsResponseBodyInboundEndpoints : TeaModel {
            [NameInMap("InboundEndpoint")]
            [Validation(Required=false)]
            public List<DescribeInboundEndpointsResponseBodyInboundEndpointsInboundEndpoint> InboundEndpoint { get; set; }
            public class DescribeInboundEndpointsResponseBodyInboundEndpointsInboundEndpoint : TeaModel {
                [NameInMap("CreateTime")]
                [Validation(Required=false)]
                public string CreateTime { get; set; }

                [NameInMap("CreateTimestamp")]
                [Validation(Required=false)]
                public long? CreateTimestamp { get; set; }

                [NameInMap("EndpointType")]
                [Validation(Required=false)]
                public string EndpointType { get; set; }

                [NameInMap("Id")]
                [Validation(Required=false)]
                public string Id { get; set; }

                [NameInMap("IpConfigs")]
                [Validation(Required=false)]
                public DescribeInboundEndpointsResponseBodyInboundEndpointsInboundEndpointIpConfigs IpConfigs { get; set; }
                public class DescribeInboundEndpointsResponseBodyInboundEndpointsInboundEndpointIpConfigs : TeaModel {
                    [NameInMap("IpConfig")]
                    [Validation(Required=false)]
                    public List<DescribeInboundEndpointsResponseBodyInboundEndpointsInboundEndpointIpConfigsIpConfig> IpConfig { get; set; }
                    public class DescribeInboundEndpointsResponseBodyInboundEndpointsInboundEndpointIpConfigsIpConfig : TeaModel {
                        [NameInMap("AzId")]
                        [Validation(Required=false)]
                        public string AzId { get; set; }

                        [NameInMap("CidrBlock")]
                        [Validation(Required=false)]
                        public string CidrBlock { get; set; }

                        [NameInMap("Ip")]
                        [Validation(Required=false)]
                        public string Ip { get; set; }

                        [NameInMap("VSwitchId")]
                        [Validation(Required=false)]
                        public string VSwitchId { get; set; }

                    }

                }

                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                [NameInMap("SecurityGroupId")]
                [Validation(Required=false)]
                public string SecurityGroupId { get; set; }

                [NameInMap("SpecVersion")]
                [Validation(Required=false)]
                public string SpecVersion { get; set; }

                [NameInMap("Status")]
                [Validation(Required=false)]
                public string Status { get; set; }

                [NameInMap("UpdateTime")]
                [Validation(Required=false)]
                public string UpdateTime { get; set; }

                [NameInMap("UpdateTimestamp")]
                [Validation(Required=false)]
                public long? UpdateTimestamp { get; set; }

                [NameInMap("VpcId")]
                [Validation(Required=false)]
                public string VpcId { get; set; }

                [NameInMap("VpcName")]
                [Validation(Required=false)]
                public string VpcName { get; set; }

                [NameInMap("VpcRegionId")]
                [Validation(Required=false)]
                public string VpcRegionId { get; set; }

            }

        }

        /// <summary>
        /// <para>The current page number.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The page size.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>39CB16E5-4180-49F2-A060-23C0ECEB80D9</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of items.</para>
        /// 
        /// <b>Example:</b>
        /// <para>100</para>
        /// </summary>
        [NameInMap("TotalItems")]
        [Validation(Required=false)]
        public int? TotalItems { get; set; }

        /// <summary>
        /// <para>The total number of pages.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("TotalPages")]
        [Validation(Required=false)]
        public int? TotalPages { get; set; }

    }

}
