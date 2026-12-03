// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ESA20240910.Models
{
    public class CreateOriginPoolRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether the origin pool is enabled. Valid values:</para>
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
        /// <para>The name of the origin pool. The name must be unique within a site.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>pool1</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The origin servers added to the origin pool. Specify multiple origin servers as an array.</para>
        /// </summary>
        [NameInMap("Origins")]
        [Validation(Required=false)]
        public List<CreateOriginPoolRequestOrigins> Origins { get; set; }
        public class CreateOriginPoolRequestOrigins : TeaModel {
            /// <summary>
            /// <para>The addresses of the origin server, such as <a href="http://www.example.com">www.example.com</a>. If Type is set to tunnel_route, enter the decimal character string of an existing tunnel routing ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="http://www.example.com">www.example.com</a></para>
            /// </summary>
            [NameInMap("Address")]
            [Validation(Required=false)]
            public string Address { get; set; }

            /// <summary>
            /// <para>The authentication information. If the origin server is an OSS or S3 origin server that requires authentication, you must specify the authentication configuration.</para>
            /// </summary>
            [NameInMap("AuthConf")]
            [Validation(Required=false)]
            public CreateOriginPoolRequestOriginsAuthConf AuthConf { get; set; }
            public class CreateOriginPoolRequestOriginsAuthConf : TeaModel {
                /// <summary>
                /// <para>The access key required for private authentication.</para>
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
                /// <item><description>public: public read/write. Used when the origin server is an OSS or S3 origin server with public read/write access.</description></item>
                /// <item><description>private_same_account: private access within the same account. Used when the origin server is an OSS origin server and the authentication type is private access within the same account.</description></item>
                /// <item><description>private_cross_account: private access across accounts. Used when the origin server is an OSS origin server and the authentication type is private access across accounts.</description></item>
                /// <item><description>private: private access. Used when the origin server is an S3 origin server and the authentication type is private access.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>public</para>
                /// </summary>
                [NameInMap("AuthType")]
                [Validation(Required=false)]
                public string AuthType { get; set; }

                /// <summary>
                /// <para>The origin server region required when the origin server is AWS S3.</para>
                /// 
                /// <b>Example:</b>
                /// <para>us-east-1</para>
                /// </summary>
                [NameInMap("Region")]
                [Validation(Required=false)]
                public string Region { get; set; }

                /// <summary>
                /// <para>The secret key required for private authentication.</para>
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
                /// <para>v2</para>
                /// </summary>
                [NameInMap("Version")]
                [Validation(Required=false)]
                public string Version { get; set; }

            }

            /// <summary>
            /// <para>Specifies whether the origin server is enabled. Valid values:</para>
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
            /// <para>The request header included in back-to-origin requests. Only the Host header is supported.</para>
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
            /// <para>The IP protocol version used for back-to-origin requests. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>round_robin: the default policy. Randomly polls IPv4 or IPv6 origin servers.</description></item>
            /// <item><description>ipv4_first: prioritizes IPv4 origin servers.</description></item>
            /// <item><description>ipv6_first: prioritizes IPv6 origin servers.</description></item>
            /// <item><description>follow: prioritizes the IP version used by the client.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>round_robin</para>
            /// </summary>
            [NameInMap("IpVersionPolicy")]
            [Validation(Required=false)]
            public string IpVersionPolicy { get; set; }

            /// <summary>
            /// <para>The name of the origin server. The name must be unique within an origin pool.</para>
            /// 
            /// <b>Example:</b>
            /// <para>origin1</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The type of the origin server. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>ip_domain: an origin server specified by an IP address or a domain name.</description></item>
            /// <item><description>OSS: an OSS origin server.</description></item>
            /// <item><description>S3: an AWS S3 origin server.</description></item>
            /// <item><description>tunnel_route: a tunnel route origin server. Set Address to an existing tunnel route ID. You do not need to specify InnerType and SourceInfo.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>ip_domain</para>
            /// </summary>
            [NameInMap("Type")]
            [Validation(Required=false)]
            public string Type { get; set; }

            /// <summary>
            /// <para>The weight of the origin server. Valid values: integers from 0 to 100.</para>
            /// 
            /// <b>Example:</b>
            /// <para>50</para>
            /// </summary>
            [NameInMap("Weight")]
            [Validation(Required=false)]
            public int? Weight { get; set; }

        }

        /// <summary>
        /// <para>The site ID. You can call the <a href="https://help.aliyun.com/document_detail/2850189.html">ListSites</a> operation to obtain the site ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>21655860979****</para>
        /// </summary>
        [NameInMap("SiteId")]
        [Validation(Required=false)]
        public long? SiteId { get; set; }

    }

}
