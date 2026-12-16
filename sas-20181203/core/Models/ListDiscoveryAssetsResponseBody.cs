// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class ListDiscoveryAssetsResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of discovered assets.</para>
        /// </summary>
        [NameInMap("DiscoveryAssets")]
        [Validation(Required=false)]
        public List<ListDiscoveryAssetsResponseBodyDiscoveryAssets> DiscoveryAssets { get; set; }
        public class ListDiscoveryAssetsResponseBodyDiscoveryAssets : TeaModel {
            /// <summary>
            /// <para>The public key algorithm of the certificate.</para>
            /// 
            /// <b>Example:</b>
            /// <para>RSA</para>
            /// </summary>
            [NameInMap("Algorithm")]
            [Validation(Required=false)]
            public string Algorithm { get; set; }

            /// <summary>
            /// <para>The list of application components.</para>
            /// </summary>
            [NameInMap("ApplicationList")]
            [Validation(Required=false)]
            public List<string> ApplicationList { get; set; }

            /// <summary>
            /// <para>The number of cloud assets associated with the IP address.</para>
            /// 
            /// <b>Example:</b>
            /// <para>3</para>
            /// </summary>
            [NameInMap("AssetCount")]
            [Validation(Required=false)]
            public int? AssetCount { get; set; }

            /// <summary>
            /// <para>The asset details. It is a JSON string and is returned only in the subdomain scenario. The keys include portPreview (port preview list), portTotalCount, urlCount, pageUrlCount, apiUrlCount, staticUrlCount, and apiCount.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;portPreview&quot;:[&quot;80&quot;,&quot;443&quot;],&quot;portTotalCount&quot;:2,&quot;urlCount&quot;:10,&quot;pageUrlCount&quot;:6,&quot;apiUrlCount&quot;:4,&quot;staticUrlCount&quot;:3,&quot;apiCount&quot;:2}</para>
            /// </summary>
            [NameInMap("AssetDetail")]
            [Validation(Required=false)]
            public string AssetDetail { get; set; }

            /// <summary>
            /// <para>The associated cloud asset information.</para>
            /// </summary>
            [NameInMap("AssetInfo")]
            [Validation(Required=false)]
            public ListDiscoveryAssetsResponseBodyDiscoveryAssetsAssetInfo AssetInfo { get; set; }
            public class ListDiscoveryAssetsResponseBodyDiscoveryAssetsAssetInfo : TeaModel {
                /// <summary>
                /// <para>The subtype of the cloud asset.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("AssetSubType")]
                [Validation(Required=false)]
                public int? AssetSubType { get; set; }

                /// <summary>
                /// <para>The Asset Type of the cloud asset.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("AssetType")]
                [Validation(Required=false)]
                public int? AssetType { get; set; }

                /// <summary>
                /// <para>The instance ID of the cloud asset.</para>
                /// 
                /// <b>Example:</b>
                /// <para>i-bp18ifsr1tu1dx39****</para>
                /// </summary>
                [NameInMap("InstanceId")]
                [Validation(Required=false)]
                public string InstanceId { get; set; }

                /// <summary>
                /// <para>The name of the cloud asset instance. If the name is empty, the instance ID is returned instead.</para>
                /// 
                /// <b>Example:</b>
                /// <para>db-server-01</para>
                /// </summary>
                [NameInMap("InstanceName")]
                [Validation(Required=false)]
                public string InstanceName { get; set; }

                /// <summary>
                /// <para>The ID of the region where the cloud asset is located.</para>
                /// 
                /// <b>Example:</b>
                /// <para>cn-hangzhou</para>
                /// </summary>
                [NameInMap("RegionId")]
                [Validation(Required=false)]
                public string RegionId { get; set; }

                /// <summary>
                /// <para>The vendor of the cloud asset. A value of 0 indicates Alibaba Cloud.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("Vendor")]
                [Validation(Required=false)]
                public int? Vendor { get; set; }

            }

            /// <summary>
            /// <para>The organization of the certificate subject.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Example Organization</para>
            /// </summary>
            [NameInMap("Brand")]
            [Validation(Required=false)]
            public string Brand { get; set; }

            /// <summary>
            /// <para>The type of the certificate.</para>
            /// 
            /// <b>Example:</b>
            /// <para>DV</para>
            /// </summary>
            [NameInMap("CertType")]
            [Validation(Required=false)]
            public string CertType { get; set; }

            /// <summary>
            /// <para>The version of the certificate.</para>
            /// 
            /// <b>Example:</b>
            /// <para>3</para>
            /// </summary>
            [NameInMap("CertVersion")]
            [Validation(Required=false)]
            public string CertVersion { get; set; }

            /// <summary>
            /// <para>The country or region to which the IP address belongs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>CN</para>
            /// </summary>
            [NameInMap("Country")]
            [Validation(Required=false)]
            public string Country { get; set; }

            /// <summary>
            /// <para>The creation time. It is a UNIX timestamp in milliseconds. In the subdomain scenario, this is the WHOIS registration time. In the certificate scenario, this is the effective period of the certificate. In the website scenario, this is the discovery time.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1657244824669</para>
            /// </summary>
            [NameInMap("CreateTime")]
            [Validation(Required=false)]
            public long? CreateTime { get; set; }

            /// <summary>
            /// <para>The WHOIS name server information. It is returned as an original string and may be a JSON array string.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[&quot;ns1.example.test&quot;]</para>
            /// </summary>
            [NameInMap("Dns")]
            [Validation(Required=false)]
            public string Dns { get; set; }

            /// <summary>
            /// <para>The subdomain. In the domain name details scenario, this is a concatenation of the domain name and port. In the cloud resource scenario, this is the asset key.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="http://www.example.test">www.example.test</a></para>
            /// </summary>
            [NameInMap("Domain")]
            [Validation(Required=false)]
            public string Domain { get; set; }

            /// <summary>
            /// <para>The original value of the WHOIS domain name status.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ok</para>
            /// </summary>
            [NameInMap("DomainStatus")]
            [Validation(Required=false)]
            public string DomainStatus { get; set; }

            /// <summary>
            /// <para>The expiration time. It is a UNIX timestamp in milliseconds. In the subdomain scenario, this is the WHOIS expiration time. In the certificate scenario, this is the expiration time of the certificate.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1688780824669</para>
            /// </summary>
            [NameInMap("ExpireTime")]
            [Validation(Required=false)]
            public long? ExpireTime { get; set; }

            /// <summary>
            /// <para>The ISP to which the IP address belongs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Alibaba</para>
            /// </summary>
            [NameInMap("ISP")]
            [Validation(Required=false)]
            public string ISP { get; set; }

            /// <summary>
            /// <para>The ID of the asset record.</para>
            /// 
            /// <b>Example:</b>
            /// <para>12345</para>
            /// </summary>
            [NameInMap("Id")]
            [Validation(Required=false)]
            public long? Id { get; set; }

            /// <summary>
            /// <para>The IP address.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1.2.3.4</para>
            /// </summary>
            [NameInMap("IpAddress")]
            [Validation(Required=false)]
            public string IpAddress { get; set; }

            /// <summary>
            /// <para>The organization of the certificate issuer.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Example CA</para>
            /// </summary>
            [NameInMap("Issuer")]
            [Validation(Required=false)]
            public string Issuer { get; set; }

            /// <summary>
            /// <para>The status of the certificate. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>ASSIGNED</b>: Normal.</description></item>
            /// <item><description><b>EXPIRED</b>: Expired.</description></item>
            /// <item><description><b>INVALID</b>: Invalid.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>ASSIGNED</para>
            /// </summary>
            [NameInMap("LicenseStatus")]
            [Validation(Required=false)]
            public string LicenseStatus { get; set; }

            /// <summary>
            /// <para>The owning department. This field is returned only in the subdomain scenario.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Security Department</para>
            /// </summary>
            [NameInMap("OwnerDepartment")]
            [Validation(Required=false)]
            public string OwnerDepartment { get; set; }

            /// <summary>
            /// <para>The port.</para>
            /// 
            /// <b>Example:</b>
            /// <para>8443</para>
            /// </summary>
            [NameInMap("Port")]
            [Validation(Required=false)]
            public string Port { get; set; }

            /// <summary>
            /// <para>The number of open ports for the IP address.</para>
            /// 
            /// <b>Example:</b>
            /// <para>5</para>
            /// </summary>
            [NameInMap("PortCount")]
            [Validation(Required=false)]
            public int? PortCount { get; set; }

            /// <summary>
            /// <para>The product fingerprint.</para>
            /// 
            /// <b>Example:</b>
            /// <para>nginx</para>
            /// </summary>
            [NameInMap("Product")]
            [Validation(Required=false)]
            public string Product { get; set; }

            /// <summary>
            /// <para>The protocol.</para>
            /// 
            /// <b>Example:</b>
            /// <para>https</para>
            /// </summary>
            [NameInMap("Protocol")]
            [Validation(Required=false)]
            public string Protocol { get; set; }

            /// <summary>
            /// <para>The domain name registrar.</para>
            /// 
            /// <b>Example:</b>
            /// <para>DNSPod, Inc.</para>
            /// </summary>
            [NameInMap("Reg")]
            [Validation(Required=false)]
            public string Reg { get; set; }

            /// <summary>
            /// <para>The list of associated domain names.</para>
            /// </summary>
            [NameInMap("RelatedDomain")]
            [Validation(Required=false)]
            public List<string> RelatedDomain { get; set; }

            /// <summary>
            /// <para>The list of associated IP addresses.</para>
            /// </summary>
            [NameInMap("RelatedIP")]
            [Validation(Required=false)]
            public List<string> RelatedIP { get; set; }

            /// <summary>
            /// <para>The ID of the cloud resource associated with the certificate.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cas-8vb3a9f2****</para>
            /// </summary>
            [NameInMap("ResourceId")]
            [Validation(Required=false)]
            public string ResourceId { get; set; }

            /// <summary>
            /// <para>The name of the cloud resource associated with the certificate.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example-cert-resource</para>
            /// </summary>
            [NameInMap("ResourceName")]
            [Validation(Required=false)]
            public string ResourceName { get; set; }

            /// <summary>
            /// <para>The root domain name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example.test</para>
            /// </summary>
            [NameInMap("RootDomain")]
            [Validation(Required=false)]
            public string RootDomain { get; set; }

            /// <summary>
            /// <para>The certificate sequence number.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0A1B2C3D4E5F</para>
            /// </summary>
            [NameInMap("SerialNumber")]
            [Validation(Required=false)]
            public string SerialNumber { get; set; }

            /// <summary>
            /// <para>The service fingerprint.</para>
            /// 
            /// <b>Example:</b>
            /// <para>https</para>
            /// </summary>
            [NameInMap("Service")]
            [Validation(Required=false)]
            public string Service { get; set; }

            /// <summary>
            /// <para>The source of the asset. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>CLOUD_ASSET</b>: Cloud asset.</description></item>
            /// <item><description><b>MULTI_CLOUD_ASSET</b>: Multi-cloud asset.</description></item>
            /// <item><description><b>OUT_CLOUD</b>: Off-cloud asset.</description></item>
            /// <item><description><b>BLUE_TEAM_SCAN</b>: Blue team scan.</description></item>
            /// <item><description><b>ALIYUN_OPENAPI</b>: Alibaba Cloud OpenAPI.</description></item>
            /// <item><description><b>BLUE_TEAM_CUSTOM_FEATURE</b>: Blue team custom feature.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>CLOUD_ASSET</para>
            /// </summary>
            [NameInMap("Source")]
            [Validation(Required=false)]
            public string Source { get; set; }

            /// <summary>
            /// <para>The ownership status of the asset. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>ASSIGNED</b>: Confirmed.</description></item>
            /// <item><description><b>UNCONFIRMED</b>: Unconfirmed.</description></item>
            /// <item><description><b>UNDER_INVESTIGATION</b>: Under investigation.</description></item>
            /// <item><description><b>IGNORED</b>: Ignored.</description></item>
            /// <item><description><b>NOT_OWNED</b>: Not owned.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>ASSIGNED</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The subdomain to which the website belongs.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="http://www.example.test">www.example.test</a></para>
            /// </summary>
            [NameInMap("SubDomain")]
            [Validation(Required=false)]
            public string SubDomain { get; set; }

            /// <summary>
            /// <para>The list of asset tags. The list returns only TagId.</para>
            /// </summary>
            [NameInMap("TagList")]
            [Validation(Required=false)]
            public List<ListDiscoveryAssetsResponseBodyDiscoveryAssetsTagList> TagList { get; set; }
            public class ListDiscoveryAssetsResponseBodyDiscoveryAssetsTagList : TeaModel {
                /// <summary>
                /// <para>The ID of the tag.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("TagId")]
                [Validation(Required=false)]
                public long? TagId { get; set; }

            }

            /// <summary>
            /// <para>The name of the website. This field is not returned in the current version.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example-site</para>
            /// </summary>
            [NameInMap("WebName")]
            [Validation(Required=false)]
            public string WebName { get; set; }

            /// <summary>
            /// <para>The URL of the website.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="https://www.example.test/one">https://www.example.test/one</a></para>
            /// </summary>
            [NameInMap("WebUrl")]
            [Validation(Required=false)]
            public string WebUrl { get; set; }

            /// <summary>
            /// <para>The version of the website. This field is not returned in the current version.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1.0</para>
            /// </summary>
            [NameInMap("WebVersion")]
            [Validation(Required=false)]
            public string WebVersion { get; set; }

        }

        /// <summary>
        /// <para>The pagination information.</para>
        /// </summary>
        [NameInMap("PageInfo")]
        [Validation(Required=false)]
        public ListDiscoveryAssetsResponseBodyPageInfo PageInfo { get; set; }
        public class ListDiscoveryAssetsResponseBodyPageInfo : TeaModel {
            /// <summary>
            /// <para>The number of entries on the current page.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("Count")]
            [Validation(Required=false)]
            public int? Count { get; set; }

            /// <summary>
            /// <para>The current page number.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("CurrentPage")]
            [Validation(Required=false)]
            public int? CurrentPage { get; set; }

            /// <summary>
            /// <para>The number of entries returned per page.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("PageSize")]
            [Validation(Required=false)]
            public int? PageSize { get; set; }

            /// <summary>
            /// <para>The total number of entries.</para>
            /// 
            /// <b>Example:</b>
            /// <para>100</para>
            /// </summary>
            [NameInMap("TotalCount")]
            [Validation(Required=false)]
            public int? TotalCount { get; set; }

        }

        /// <summary>
        /// <para>The ID of the request. It is a unique identifier generated by Alibaba Cloud for the request and can be used to troubleshoot and locate issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3B3F3A90-46A5-4023-A2D8-D68B14262F96</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
