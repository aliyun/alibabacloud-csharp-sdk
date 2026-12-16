// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class DescribeAssetListResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of assets. Each item represents a host or cloud service asset record.</para>
        /// </summary>
        [NameInMap("AssetList")]
        [Validation(Required=false)]
        public List<DescribeAssetListResponseBodyAssetList> AssetList { get; set; }
        public class DescribeAssetListResponseBodyAssetList : TeaModel {
            /// <summary>
            /// <para>The encoding of the asset type, which is the machine_type encoding in character string format. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>0</b>: ECS cloud server</description></item>
            /// <item><description><b>1</b>: SLB load balancing</description></item>
            /// <item><description><b>2</b>: NAT gateway</description></item>
            /// <item><description><b>3</b>: ApsaraDB RDS instance</description></item>
            /// <item><description><b>4</b>: ApsaraDB for MongoDB instance</description></item>
            /// <item><description><b>5</b>: ApsaraDB for Redis instance</description></item>
            /// <item><description><b>6</b>: container image</description></item>
            /// <item><description><b>7</b>: container</description></item>
            /// <item><description><b>8</b>: ACK cluster</description></item>
            /// <item><description><b>9</b>: VPC</description></item>
            /// <item><description><b>11</b>: ActionTrail</description></item>
            /// <item><description><b>12</b>: Alibaba Cloud CDN</description></item>
            /// <item><description><b>13</b>: SSL Certificates Service</description></item>
            /// <item><description><b>14</b>: Apsara DevOps</description></item>
            /// <item><description><b>15</b>: RAM</description></item>
            /// <item><description><b>16</b>: Anti-DDoS</description></item>
            /// <item><description><b>17</b>: WAF</description></item>
            /// <item><description><b>18</b>: OSS</description></item>
            /// <item><description><b>19</b>: PolarDB</description></item>
            /// <item><description><b>20</b>: ApsaraDB RDS for PostgreSQL instance</description></item>
            /// <item><description><b>38</b>: ECI</description></item>
            /// <item><description><b>51</b>: RunD</description></item>
            /// <item><description><b>52</b>: RunC</description></item>
            /// <item><description><b>100</b>: PC</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("AssetType")]
            [Validation(Required=false)]
            public string AssetType { get; set; }

            /// <summary>
            /// <para>The status of the agent. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>online</b>: The agent is online and protected.</description></item>
            /// <item><description><b>offline</b>: The agent is offline and unprotected.</description></item>
            /// <item><description><b>pause</b>: Protection is paused.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>online</para>
            /// </summary>
            [NameInMap("ClientStatus")]
            [Validation(Required=false)]
            public string ClientStatus { get; set; }

            /// <summary>
            /// <para>The name of the instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>yztest-l***</para>
            /// </summary>
            [NameInMap("InstanceName")]
            [Validation(Required=false)]
            public string InstanceName { get; set; }

            /// <summary>
            /// <para>The public IP address of the instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1.2.XX.XX</para>
            /// </summary>
            [NameInMap("InternetIp")]
            [Validation(Required=false)]
            public string InternetIp { get; set; }

            /// <summary>
            /// <para>The private IP address of the instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>192.168.XX.XX</para>
            /// </summary>
            [NameInMap("IntranetIp")]
            [Validation(Required=false)]
            public string IntranetIp { get; set; }

            /// <summary>
            /// <para>The IP address of the asset. The IP address can be a public or private IP address based on the IP address type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1.2.XX.XX</para>
            /// </summary>
            [NameInMap("Ip")]
            [Validation(Required=false)]
            public string Ip { get; set; }

            /// <summary>
            /// <para>The type of the operating system. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>linux</b></description></item>
            /// <item><description><b>windows</b></description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>linux</para>
            /// </summary>
            [NameInMap("Os")]
            [Validation(Required=false)]
            public string Os { get; set; }

            /// <summary>
            /// <para>The ID of the region to which the instance belongs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-hangzhou</para>
            /// </summary>
            [NameInMap("Region")]
            [Validation(Required=false)]
            public string Region { get; set; }

            /// <summary>
            /// <para>The name of the region. The name is rendered in the language specified by the Lang parameter.</para>
            /// 
            /// <b>Example:</b>
            /// <para>China (Hangzhou)</para>
            /// </summary>
            [NameInMap("RegionName")]
            [Validation(Required=false)]
            public string RegionName { get; set; }

            /// <summary>
            /// <para>The UUID of the asset, which is the UUID of the agent on the server.</para>
            /// 
            /// <b>Example:</b>
            /// <para>c9107c04-942f-40c1-981a-f1c1***</para>
            /// </summary>
            [NameInMap("Uuid")]
            [Validation(Required=false)]
            public string Uuid { get; set; }

        }

        /// <summary>
        /// <para>The page number of the current page. Pages start from 1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("CurrentPage")]
        [Validation(Required=false)]
        public int? CurrentPage { get; set; }

        /// <summary>
        /// <para>The number of entries returned per page. Default value: 10.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The ID of the request. The ID is a unique identifier generated by Alibaba Cloud for the request and can be used to troubleshoot issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>32A73759-4C0F-4801-BE98-901223ACEE9A</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of assets that meet the filter conditions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>50</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public int? TotalCount { get; set; }

    }

}
