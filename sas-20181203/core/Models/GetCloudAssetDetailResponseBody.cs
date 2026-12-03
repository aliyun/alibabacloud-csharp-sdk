// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class GetCloudAssetDetailResponseBody : TeaModel {
        /// <summary>
        /// <para>The number of instances in the queried cloud asset list.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("Count")]
        [Validation(Required=false)]
        public int? Count { get; set; }

        /// <summary>
        /// <para>The list of detailed cloud asset information.</para>
        /// </summary>
        [NameInMap("Instances")]
        [Validation(Required=false)]
        public List<GetCloudAssetDetailResponseBodyInstances> Instances { get; set; }
        public class GetCloudAssetDetailResponseBodyInstances : TeaModel {
            /// <summary>
            /// <para>Specifies whether the cloud asset has security alerts. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>YES</b>: Security alerts exist.</description></item>
            /// <item><description><b>NO</b>: No security alerts exist.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>NO</para>
            /// </summary>
            [NameInMap("AlarmStatus")]
            [Validation(Required=false)]
            public string AlarmStatus { get; set; }

            /// <summary>
            /// <para>The subtype of the cloud service.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("AssetSubType")]
            [Validation(Required=false)]
            public int? AssetSubType { get; set; }

            /// <summary>
            /// <para>The name of the cloud asset subtype.</para>
            /// 
            /// <b>Example:</b>
            /// <para>INSTANCE</para>
            /// </summary>
            [NameInMap("AssetSubTypeName")]
            [Validation(Required=false)]
            public string AssetSubTypeName { get; set; }

            /// <summary>
            /// <para>The type of the cloud asset. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>0</b>: Elastic Compute Service (ECS) server.</description></item>
            /// <item><description><b>1</b>: Server Load Balancer (SLB).</description></item>
            /// <item><description><b>3</b>: ApsaraDB RDS.</description></item>
            /// <item><description><b>4</b>: ApsaraDB for MongoDB.</description></item>
            /// <item><description><b>5</b>: Tair (Redis® OSS-Compatible).</description></item>
            /// <item><description><b>6</b>: Container Registry.</description></item>
            /// <item><description><b>8</b>: Container Service for Kubernetes.</description></item>
            /// <item><description><b>9</b>: Virtual Private Cloud (VPC).</description></item>
            /// <item><description><b>11</b>: ActionTrail.</description></item>
            /// <item><description><b>12</b>: Content Delivery Network (CDN).</description></item>
            /// <item><description><b>13</b>: Certificate Management Service.</description></item>
            /// <item><description><b>14</b>: Yunxiao.</description></item>
            /// <item><description><b>15</b>: Resource Access Management (RAM).</description></item>
            /// <item><description><b>16</b>: Anti-DDoS.</description></item>
            /// <item><description><b>17</b>: Web Application Firewall (WAF).</description></item>
            /// <item><description><b>18</b>: Object Storage Service (OSS).</description></item>
            /// <item><description><b>19</b>: PolarDB.</description></item>
            /// <item><description><b>20</b>: ApsaraDB RDS for PostgreSQL.</description></item>
            /// <item><description><b>21</b>: Microservices Engine.</description></item>
            /// <item><description><b>22</b>: Apsara File Storage NAS.</description></item>
            /// <item><description><b>23</b>: Data Security Center.</description></item>
            /// <item><description><b>24</b>: Elastic IP Address (EIP).</description></item>
            /// <item><description><b>25</b>: IDaaS EIAM.</description></item>
            /// <item><description><b>26</b>: PolarDB-X.</description></item>
            /// <item><description><b>27</b>: Elasticsearch.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>3</para>
            /// </summary>
            [NameInMap("AssetType")]
            [Validation(Required=false)]
            public int? AssetType { get; set; }

            /// <summary>
            /// <para>The name of the cloud asset type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>RDS</para>
            /// </summary>
            [NameInMap("AssetTypeName")]
            [Validation(Required=false)]
            public string AssetTypeName { get; set; }

            /// <summary>
            /// <para>The time when the cloud asset instance was created. The value is a timestamp.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1607365213000</para>
            /// </summary>
            [NameInMap("CreatedTime")]
            [Validation(Required=false)]
            public long? CreatedTime { get; set; }

            /// <summary>
            /// <para>The details page URL of the cloud asset.</para>
            /// </summary>
            [NameInMap("DetailLink")]
            [Validation(Required=false)]
            public string DetailLink { get; set; }

            /// <summary>
            /// <para>The instance ID of the cloud asset.</para>
            /// 
            /// <b>Example:</b>
            /// <para>rm-uf6t6u05n6g48****</para>
            /// </summary>
            [NameInMap("InstanceId")]
            [Validation(Required=false)]
            public string InstanceId { get; set; }

            /// <summary>
            /// <para>The instance name of the cloud asset.</para>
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
            /// <para>The detailed asset information.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;owner&quot;:{&quot;displayName&quot;:&quot;123&quot;,&quot;id&quot;:&quot;123&quot;},&quot;intranetEndpoint&quot;:&quot;oss-cn-shanghai-internal.aliyuncs.com&quot;,&quot;extranetEndpoint&quot;:&quot;oss-cn-shanghai.aliyuncs.com&quot;,&quot;storageClass&quot;:&quot;Standard&quot;,&quot;name&quot;:&quot;test&quot;,&quot;location&quot;:&quot;oss-cn-shanghai&quot;,&quot;creationDate&quot;:1629882579000,&quot;region&quot;:&quot;cn-shanghai&quot;}</para>
            /// </summary>
            [NameInMap("OriginalAssetInfo")]
            [Validation(Required=false)]
            public string OriginalAssetInfo { get; set; }

            /// <summary>
            /// <para>The region where the cloud asset resides.</para>
            /// <remarks>
            /// <para>For the mappings between region IDs and region names, see <a href="https://help.aliyun.com/document_detail/40654.html">Regions and zones</a>.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>cn-hanghzou</para>
            /// </summary>
            [NameInMap("RegionId")]
            [Validation(Required=false)]
            public string RegionId { get; set; }

            /// <summary>
            /// <para>Specifies whether the cloud asset has security risks. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>YES</b>: Security risks exist.</description></item>
            /// <item><description><b>NO</b>: No security risks exist.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>NO</para>
            /// </summary>
            [NameInMap("RiskStatus")]
            [Validation(Required=false)]
            public string RiskStatus { get; set; }

            /// <summary>
            /// <para>The security information of the cloud asset.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;seriousNum&quot;:0,&quot;appNum&quot;:0,&quot;baselineMedium&quot;:0,&quot;remindNum&quot;:0,&quot;imageVulNntf&quot;:0,&quot;cveNum&quot;:0,&quot;vul&quot;:0,&quot;uuid&quot;:&quot;rm-uf6t6u05n6g485o70&quot;,&quot;emgNum&quot;:0,&quot;weakPWNum&quot;:0,&quot;imageMaliciousFileRemind&quot;:0,&quot;imageBaselineMedium&quot;:0,&quot;laterVulCount&quot;:0,&quot;cmsNum&quot;:0,&quot;imageMaliciousFileSerious&quot;:0,&quot;agentlessMalicious&quot;:0,&quot;suspNum&quot;:0,&quot;imageBaselineHigh&quot;:0,&quot;asapVulCount&quot;:0,&quot;imageVulLater&quot;:0,&quot;agentlessAll&quot;:0,&quot;sysNum&quot;:0,&quot;containerLater&quot;:0,&quot;containerSuspicious&quot;:0,&quot;imageBaselineNum&quot;:0,&quot;newSuspicious&quot;:0,&quot;nntfVulCount&quot;:0,&quot;scaNum&quot;:0,&quot;containerNntf&quot;:0,&quot;health&quot;:0,&quot;trojan&quot;:0,&quot;suspicious&quot;:0,&quot;imageMaliciousFileSuspicious&quot;:0,&quot;containerRemind&quot;:0,&quot;baselineLow&quot;:0,&quot;imageVulAsap&quot;:0,&quot;imageBaselineLow&quot;:0,&quot;containerAsap&quot;:0,&quot;agentlessBaseline&quot;:0,&quot;agentlessVulSca&quot;:0,&quot;agentlessVulCve&quot;:0,&quot;containerSerious&quot;:0,&quot;baselineHigh&quot;:0,&quot;account&quot;:0,&quot;baselineNum&quot;:6}</para>
            /// </summary>
            [NameInMap("SecurityInfo")]
            [Validation(Required=false)]
            public string SecurityInfo { get; set; }

            /// <summary>
            /// <para>The vendor of the cloud asset. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>0</b>: Alibaba Cloud asset.</description></item>
            /// <item><description><b>1</b>: Non-Alibaba Cloud asset.</description></item>
            /// <item><description><b>2</b>: IDC asset.</description></item>
            /// <item><description><b>3</b>, <b>4</b>, <b>5</b>, and <b>7</b>: Other cloud asset.</description></item>
            /// <item><description><b>8</b>: Simple Application Server.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("Vendor")]
            [Validation(Required=false)]
            public int? Vendor { get; set; }

            /// <summary>
            /// <para>The account ID of the multi-cloud instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>123</para>
            /// </summary>
            [NameInMap("VendorUid")]
            [Validation(Required=false)]
            public string VendorUid { get; set; }

            /// <summary>
            /// <para>The account name of the multi-cloud instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test</para>
            /// </summary>
            [NameInMap("VendorUserName")]
            [Validation(Required=false)]
            public string VendorUserName { get; set; }

        }

        /// <summary>
        /// <para>The ID of the request. It is a unique identifier generated by Alibaba Cloud for the request and can be used for troubleshooting.</para>
        /// 
        /// <b>Example:</b>
        /// <para>CB45CAED-31C3-517A-8619-10F632D3****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
