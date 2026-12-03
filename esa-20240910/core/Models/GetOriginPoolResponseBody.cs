// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ESA20240910.Models
{
    public class GetOriginPoolResponseBody : TeaModel {
        /// <summary>
        /// <para>Indicates whether the origin address pool is enabled. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: Enabled.</description></item>
        /// <item><description>false: Disabled.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Enabled")]
        [Validation(Required=false)]
        public bool? Enabled { get; set; }

        /// <summary>
        /// <para>The origin address pool ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>103852052519****</para>
        /// </summary>
        [NameInMap("Id")]
        [Validation(Required=false)]
        public long? Id { get; set; }

        /// <summary>
        /// <para>The name of the origin address pool. The name must be unique within a site.</para>
        /// 
        /// <b>Example:</b>
        /// <para>pool1</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The information about the origin servers added to the origin address pool.</para>
        /// </summary>
        [NameInMap("Origins")]
        [Validation(Required=false)]
        public List<GetOriginPoolResponseBodyOrigins> Origins { get; set; }
        public class GetOriginPoolResponseBodyOrigins : TeaModel {
            /// <summary>
            /// <para>The addresses of the origin server, such as <a href="http://www.example.com">www.example.com</a>. If Type is set to tunnel_route, this parameter indicates the ID of the referenced tunnel routing.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="http://www.example.com">www.example.com</a></para>
            /// </summary>
            [NameInMap("Address")]
            [Validation(Required=false)]
            public string Address { get; set; }

            /// <summary>
            /// <para>The authentication information. If the origin server is OSS or S3 and requires authentication, you must pass the authentication configuration information.</para>
            /// </summary>
            [NameInMap("AuthConf")]
            [Validation(Required=false)]
            public GetOriginPoolResponseBodyOriginsAuthConf AuthConf { get; set; }
            public class GetOriginPoolResponseBodyOriginsAuthConf : TeaModel {
                /// <summary>
                /// <para>The AccessKey required when AuthType is set to private_cross_account or private.</para>
                /// 
                /// <b>Example:</b>
                /// <para>yourAccessKeyID</para>
                /// </summary>
                [NameInMap("AccessKey")]
                [Validation(Required=false)]
                public string AccessKey { get; set; }

                /// <summary>
                /// <para>The authentication type. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>public: Public read/write. Used when the origin server is OSS or S3 and has public read/write permissions.</description></item>
                /// <item><description>private_same_account: Private same-account. Used when the origin server is OSS and the authentication type is same-account private authentication.</description></item>
                /// <item><description>private_cross_account: Private cross-account. Used when the origin server is OSS and the authentication type is cross-account private authentication.</description></item>
                /// <item><description>private: Private. Used when the origin server is S3 and the authentication type is private.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>public</para>
                /// </summary>
                [NameInMap("AuthType")]
                [Validation(Required=false)]
                public string AuthType { get; set; }

                /// <summary>
                /// <para>The region of the origin server required when the origin server is AWS S3.</para>
                /// 
                /// <b>Example:</b>
                /// <para>us-east-1</para>
                /// </summary>
                [NameInMap("Region")]
                [Validation(Required=false)]
                public string Region { get; set; }

                /// <summary>
                /// <para>The SecretKey required when AuthType is set to private_cross_account or private.</para>
                /// 
                /// <b>Example:</b>
                /// <para>yourAccessKeySecret</para>
                /// </summary>
                [NameInMap("SecretKey")]
                [Validation(Required=false)]
                public string SecretKey { get; set; }

                /// <summary>
                /// <para>The signature version required when the origin server is AWS S3.</para>
                /// 
                /// <b>Example:</b>
                /// <para>v4</para>
                /// </summary>
                [NameInMap("Version")]
                [Validation(Required=false)]
                public string Version { get; set; }

            }

            /// <summary>
            /// <para>Indicates whether the origin server is enabled. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>true: Enabled.</description></item>
            /// <item><description>false: Disabled.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("Enabled")]
            [Validation(Required=false)]
            public bool? Enabled { get; set; }

            /// <summary>
            /// <para>The request header included in back-to-origin requests. Only Host is supported.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{
            ///         &quot;Host&quot;: [
            ///           &quot;example.com&quot;
            ///         ]
            ///       }</para>
            /// </summary>
            [NameInMap("Header")]
            [Validation(Required=false)]
            public object Header { get; set; }

            /// <summary>
            /// <para>The ID of the origin server.</para>
            /// 
            /// <b>Example:</b>
            /// <para>99750209487****</para>
            /// </summary>
            [NameInMap("Id")]
            [Validation(Required=false)]
            public long? Id { get; set; }

            /// <summary>
            /// <para>The internal type of the origin server. This parameter is read-only and generated by the server. If Type is set to tunnel_route, tunnel_route is returned.</para>
            /// 
            /// <b>Example:</b>
            /// <para>tunnel_route</para>
            /// </summary>
            [NameInMap("InnerType")]
            [Validation(Required=false)]
            public string InnerType { get; set; }

            /// <summary>
            /// <para>The IP protocol version used for back-to-origin requests. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>round_robin: Default policy. Randomly polls IPv4 or IPv6 origin servers.</description></item>
            /// <item><description>ipv4_first: Prioritizes IPv4 origin servers.</description></item>
            /// <item><description>ipv6_first: Prioritizes IPv6 origin servers.</description></item>
            /// <item><description>follow: Prioritizes the IP version used by the client.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>round_robin</para>
            /// </summary>
            [NameInMap("IpVersionPolicy")]
            [Validation(Required=false)]
            public string IpVersionPolicy { get; set; }

            /// <summary>
            /// <para>The name of the origin server.</para>
            /// 
            /// <b>Example:</b>
            /// <para>origin1</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The source information of the origin server. This parameter is read-only. If Type is set to tunnel_route, the server queries and populates this parameter based on the tunnel route ID in Address. You do not need to specify this parameter when creating or updating an origin server.</para>
            /// </summary>
            [NameInMap("SourceInfo")]
            [Validation(Required=false)]
            public GetOriginPoolResponseBodyOriginsSourceInfo SourceInfo { get; set; }
            public class GetOriginPoolResponseBodyOriginsSourceInfo : TeaModel {
                /// <summary>
                /// <para>The identifier of the cloud resource of the tunnel route, such as the instance ID, bucket name, IP address, or domain name.</para>
                /// 
                /// <b>Example:</b>
                /// <para>i-bp1xxxxxxxx</para>
                /// </summary>
                [NameInMap("Endpoint")]
                [Validation(Required=false)]
                public string Endpoint { get; set; }

                /// <summary>
                /// <para>The region where the cloud resource of the tunnel route is located.</para>
                /// 
                /// <b>Example:</b>
                /// <para>cn-hangzhou</para>
                /// </summary>
                [NameInMap("Region")]
                [Validation(Required=false)]
                public string Region { get; set; }

                /// <summary>
                /// <para>The ID of the referenced tunnel route.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1234567891</para>
                /// </summary>
                [NameInMap("TunnelRouteId")]
                [Validation(Required=false)]
                public long? TunnelRouteId { get; set; }

                /// <summary>
                /// <para>The cloud resource type of the tunnel route, such as ECS or NLB. This is different from the tunnel_route value of the origin server Type.</para>
                /// 
                /// <b>Example:</b>
                /// <para>ECS</para>
                /// </summary>
                [NameInMap("Type")]
                [Validation(Required=false)]
                public string Type { get; set; }

                /// <summary>
                /// <para>The list of vSwitch IDs specified for the tunnel route. This parameter is empty if not specified.</para>
                /// </summary>
                [NameInMap("VSwitchIds")]
                [Validation(Required=false)]
                public List<string> VSwitchIds { get; set; }

                /// <summary>
                /// <para>The instance ID of the VPC-connected instance specified for the tunnel routing. This parameter is empty if not specified.</para>
                /// 
                /// <b>Example:</b>
                /// <para>vpc-bp1xxxxxxxx</para>
                /// </summary>
                [NameInMap("VpcId")]
                [Validation(Required=false)]
                public string VpcId { get; set; }

                /// <summary>
                /// <para>The ID of the VPC tunnel to which the tunnel route belongs.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1234567890</para>
                /// </summary>
                [NameInMap("VpcTunnelId")]
                [Validation(Required=false)]
                public long? VpcTunnelId { get; set; }

            }

            /// <summary>
            /// <para>The type of the origin server. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>ip_domain: IP address or domain name origin server.</description></item>
            /// <item><description>OSS: OSS address origin server.</description></item>
            /// <item><description>S3: AWS S3 origin server.</description></item>
            /// <item><description>tunnel_route: Tunnel route origin server. For the actual cloud resource type, see SourceInfo.Type.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>ip_domain</para>
            /// </summary>
            [NameInMap("Type")]
            [Validation(Required=false)]
            public string Type { get; set; }

            /// <summary>
            /// <para>The weight. Valid values: integers from 0 to 100.</para>
            /// 
            /// <b>Example:</b>
            /// <para>50</para>
            /// </summary>
            [NameInMap("Weight")]
            [Validation(Required=false)]
            public int? Weight { get; set; }

        }

        /// <summary>
        /// <para>The domain name allocated to the origin IPAM pool, which can be used as the addresses of the origin server for records under the site.</para>
        /// 
        /// <b>Example:</b>
        /// <para>pool1.example.com</para>
        /// </summary>
        [NameInMap("RecordName")]
        [Validation(Required=false)]
        public string RecordName { get; set; }

        /// <summary>
        /// <para>The number of load balancing that reference this origin IPAM pool.</para>
        /// 
        /// <b>Example:</b>
        /// <para>5</para>
        /// </summary>
        [NameInMap("ReferenceLBCount")]
        [Validation(Required=false)]
        public int? ReferenceLBCount { get; set; }

        /// <summary>
        /// <para>The reference information of the origin IPAM pool. An origin IPAM pool is considered referenced when it is configured in load balancing or configured as an origin server in a record.</para>
        /// </summary>
        [NameInMap("References")]
        [Validation(Required=false)]
        public GetOriginPoolResponseBodyReferences References { get; set; }
        public class GetOriginPoolResponseBodyReferences : TeaModel {
            /// <summary>
            /// <para>The list of Layer 7 records that use this origin address pool as the origin server.</para>
            /// </summary>
            [NameInMap("DnsRecords")]
            [Validation(Required=false)]
            public List<GetOriginPoolResponseBodyReferencesDnsRecords> DnsRecords { get; set; }
            public class GetOriginPoolResponseBodyReferencesDnsRecords : TeaModel {
                /// <summary>
                /// <para>The ID of the record.</para>
                /// 
                /// <b>Example:</b>
                /// <para>104285288635****</para>
                /// </summary>
                [NameInMap("Id")]
                [Validation(Required=false)]
                public long? Id { get; set; }

                /// <summary>
                /// <para>The name of the record.</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="http://www.example.com">www.example.com</a></para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

            }

            /// <summary>
            /// <para>The list of Layer 4 records that use this origin address pool as the origin server.</para>
            /// </summary>
            [NameInMap("IPARecords")]
            [Validation(Required=false)]
            public List<GetOriginPoolResponseBodyReferencesIPARecords> IPARecords { get; set; }
            public class GetOriginPoolResponseBodyReferencesIPARecords : TeaModel {
                /// <summary>
                /// <para>The ID of the record.</para>
                /// 
                /// <b>Example:</b>
                /// <para>104285288635****</para>
                /// </summary>
                [NameInMap("Id")]
                [Validation(Required=false)]
                public long? Id { get; set; }

                /// <summary>
                /// <para>The name of the record.</para>
                /// 
                /// <b>Example:</b>
                /// <para>ipa.example.com</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

            }

            /// <summary>
            /// <para>The list of load balancing that use this origin IPAM pool.</para>
            /// </summary>
            [NameInMap("LoadBalancers")]
            [Validation(Required=false)]
            public List<GetOriginPoolResponseBodyReferencesLoadBalancers> LoadBalancers { get; set; }
            public class GetOriginPoolResponseBodyReferencesLoadBalancers : TeaModel {
                /// <summary>
                /// <para>The load balancing ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>99874066052****</para>
                /// </summary>
                [NameInMap("Id")]
                [Validation(Required=false)]
                public long? Id { get; set; }

                /// <summary>
                /// <para>The load balancing name.</para>
                /// 
                /// <b>Example:</b>
                /// <para>lb1.example.com</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

            }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>04F0F334-1335-436C-A1D7-6C044FE73368</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The ID of the site to which the origin address pool belongs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>21655860979****</para>
        /// </summary>
        [NameInMap("SiteId")]
        [Validation(Required=false)]
        public long? SiteId { get; set; }

    }

}
