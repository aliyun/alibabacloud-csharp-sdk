// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class ListAttackSurfacePathEventRequest : TeaModel {
        /// <summary>
        /// <para>The region ID of the asset. This parameter is actually required. If it is left empty, an invalid parameter error is returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("AssetRegionId")]
        [Validation(Required=false)]
        public string AssetRegionId { get; set; }

        /// <summary>
        /// <para>The subtype encoding of the cloud service asset, which is interpreted together with AssetType. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>When AssetType is <b>0</b> (ECS): <b>100</b>.</description></item>
        /// <item><description>When AssetType is <b>1</b> (load balancing): <b>0</b> for CLB, <b>1</b> for ALB, and <b>3</b> for NLB.</description></item>
        /// <item><description>When AssetType is <b>9</b> (VPC): <b>0</b> for NAT and <b>1</b> for EIP.
        /// This parameter is required.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>100</para>
        /// </summary>
        [NameInMap("AssetSubType")]
        [Validation(Required=false)]
        public int? AssetSubType { get; set; }

        /// <summary>
        /// <para>The asset type encoding of the cloud service asset in the cloud asset platform encoding system. This parameter forms a triplet with Vendor and AssetSubType to locate the asset type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>0</b>: ECS.</description></item>
        /// <item><description><b>1</b>: load balancing (CLB/ALB/NLB).</description></item>
        /// <item><description><b>3</b>: ApsaraDB RDS.</description></item>
        /// <item><description><b>4</b>: ApsaraDB for MongoDB.</description></item>
        /// <item><description><b>5</b>: ApsaraDB for Redis.</description></item>
        /// <item><description><b>9</b>: VPC (NAT/EIP).</description></item>
        /// <item><description><b>12</b>: Alibaba Cloud CDN.</description></item>
        /// <item><description><b>13</b>: Certificate.</description></item>
        /// <item><description><b>17</b>: WAF.</description></item>
        /// <item><description><b>18</b>: OSS.</description></item>
        /// <item><description><b>30</b>: API Gateway.</description></item>
        /// <item><description><b>38</b>: ECI.</description></item>
        /// <item><description><b>40</b>: Function Compute.</description></item>
        /// <item><description><b>50</b>: Domain name.</description></item>
        /// <item><description><b>53</b>: PAI.</description></item>
        /// <item><description><b>71</b>: ApsaraDB for Memcache.
        /// This parameter is required and used together with Vendor, AssetSubType, region, and instance ID to locate the destination asset.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("AssetType")]
        [Validation(Required=false)]
        public int? AssetType { get; set; }

        /// <summary>
        /// <para>The advanced filter conditions in JSON string format. The structure is {&quot;combinator&quot;:&quot;AND or OR&quot;,&quot;rules&quot;:[{&quot;name&quot;:&quot;filter key&quot;,&quot;operator&quot;:&quot;operator&quot;,&quot;value&quot;:&quot;filter value&quot;}]}. The rules can be nested. Supported filter keys:</para>
        /// <list type="bullet">
        /// <item><description><b>pathName</b>: Fuzzy match by path name description.</description></item>
        /// <item><description><b>pathVerifyStatus</b>: The path verification status. If the operator is <b>NE</b>, it means not equal to; otherwise, it means equal to. Valid values: <b>NOT_TRIGGERED</b> (verification not triggered), <b>PROCESSING</b> (verifying), <b>COMPLETED</b> (completed), <b>FAILED</b> (failed), and <b>TIMEOUT</b> (timed out).</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;combinator&quot;:&quot;AND&quot;,&quot;rules&quot;:[{&quot;name&quot;:&quot;pathVerifyStatus&quot;,&quot;operator&quot;:&quot;NE&quot;,&quot;value&quot;:&quot;NOT_TRIGGERED&quot;}]}</para>
        /// </summary>
        [NameInMap("Criteria")]
        [Validation(Required=false)]
        public string Criteria { get; set; }

        /// <summary>
        /// <para>The page number of the returned page. Default value: 1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("CurrentPage")]
        [Validation(Required=false)]
        public int? CurrentPage { get; set; }

        /// <summary>
        /// <para>The instance ID of the destination asset. This parameter is actually required. If it is left empty, an invalid parameter error is returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>i-bp1g6wxdwps7s9dz****</para>
        /// </summary>
        [NameInMap("InstanceId")]
        [Validation(Required=false)]
        public string InstanceId { get; set; }

        /// <summary>
        /// <para>The rendering language for the path name and path type descriptions. Default value: <b>zh</b>. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>zh</b>: Chinese.</description></item>
        /// <item><description><b>en</b>: English.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>zh</para>
        /// </summary>
        [NameInMap("Lang")]
        [Validation(Required=false)]
        public string Lang { get; set; }

        /// <summary>
        /// <para>The maximum number of entries to return on each page during paging in a paged query. Default value: <b>10</b>. Maximum value: 200.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The vendor code of the cloud service asset. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>0</b>: Alibaba Cloud.</description></item>
        /// <item><description><b>3</b>: Tencent Cloud.</description></item>
        /// <item><description><b>4</b>: Huawei Cloud.</description></item>
        /// <item><description><b>5</b>: Azure.</description></item>
        /// <item><description><b>7</b>: AWS.</description></item>
        /// <item><description><b>14</b>: Volcengine.</description></item>
        /// <item><description><b>16</b>: GCP.
        /// This parameter is required and used to locate the destination asset of the path.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("Vendor")]
        [Validation(Required=false)]
        public int? Vendor { get; set; }

    }

}
