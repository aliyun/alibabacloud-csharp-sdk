// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Alidns20150109.Models
{
    public class DescribeDnsCacheDomainsResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of domain names retrieved in this request.</para>
        /// </summary>
        [NameInMap("Domains")]
        [Validation(Required=false)]
        public List<DescribeDnsCacheDomainsResponseBodyDomains> Domains { get; set; }
        public class DescribeDnsCacheDomainsResponseBodyDomains : TeaModel {
            /// <summary>
            /// <para>The maximum time-to-live (TTL) of back-to-origin cached data. Valid values: 30 to 86400.</para>
            /// 
            /// <b>Example:</b>
            /// <para>86400</para>
            /// </summary>
            [NameInMap("CacheTtlMax")]
            [Validation(Required=false)]
            public int? CacheTtlMax { get; set; }

            /// <summary>
            /// <para>The minimum time-to-live (TTL) of back-to-origin cached data. Valid values: 30 to 86400.</para>
            /// 
            /// <b>Example:</b>
            /// <para>30</para>
            /// </summary>
            [NameInMap("CacheTtlMin")]
            [Validation(Required=false)]
            public int? CacheTtlMin { get; set; }

            /// <summary>
            /// <para>The time when the domain name was added. The time is displayed in UTC in the YYYY-MM-DDTHH:mmZ format.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2022-10-17T06:13Z</para>
            /// </summary>
            [NameInMap("CreateTime")]
            [Validation(Required=false)]
            public string CreateTime { get; set; }

            /// <summary>
            /// <para>The time when the domain name was added (timestamp).</para>
            /// 
            /// <b>Example:</b>
            /// <para>1660546144000</para>
            /// </summary>
            [NameInMap("CreateTimestamp")]
            [Validation(Required=false)]
            public long? CreateTimestamp { get; set; }

            /// <summary>
            /// <para>The ID of the authoritative proxy domain name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>00efd71a-770e-*****************</para>
            /// </summary>
            [NameInMap("DomainId")]
            [Validation(Required=false)]
            public string DomainId { get; set; }

            /// <summary>
            /// <para>The name of the authoritative proxy domain name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example.com</para>
            /// </summary>
            [NameInMap("DomainName")]
            [Validation(Required=false)]
            public string DomainName { get; set; }

            /// <summary>
            /// <para>The expiration time of the instance. The time is displayed in UTC in the YYYY-MM-DDTHH:mmZ format.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2022-12-02T16:00Z</para>
            /// </summary>
            [NameInMap("ExpireTime")]
            [Validation(Required=false)]
            public string ExpireTime { get; set; }

            /// <summary>
            /// <para>The expiration time of the instance (timestamp).</para>
            /// 
            /// <b>Example:</b>
            /// <para>1692374400000</para>
            /// </summary>
            [NameInMap("ExpireTimestamp")]
            [Validation(Required=false)]
            public long? ExpireTimestamp { get; set; }

            /// <summary>
            /// <para>The instance ID of the authoritative proxy domain name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>i-7***</para>
            /// </summary>
            [NameInMap("InstanceId")]
            [Validation(Required=false)]
            public string InstanceId { get; set; }

            /// <summary>
            /// <para>The remark.</para>
            /// 
            /// <b>Example:</b>
            /// <para>remark</para>
            /// </summary>
            [NameInMap("Remark")]
            [Validation(Required=false)]
            public string Remark { get; set; }

            /// <summary>
            /// <para>The list of origin DNS servers.</para>
            /// </summary>
            [NameInMap("SourceDnsServers")]
            [Validation(Required=false)]
            public List<DescribeDnsCacheDomainsResponseBodyDomainsSourceDnsServers> SourceDnsServers { get; set; }
            public class DescribeDnsCacheDomainsResponseBodyDomainsSourceDnsServers : TeaModel {
                /// <summary>
                /// <para>The domain name or IP address of the origin server.</para>
                /// 
                /// <b>Example:</b>
                /// <para>ns8.alidns.com</para>
                /// </summary>
                [NameInMap("Host")]
                [Validation(Required=false)]
                public string Host { get; set; }

                /// <summary>
                /// <para>The Server Port of the origin DNS server.</para>
                /// 
                /// <b>Example:</b>
                /// <para>53</para>
                /// </summary>
                [NameInMap("Port")]
                [Validation(Required=false)]
                public string Port { get; set; }

            }

            /// <summary>
            /// <para>Specifies whether the origin server supports EDNS. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>NOT_SUPPORT: Not supported.</description></item>
            /// <item><description>SUPPORT: Supported.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>SUPPORT</para>
            /// </summary>
            [NameInMap("SourceEdns")]
            [Validation(Required=false)]
            public string SourceEdns { get; set; }

            /// <summary>
            /// <para>The back-to-origin protocol. Valid values: TCP and UDP. Default value: UDP.</para>
            /// 
            /// <b>Example:</b>
            /// <para>UDP</para>
            /// </summary>
            [NameInMap("SourceProtocol")]
            [Validation(Required=false)]
            public string SourceProtocol { get; set; }

            /// <summary>
            /// <para>The last update time. The time is displayed in UTC in the YYYY-MM-DDTHH:mmZ format.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2023-05-22T03:40Z</para>
            /// </summary>
            [NameInMap("UpdateTime")]
            [Validation(Required=false)]
            public string UpdateTime { get; set; }

            /// <summary>
            /// <para>The last update time (timestamp).</para>
            /// 
            /// <b>Example:</b>
            /// <para>1671690491000</para>
            /// </summary>
            [NameInMap("UpdateTimestamp")]
            [Validation(Required=false)]
            public long? UpdateTimestamp { get; set; }

            /// <summary>
            /// <para>The version code of Alibaba Cloud DNS.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ultimate</para>
            /// </summary>
            [NameInMap("VersionCode")]
            [Validation(Required=false)]
            public string VersionCode { get; set; }

        }

        /// <summary>
        /// <para>The page number. Pages start from <b>1</b>. Default value: <b>1</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public long? PageNumber { get; set; }

        /// <summary>
        /// <para>The paging Settings for the number of entries per page during a paged query. Maximum value: 100. Default value: 20.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public long? PageSize { get; set; }

        /// <summary>
        /// <para>The unique request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>57121A9C-CDCF-541F-AD39-275D89099420</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of domain names.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public long? TotalCount { get; set; }

    }

}
