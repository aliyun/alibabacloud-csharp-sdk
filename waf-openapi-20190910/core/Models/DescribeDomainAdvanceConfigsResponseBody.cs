// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Waf_openapi20190910.Models
{
    public class DescribeDomainAdvanceConfigsResponseBody : TeaModel {
        /// <summary>
        /// <para>The detailed configuration information of the domain names.</para>
        /// </summary>
        [NameInMap("DomainConfigs")]
        [Validation(Required=false)]
        public List<DescribeDomainAdvanceConfigsResponseBodyDomainConfigs> DomainConfigs { get; set; }
        public class DescribeDomainAdvanceConfigsResponseBodyDomainConfigs : TeaModel {
            /// <summary>
            /// <para>The domain name.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="http://www.aliyundoc.com">www.aliyundoc.com</a></para>
            /// </summary>
            [NameInMap("Domain")]
            [Validation(Required=false)]
            public string Domain { get; set; }

            /// <summary>
            /// <para>The domain configuration.</para>
            /// </summary>
            [NameInMap("Profile")]
            [Validation(Required=false)]
            public DescribeDomainAdvanceConfigsResponseBodyDomainConfigsProfile Profile { get; set; }
            public class DescribeDomainAdvanceConfigsResponseBodyDomainConfigsProfile : TeaModel {
                /// <summary>
                /// <para>The certificate status, which indicates the HTTPS protocol status. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><para><b>0</b>: abnormal, such as no certificate uploaded or the uploaded certificate is invalid</para>
                /// </description></item>
                /// <item><description><para><b>1</b>: normal, which indicates that a valid certificate is uploaded</para>
                /// </description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("CertStatus")]
                [Validation(Required=false)]
                public int? CertStatus { get; set; }

                /// <summary>
                /// <para>The cluster type of the WAF instance. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><para><b>0</b> (default): physical cluster</para>
                /// </description></item>
                /// <item><description><para><b>1</b>: virtual cluster, which refers to a WAF exclusive cluster</para>
                /// </description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("ClusterType")]
                [Validation(Required=false)]
                public int? ClusterType { get; set; }

                /// <summary>
                /// <para>The CNAME address assigned by the WAF instance for the domain name configuration.</para>
                /// 
                /// <b>Example:</b>
                /// <para><b><b>dsbpkt75zeiok5mta2j5l7hggcrm.</b></b>.com</para>
                /// </summary>
                [NameInMap("Cname")]
                [Validation(Required=false)]
                public string Cname { get; set; }

                /// <summary>
                /// <para>Specifies whether an exclusive IP address is used. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><para><b>0</b>: no</para>
                /// </description></item>
                /// <item><description><para><b>1</b>: yes</para>
                /// </description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("ExclusiveVipStatus")]
                [Validation(Required=false)]
                public int? ExclusiveVipStatus { get; set; }

                /// <summary>
                /// <para>Specifies whether intelligent load balancing is enabled. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><para><b>off</b>: no</para>
                /// </description></item>
                /// <item><description><para><b>on</b>: yes</para>
                /// </description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>on</para>
                /// </summary>
                [NameInMap("GSLBStatus")]
                [Validation(Required=false)]
                public string GSLBStatus { get; set; }

                /// <summary>
                /// <para>The list of HTTP 2.0 ports.</para>
                /// </summary>
                [NameInMap("Http2Port")]
                [Validation(Required=false)]
                public List<int?> Http2Port { get; set; }

                /// <summary>
                /// <para>The list of HTTP ports.</para>
                /// </summary>
                [NameInMap("HttpPort")]
                [Validation(Required=false)]
                public List<int?> HttpPort { get; set; }

                /// <summary>
                /// <para>The list of HTTPS ports.</para>
                /// </summary>
                [NameInMap("HttpsPort")]
                [Validation(Required=false)]
                public List<int?> HttpsPort { get; set; }

                /// <summary>
                /// <para>Specifies whether IPv6 security protection is started. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><para><b>0</b>: shutdown</para>
                /// </description></item>
                /// <item><description><para><b>1</b>: started</para>
                /// </description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("Ipv6Status")]
                [Validation(Required=false)]
                public int? Ipv6Status { get; set; }

                /// <summary>
                /// <para>The type of the CNAME parse record. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><para><b>-1</b>: points to the origin server</para>
                /// </description></item>
                /// <item><description><para><b>0</b>: points to the IP address of the WAF instance</para>
                /// </description></item>
                /// <item><description><para><b>1</b>: points to the virtual cluster IP address of WAF</para>
                /// </description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("ResolvedType")]
                [Validation(Required=false)]
                public int? ResolvedType { get; set; }

                /// <summary>
                /// <para>The list of origin server addresses.</para>
                /// 
                /// <b>Example:</b>
                /// <para>[&quot;39.XX.XX.197&quot;]</para>
                /// </summary>
                [NameInMap("Rs")]
                [Validation(Required=false)]
                public List<string> Rs { get; set; }

                /// <summary>
                /// <para>The service status of the IP address of the WAF instance or the virtual cluster IP address of WAF that is currently in use. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><para><b>0</b>: normal</para>
                /// </description></item>
                /// <item><description><para><b>1</b>: scrubs traffic</para>
                /// </description></item>
                /// <item><description><para><b>2</b>: blackhole filtering status</para>
                /// </description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("VipServiceStatus")]
                [Validation(Required=false)]
                public int? VipServiceStatus { get; set; }

            }

        }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>D7861F61-5B61-46CE-A47C-6B19160D5EB0</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
