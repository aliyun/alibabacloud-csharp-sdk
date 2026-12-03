// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ESA20240910.Models
{
    public class CreateRecordShrinkRequest : TeaModel {
        /// <summary>
        /// <para>The origin server authentication information for a CNAME record.</para>
        /// </summary>
        [NameInMap("AuthConf")]
        [Validation(Required=false)]
        public string AuthConfShrink { get; set; }

        /// <summary>
        /// <para>The business scenario used to tag the DNS record. This parameter is required when proxy acceleration is enabled for the DNS record, which means the Proxied parameter is set to true. This parameter is not required when proxy acceleration is disabled, which means the Proxied parameter is set to false. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>image_video</b>: video and image</description></item>
        /// <item><description><b>api</b>: API</description></item>
        /// <item><description><b>web</b>: web page</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>web</para>
        /// </summary>
        [NameInMap("BizName")]
        [Validation(Required=false)]
        public string BizName { get; set; }

        /// <summary>
        /// <para>The description of the record. The description can be up to 100 characters in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para>This is a remark.</para>
        /// </summary>
        [NameInMap("Comment")]
        [Validation(Required=false)]
        public string Comment { get; set; }

        /// <summary>
        /// <para>The DNS information of the record. The required content for this field varies based on the record type. For more information, see 
        /// &lt;props=&quot;china&quot;&gt;<a href="https://help.aliyun.com/document_detail/2708761.html">Documentation</a>&lt;props=&quot;intl&quot;&gt;<a href="https://www.alibabacloud.com/help/doc-detail/2708761.html">Documentation</a>.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{
        ///     &quot;value&quot;:&quot;2.2.2.2&quot;
        /// }</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public string DataShrink { get; set; }

        /// <summary>
        /// <para>The back-to-origin host policy. This policy takes effect when the record type is CNAME. Settings for the host header included in back-to-origin requests. There are two patterns:</para>
        /// <list type="bullet">
        /// <item><description><b>follow_hostname</b>: follows the host header of the request.</description></item>
        /// <item><description><b>follow_origin_domain</b>: follows the Origin Domain Name.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>follow_origin_domain</para>
        /// </summary>
        [NameInMap("HostPolicy")]
        [Validation(Required=false)]
        public string HostPolicy { get; set; }

        /// <summary>
        /// <para>The HTTP port. By default, port 80 is supported.</para>
        /// 
        /// <b>Example:</b>
        /// <para>80,2052,2082,2086,2095,8080,8880</para>
        /// </summary>
        [NameInMap("HttpPorts")]
        [Validation(Required=false)]
        public string HttpPorts { get; set; }

        /// <summary>
        /// <para>The HTTPS port. By default, port 443 is supported.</para>
        /// 
        /// <b>Example:</b>
        /// <para>443,2053,2083,2087,2096,8443</para>
        /// </summary>
        [NameInMap("HttpsPorts")]
        [Validation(Required=false)]
        public string HttpsPorts { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable proxy acceleration for the record. You can enable proxy acceleration only for CNAME, A, or AAAA records. This means the Type parameter must be set to CNAME, A, or AAAA. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: Enables proxy acceleration.</description></item>
        /// <item><description><b>false</b>: Disables proxy acceleration.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Proxied")]
        [Validation(Required=false)]
        public bool? Proxied { get; set; }

        /// <summary>
        /// <para>The name of the record.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="http://www.example.com">www.example.com</a></para>
        /// </summary>
        [NameInMap("RecordName")]
        [Validation(Required=false)]
        public string RecordName { get; set; }

        /// <summary>
        /// <para>The site ID. You can obtain the site ID by calling the <a href="https://help.aliyun.com/document_detail/2850189.html">ListSites</a> operation.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1234567890123</para>
        /// </summary>
        [NameInMap("SiteId")]
        [Validation(Required=false)]
        public long? SiteId { get; set; }

        /// <summary>
        /// <para>The origin server type for a CNAME record. This parameter is required when you add a CNAME record, which means the Type parameter is set to CNAME. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>OSS</b>: OSS origin server</description></item>
        /// <item><description><b>S3</b>: S3 origin server</description></item>
        /// <item><description><b>LB</b>: load balancing origin server</description></item>
        /// <item><description><b>OP</b>: source IPAM pool origin server</description></item>
        /// <item><description><b>Domain</b>: regular domain name origin server</description></item>
        /// <item><description><b>tunnel_route</b>: tunnel routing origin server. In this case, the Type parameter must be set to CNAME, the Proxied parameter must be set to true, and you must specify an existing tunnel routing by using the Data.TunnelRouteId parameter.</description></item>
        /// </list>
        /// <para>If this parameter is not specified or is left empty, the default value is Domain, which indicates a regular domain name origin server.</para>
        /// 
        /// <b>Example:</b>
        /// <para>OSS</para>
        /// </summary>
        [NameInMap("SourceType")]
        [Validation(Required=false)]
        public string SourceType { get; set; }

        /// <summary>
        /// <para>The time-to-live (TTL) of the record, in seconds. A value of 1 indicates that the TTL is automatic.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30</para>
        /// </summary>
        [NameInMap("Ttl")]
        [Validation(Required=false)]
        public int? Ttl { get; set; }

        /// <summary>
        /// <para>The DNS record type, such as <b>A/AAAA</b>, <b>CNAME</b>, or <b>TXT</b>.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>A/AAAA</para>
        /// </summary>
        [NameInMap("Type")]
        [Validation(Required=false)]
        public string Type { get; set; }

    }

}
