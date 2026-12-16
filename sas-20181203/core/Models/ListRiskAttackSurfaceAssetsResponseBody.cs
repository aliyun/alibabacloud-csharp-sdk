// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class ListRiskAttackSurfaceAssetsResponseBody : TeaModel {
        /// <summary>
        /// <para>The pagination information.</para>
        /// </summary>
        [NameInMap("PageInfo")]
        [Validation(Required=false)]
        public ListRiskAttackSurfaceAssetsResponseBodyPageInfo PageInfo { get; set; }
        public class ListRiskAttackSurfaceAssetsResponseBodyPageInfo : TeaModel {
            /// <summary>
            /// <para>The number of entries returned on the current page in a paged query.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("Count")]
            [Validation(Required=false)]
            public int? Count { get; set; }

            /// <summary>
            /// <para>The current page number returned in a paged query.</para>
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
            /// <para>The total number of risky assets that meet the filter conditions.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("TotalCount")]
            [Validation(Required=false)]
            public int? TotalCount { get; set; }

        }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3956048F-9D73-5EDB-834B-4827BB48****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The list of risky assets. Each item represents an attack surface risk record where the cloud asset serves as the endpoint.</para>
        /// </summary>
        [NameInMap("RiskAssets")]
        [Validation(Required=false)]
        public List<ListRiskAttackSurfaceAssetsResponseBodyRiskAssets> RiskAssets { get; set; }
        public class ListRiskAttackSurfaceAssetsResponseBodyRiskAssets : TeaModel {
            /// <summary>
            /// <para>The asset subtype code of the cloud service asset. This parameter is interpreted together with AssetType. Known valid values:</para>
            /// <list type="bullet">
            /// <item><description>When AssetType is 0 (ECS): <b>100</b>.</description></item>
            /// <item><description>When AssetType is 1 (Load balancing): <b>0</b> indicates CLB, <b>1</b> indicates ALB, and <b>3</b> indicates NLB.</description></item>
            /// <item><description>When AssetType is 9 (VPC): <b>0</b> indicates NAT gateway, and <b>1</b> indicates EIP.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>100</para>
            /// </summary>
            [NameInMap("AssetSubType")]
            [Validation(Required=false)]
            public int? AssetSubType { get; set; }

            /// <summary>
            /// <para>The asset type code of the cloud service asset in the cloud asset platform coding system. This parameter, together with Vendor and AssetSubType, forms a triplet to locate the asset type. Known valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>0</b>: ECS.</description></item>
            /// <item><description><b>1</b>: Load balancing (CLB, ALB, or NLB).</description></item>
            /// <item><description><b>3</b>: ApsaraDB RDS.</description></item>
            /// <item><description><b>4</b>: ApsaraDB for MongoDB.</description></item>
            /// <item><description><b>5</b>: ApsaraDB for Redis.</description></item>
            /// <item><description><b>9</b>: VPC (NAT gateway or EIP).</description></item>
            /// <item><description><b>12</b>: CDN.</description></item>
            /// <item><description><b>13</b>: Certificate.</description></item>
            /// <item><description><b>17</b>: WAF.</description></item>
            /// <item><description><b>18</b>: OSS.</description></item>
            /// <item><description><b>30</b>: API Gateway.</description></item>
            /// <item><description><b>38</b>: ECI.</description></item>
            /// <item><description><b>40</b>: Function Compute.</description></item>
            /// <item><description><b>50</b>: Domain name.</description></item>
            /// <item><description><b>53</b>: PAI.</description></item>
            /// <item><description><b>71</b>: ApsaraDB for Memcache.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("AssetType")]
            [Validation(Required=false)]
            public int? AssetType { get; set; }

            /// <summary>
            /// <para>The ID of the risky asset record. This ID can be used as the value for the id filter key in Criteria.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1024</para>
            /// </summary>
            [NameInMap("Id")]
            [Validation(Required=false)]
            public long? Id { get; set; }

            /// <summary>
            /// <para>The instance ID of the cloud service asset.</para>
            /// 
            /// <b>Example:</b>
            /// <para>i-bp1g6wxdwps7s9dz****</para>
            /// </summary>
            [NameInMap("InstanceId")]
            [Validation(Required=false)]
            public string InstanceId { get; set; }

            /// <summary>
            /// <para>The instance name. For ECS assets, the value is the machine name from the basic asset information in Security Center. For non-ECS assets, the value is the instance name from the cloud asset details. If the instance name cannot be obtained, the instance ID is used.</para>
            /// 
            /// <b>Example:</b>
            /// <para>abc_centos7.2_005</para>
            /// </summary>
            [NameInMap("InstanceName")]
            [Validation(Required=false)]
            public string InstanceName { get; set; }

            /// <summary>
            /// <para>The public IP address of the server. This field is returned only for ECS assets. For non-ECS assets, this field is empty.</para>
            /// 
            /// <b>Example:</b>
            /// <para>116.12.XX.XX</para>
            /// </summary>
            [NameInMap("InternetIp")]
            [Validation(Required=false)]
            public string InternetIp { get; set; }

            /// <summary>
            /// <para>The private IP address of the server. This field is returned only for ECS assets. For non-ECS assets, this field is empty.</para>
            /// 
            /// <b>Example:</b>
            /// <para>192.168.XX.XX</para>
            /// </summary>
            [NameInMap("IntranetIp")]
            [Validation(Required=false)]
            public string IntranetIp { get; set; }

            /// <summary>
            /// <para>The number of reachable attack paths that end at this asset. If the value is empty, 0 is returned.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("PathCnt")]
            [Validation(Required=false)]
            public int? PathCnt { get; set; }

            /// <summary>
            /// <para>The statistics of risk levels for attack paths that end at this asset. The paths are counted in tiers based on path scores and thresholds.</para>
            /// </summary>
            [NameInMap("PathStatistics")]
            [Validation(Required=false)]
            public ListRiskAttackSurfaceAssetsResponseBodyRiskAssetsPathStatistics PathStatistics { get; set; }
            public class ListRiskAttackSurfaceAssetsResponseBodyRiskAssetsPathStatistics : TeaModel {
                /// <summary>
                /// <para>The number of high-risk paths. A path is considered high-risk if its score is not lower than the high-risk threshold. The default threshold is 80 and can be configured on the server.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("HighCnt")]
                [Validation(Required=false)]
                public int? HighCnt { get; set; }

                /// <summary>
                /// <para>The number of low-risk paths. A path is considered low-risk if its score is lower than the medium-risk threshold. The default threshold is 50 and can be configured on the server.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("LowCnt")]
                [Validation(Required=false)]
                public int? LowCnt { get; set; }

                /// <summary>
                /// <para>The number of medium-risk paths. A path is considered medium-risk if its score is not lower than the medium-risk threshold (default: 50) and lower than the high-risk threshold (default: 80). The thresholds can be configured on the server.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("MediumCnt")]
                [Validation(Required=false)]
                public int? MediumCnt { get; set; }

            }

            /// <summary>
            /// <para>The region ID of the asset.</para>
            /// <remarks>
            /// <para>For the mappings between region IDs and region names, see <a href="https://help.aliyun.com/document_detail/40654.html">Regions and zones</a>.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>cn-hangzhou</para>
            /// </summary>
            [NameInMap("RegionId")]
            [Validation(Required=false)]
            public string RegionId { get; set; }

            /// <summary>
            /// <para>The list of asset risk tags.</para>
            /// </summary>
            [NameInMap("Tags")]
            [Validation(Required=false)]
            public List<string> Tags { get; set; }

            /// <summary>
            /// <para>The UUID of the asset. For ECS assets, the value is the UUID of the Security Center agent on the server. For non-ECS assets, the value is the cloud service instance ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>dd803d9e-a337-4add-9c5b-7d503e08****</para>
            /// </summary>
            [NameInMap("Uuid")]
            [Validation(Required=false)]
            public string Uuid { get; set; }

            /// <summary>
            /// <para>The vendor code of the cloud service asset. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>0</b>: Alibaba Cloud.</description></item>
            /// <item><description><b>3</b>: Tencent Cloud.</description></item>
            /// <item><description><b>4</b>: Huawei Cloud.</description></item>
            /// <item><description><b>5</b>: Azure.</description></item>
            /// <item><description><b>7</b>: AWS.</description></item>
            /// <item><description><b>14</b>: Volcengine.</description></item>
            /// <item><description><b>16</b>: GCP.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("Vendor")]
            [Validation(Required=false)]
            public int? Vendor { get; set; }

        }

    }

}
