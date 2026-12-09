// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Hdr20170925.Models
{
    public class DescribeDrSitePairsResponseBody : TeaModel {
        /// <summary>
        /// <para>The return code. A value of 200 indicates success. A value of a numeric string indicates the corresponding error code for a failure.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The return message. A value of successful indicates success. A failure returns an error description.</para>
        /// 
        /// <b>Example:</b>
        /// <para>successful</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The current page number for a paging query. Default value: 1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of entries per page for a paging query. Default value: 10.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The request ID. The ID is generated and passed through by the POP gateway for troubleshooting.</para>
        /// 
        /// <b>Example:</b>
        /// <para>01A20C92-85F8-8883-9741-74FFCEA51C9B</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The list of site pairs.</para>
        /// </summary>
        [NameInMap("SitePairs")]
        [Validation(Required=false)]
        public DescribeDrSitePairsResponseBodySitePairs SitePairs { get; set; }
        public class DescribeDrSitePairsResponseBodySitePairs : TeaModel {
            /// <summary>
            /// <para>The list of site pairs.</para>
            /// </summary>
            [NameInMap("SitePair")]
            [Validation(Required=false)]
            public List<DescribeDrSitePairsResponseBodySitePairsSitePair> SitePair { get; set; }
            public class DescribeDrSitePairsResponseBodySitePairsSitePair : TeaModel {
                /// <summary>
                /// <para>The list of operations that can be performed on the site pair. CreateProtectionGroup is returned only when the site pair has zone mapping, vSwitch mapping, and security group mapping. Otherwise, an empty array is returned.</para>
                /// </summary>
                [NameInMap("AllowActions")]
                [Validation(Required=false)]
                public List<string> AllowActions { get; set; }

                /// <summary>
                /// <para>The creation time in ISO 8601 format.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-10-15T03:37:11Z</para>
                /// </summary>
                [NameInMap("CreateTime")]
                [Validation(Required=false)]
                public string CreateTime { get; set; }

                /// <summary>
                /// <para>The creation timestamp in seconds. The value is a 10-digit UNIX timestamp in UTC.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1739155241</para>
                /// </summary>
                [NameInMap("CreatedTime")]
                [Validation(Required=false)]
                public long? CreatedTime { get; set; }

                /// <summary>
                /// <para>The organization ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>11</para>
                /// </summary>
                [NameInMap("OrganizationId")]
                [Validation(Required=false)]
                public string OrganizationId { get; set; }

                /// <summary>
                /// <para>The ID of the production cloud.</para>
                /// 
                /// <b>Example:</b>
                /// <para>uniq</para>
                /// </summary>
                [NameInMap("PrimaryCloudId")]
                [Validation(Required=false)]
                public string PrimaryCloudId { get; set; }

                /// <summary>
                /// <para>The region of the production site.</para>
                /// 
                /// <b>Example:</b>
                /// <para>cn-hangzhou</para>
                /// </summary>
                [NameInMap("PrimaryRegionId")]
                [Validation(Required=false)]
                public string PrimaryRegionId { get; set; }

                /// <summary>
                /// <para>The brief statistics of the production site. The current site pair list query operation returns a null object.</para>
                /// </summary>
                [NameInMap("PrimarySiteInfo")]
                [Validation(Required=false)]
                public DescribeDrSitePairsResponseBodySitePairsSitePairPrimarySiteInfo PrimarySiteInfo { get; set; }
                public class DescribeDrSitePairsResponseBodySitePairsSitePairPrimarySiteInfo : TeaModel {
                    /// <summary>
                    /// <para>The total disk capacity of protected instances in bytes. The current site pair list query operation does not return this statistical field.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>42949672960</para>
                    /// </summary>
                    [NameInMap("DiskSizeOfProtectedServers")]
                    [Validation(Required=false)]
                    public long? DiskSizeOfProtectedServers { get; set; }

                    /// <summary>
                    /// <para>The total disk capacity of shadow ECS instances for protected instances in bytes. This field is returned only in continuous replication disaster recovery scenarios.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>42949672960</para>
                    /// </summary>
                    [NameInMap("DiskSizeOfShadowServers")]
                    [Validation(Required=false)]
                    public long? DiskSizeOfShadowServers { get; set; }

                    /// <summary>
                    /// <para>The number of protected instances under the site pair.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1</para>
                    /// </summary>
                    [NameInMap("NumberOfProtectedServers")]
                    [Validation(Required=false)]
                    public int? NumberOfProtectedServers { get; set; }

                    /// <summary>
                    /// <para>The number of recovery points.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>10</para>
                    /// </summary>
                    [NameInMap("NumberOfRecoveryPoints")]
                    [Validation(Required=false)]
                    public int? NumberOfRecoveryPoints { get; set; }

                    /// <summary>
                    /// <para>The number of shadow ECS instances for protected instances. This field is returned only in continuous replication disaster recovery scenarios.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>0</para>
                    /// </summary>
                    [NameInMap("NumberOfShadowServers")]
                    [Validation(Required=false)]
                    public int? NumberOfShadowServers { get; set; }

                    /// <summary>
                    /// <para>The number of unprotected instances under the site pair. Only ECS instances added to the site pair are counted.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1</para>
                    /// </summary>
                    [NameInMap("NumberOfUnProtectedServers")]
                    [Validation(Required=false)]
                    public int? NumberOfUnProtectedServers { get; set; }

                    /// <summary>
                    /// <para>The security group ID.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>sg-bp1n7xtv3h1rnpxbvl</para>
                    /// </summary>
                    [NameInMap("UserSecurityGroupId")]
                    [Validation(Required=false)]
                    public string UserSecurityGroupId { get; set; }

                    /// <summary>
                    /// <para>The zone ID.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>cn-hangzhou-h</para>
                    /// </summary>
                    [NameInMap("ZoneId")]
                    [Validation(Required=false)]
                    public string ZoneId { get; set; }

                }

                /// <summary>
                /// <para>The name of the production site.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Product</para>
                /// </summary>
                [NameInMap("PrimarySiteName")]
                [Validation(Required=false)]
                public string PrimarySiteName { get; set; }

                /// <summary>
                /// <para>The type of the production site.</para>
                /// 
                /// <b>Example:</b>
                /// <para>cloud</para>
                /// </summary>
                [NameInMap("PrimarySiteType")]
                [Validation(Required=false)]
                public string PrimarySiteType { get; set; }

                /// <summary>
                /// <para>The VPC ID of the production site.</para>
                /// 
                /// <b>Example:</b>
                /// <para>vpc-bp1yi846esc2y08m6ws</para>
                /// </summary>
                [NameInMap("PrimaryVpcId")]
                [Validation(Required=false)]
                public string PrimaryVpcId { get; set; }

                /// <summary>
                /// <para>The replication technology type. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>hdr_ebs: Asynchronous cloud disk replication disaster recovery.</description></item>
                /// <item><description>hdr_cdp: Continuous replication disaster recovery.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>hdr_ebs</para>
                /// </summary>
                [NameInMap("ReplicationType")]
                [Validation(Required=false)]
                public string ReplicationType { get; set; }

                /// <summary>
                /// <para>The ID of the resource group to which the site pair belongs.</para>
                /// 
                /// <b>Example:</b>
                /// <para>11</para>
                /// </summary>
                [NameInMap("ResourceGroupId")]
                [Validation(Required=false)]
                public string ResourceGroupId { get; set; }

                /// <summary>
                /// <para>The ID of the disaster recovery cloud.</para>
                /// 
                /// <b>Example:</b>
                /// <para>uniq</para>
                /// </summary>
                [NameInMap("SecondaryCloudId")]
                [Validation(Required=false)]
                public string SecondaryCloudId { get; set; }

                /// <summary>
                /// <para>The region of the disaster recovery site.</para>
                /// 
                /// <b>Example:</b>
                /// <para>cn-shanghai</para>
                /// </summary>
                [NameInMap("SecondaryRegionId")]
                [Validation(Required=false)]
                public string SecondaryRegionId { get; set; }

                /// <summary>
                /// <para>The brief statistics of the disaster recovery site. The current site pair list query operation returns a null object.</para>
                /// </summary>
                [NameInMap("SecondarySiteInfo")]
                [Validation(Required=false)]
                public DescribeDrSitePairsResponseBodySitePairsSitePairSecondarySiteInfo SecondarySiteInfo { get; set; }
                public class DescribeDrSitePairsResponseBodySitePairsSitePairSecondarySiteInfo : TeaModel {
                    /// <summary>
                    /// <para>The total disk capacity of protected instances in bytes. The current site pair list query operation does not return this statistical field.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>42949672960</para>
                    /// </summary>
                    [NameInMap("DiskSizeOfProtectedServers")]
                    [Validation(Required=false)]
                    public long? DiskSizeOfProtectedServers { get; set; }

                    /// <summary>
                    /// <para>The total disk capacity of shadow ECS instances for protected instances in bytes. This field is returned only in continuous replication disaster recovery scenarios.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>42949672960</para>
                    /// </summary>
                    [NameInMap("DiskSizeOfShadowServers")]
                    [Validation(Required=false)]
                    public long? DiskSizeOfShadowServers { get; set; }

                    /// <summary>
                    /// <para>The number of protected instances under the site pair.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1</para>
                    /// </summary>
                    [NameInMap("NumberOfProtectedServers")]
                    [Validation(Required=false)]
                    public int? NumberOfProtectedServers { get; set; }

                    /// <summary>
                    /// <para>The number of recovery points.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>10</para>
                    /// </summary>
                    [NameInMap("NumberOfRecoveryPoints")]
                    [Validation(Required=false)]
                    public int? NumberOfRecoveryPoints { get; set; }

                    /// <summary>
                    /// <para>The number of shadow ECS instances for protected instances. This field is returned only in continuous replication disaster recovery scenarios.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>0</para>
                    /// </summary>
                    [NameInMap("NumberOfShadowServers")]
                    [Validation(Required=false)]
                    public int? NumberOfShadowServers { get; set; }

                    /// <summary>
                    /// <para>The number of unprotected instances under the site pair. Only ECS instances added to the site pair are counted.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1</para>
                    /// </summary>
                    [NameInMap("NumberOfUnProtectedServers")]
                    [Validation(Required=false)]
                    public int? NumberOfUnProtectedServers { get; set; }

                    /// <summary>
                    /// <para>The security group ID.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>sg-bp1n7xtv3h1rnpxbvl</para>
                    /// </summary>
                    [NameInMap("UserSecurityGroupId")]
                    [Validation(Required=false)]
                    public string UserSecurityGroupId { get; set; }

                    /// <summary>
                    /// <para>The zone ID.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>cn-hangzhou-h</para>
                    /// </summary>
                    [NameInMap("ZoneId")]
                    [Validation(Required=false)]
                    public string ZoneId { get; set; }

                }

                /// <summary>
                /// <para>The name of the disaster recovery site.</para>
                /// 
                /// <b>Example:</b>
                /// <para>DR</para>
                /// </summary>
                [NameInMap("SecondarySiteName")]
                [Validation(Required=false)]
                public string SecondarySiteName { get; set; }

                /// <summary>
                /// <para>The type of the disaster recovery site.</para>
                /// 
                /// <b>Example:</b>
                /// <para>cloud</para>
                /// </summary>
                [NameInMap("SecondarySiteType")]
                [Validation(Required=false)]
                public string SecondarySiteType { get; set; }

                /// <summary>
                /// <para>The VPC ID of the disaster recovery site.</para>
                /// 
                /// <b>Example:</b>
                /// <para>vpc-j6c9tjfhp3nd9bjxh73</para>
                /// </summary>
                [NameInMap("SecondaryVpcId")]
                [Validation(Required=false)]
                public string SecondaryVpcId { get; set; }

                /// <summary>
                /// <para><b>[Deprecated]</b> The number of protected instances under the site pair.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("ServerCount")]
                [Validation(Required=false)]
                public int? ServerCount { get; set; }

                /// <summary>
                /// <para>The ID of the site pair.</para>
                /// 
                /// <b>Example:</b>
                /// <para>s-0007l1j3pd3vpljjlpv3</para>
                /// </summary>
                [NameInMap("SitePairId")]
                [Validation(Required=false)]
                public string SitePairId { get; set; }

                /// <summary>
                /// <para>The disaster recovery type. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>zone2zone: Cross-zone disaster recovery.</description></item>
                /// <item><description>cloud2cloud: Cross-region disaster recovery.</description></item>
                /// <item><description>cross2cloud: Cross-cloud disaster recovery.</description></item>
                /// <item><description>onpremise2cloud: On-premises to Alibaba Cloud.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>zone2zone</para>
                /// </summary>
                [NameInMap("SitePairType")]
                [Validation(Required=false)]
                public string SitePairType { get; set; }

                /// <summary>
                /// <para>The brief statistics of the site pair.</para>
                /// </summary>
                [NameInMap("Statistics")]
                [Validation(Required=false)]
                public DescribeDrSitePairsResponseBodySitePairsSitePairStatistics Statistics { get; set; }
                public class DescribeDrSitePairsResponseBodySitePairsSitePairStatistics : TeaModel {
                    /// <summary>
                    /// <para>The number of disks of protected instances under the site pair. The current site pair list query operation does not return this statistical field.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1</para>
                    /// </summary>
                    [NameInMap("DiskCountOfProtectedServers")]
                    [Validation(Required=false)]
                    public int? DiskCountOfProtectedServers { get; set; }

                    /// <summary>
                    /// <para>The number of disks of unprotected instances under the site pair. The current site pair list query operation does not return this statistical field.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1</para>
                    /// </summary>
                    [NameInMap("DiskCountOfUnprotectedServers")]
                    [Validation(Required=false)]
                    public int? DiskCountOfUnprotectedServers { get; set; }

                    /// <summary>
                    /// <para>The total disk capacity of protected instances in bytes. The current site pair list query operation does not return this statistical field.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>42949672960</para>
                    /// </summary>
                    [NameInMap("DiskSizeOfProtectedServers")]
                    [Validation(Required=false)]
                    public long? DiskSizeOfProtectedServers { get; set; }

                    /// <summary>
                    /// <para>The total disk capacity of shadow ECS instances for protected instances in bytes. This field is returned only in continuous replication disaster recovery scenarios.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>42949672960</para>
                    /// </summary>
                    [NameInMap("DiskSizeOfShadowServers")]
                    [Validation(Required=false)]
                    public long? DiskSizeOfShadowServers { get; set; }

                    /// <summary>
                    /// <para>The total disk capacity of unprotected instances under the site pair in bytes. The current site pair list query operation does not return this statistical field.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>42949672960</para>
                    /// </summary>
                    [NameInMap("DiskSizeOfUnprotectedServers")]
                    [Validation(Required=false)]
                    public long? DiskSizeOfUnprotectedServers { get; set; }

                    /// <summary>
                    /// <para>The number of protected instances under the site pair.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1</para>
                    /// </summary>
                    [NameInMap("NumberOfProtectedServers")]
                    [Validation(Required=false)]
                    public int? NumberOfProtectedServers { get; set; }

                    /// <summary>
                    /// <para>The number of protection groups under the site pair. A single site pair supports up to 512 protection groups. The current site pair list query operation does not return this statistical field.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1</para>
                    /// </summary>
                    [NameInMap("NumberOfProtectionGroups")]
                    [Validation(Required=false)]
                    public int? NumberOfProtectionGroups { get; set; }

                    /// <summary>
                    /// <para>The number of recovery points.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>10</para>
                    /// </summary>
                    [NameInMap("NumberOfRecoveryPoints")]
                    [Validation(Required=false)]
                    public int? NumberOfRecoveryPoints { get; set; }

                    /// <summary>
                    /// <para>The number of shadow ECS instances for protected instances. This field is returned only in continuous replication disaster recovery scenarios.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>0</para>
                    /// </summary>
                    [NameInMap("NumberOfShadowServers")]
                    [Validation(Required=false)]
                    public int? NumberOfShadowServers { get; set; }

                    /// <summary>
                    /// <para>The number of unprotected instances under the site pair. Only ECS instances added to the site pair are counted.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1</para>
                    /// </summary>
                    [NameInMap("NumberOfUnProtectedServers")]
                    [Validation(Required=false)]
                    public int? NumberOfUnProtectedServers { get; set; }

                }

                /// <summary>
                /// <para>The upgrade status of the site pair. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>NonUpgradeable: Not upgradeable.</description></item>
                /// <item><description>Upgradeable: Upgradeable.</description></item>
                /// <item><description>UpgradeError: Upgrade error.</description></item>
                /// <item><description>WaitForRestart: Waiting for restart.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>NonUpgradeable</para>
                /// </summary>
                [NameInMap("UpgradeStatus")]
                [Validation(Required=false)]
                public string UpgradeStatus { get; set; }

                /// <summary>
                /// <para>The version of the site pair. The version increments when the site pair is modified.</para>
                /// 
                /// <b>Example:</b>
                /// <para>34</para>
                /// </summary>
                [NameInMap("Version")]
                [Validation(Required=false)]
                public string Version { get; set; }

            }

        }

        /// <summary>
        /// <para>Indicates whether the call is successful. If the value is false, the gateway maps the error to an API error based on the Code and Message parameters.</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

        /// <summary>
        /// <para>The total number of records that meet the query conditions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>21</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public long? TotalCount { get; set; }

    }

}
