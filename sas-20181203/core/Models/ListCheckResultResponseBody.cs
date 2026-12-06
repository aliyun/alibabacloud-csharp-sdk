// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class ListCheckResultResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of check item information.</para>
        /// </summary>
        [NameInMap("Checks")]
        [Validation(Required=false)]
        public List<ListCheckResultResponseBodyChecks> Checks { get; set; }
        public class ListCheckResultResponseBodyChecks : TeaModel {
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
            /// <para>The asset type. Valid values:  </para>
            /// <list type="bullet">
            /// <item><description><b>0</b>: Elastic Computing Service server.</description></item>
            /// <item><description><b>1</b>: load balancing SLB.</description></item>
            /// <item><description><b>2</b>: NAT gateway.</description></item>
            /// <item><description><b>3</b>: RDS database.</description></item>
            /// <item><description><b>4</b>: MongoDB database.</description></item>
            /// <item><description><b>5</b>: Redis database.</description></item>
            /// <item><description><b>6</b>: Container image.</description></item>
            /// <item><description><b>7</b>: Container.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("AssetType")]
            [Validation(Required=false)]
            public int? AssetType { get; set; }

            /// <summary>
            /// <para>The provider of the asset. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>0</b>: Alibaba Cloud.</description></item>
            /// <item><description><b>3</b>: Other cloud providers.</description></item>
            /// <item><description><b>4</b>: Other cloud providers.</description></item>
            /// <item><description><b>5</b>: Other cloud providers.</description></item>
            /// <item><description><b>7</b>: Other cloud providers.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>3</para>
            /// </summary>
            [NameInMap("AssetVendor")]
            [Validation(Required=false)]
            public int? AssetVendor { get; set; }

            /// <summary>
            /// <para>The check item ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>5</para>
            /// </summary>
            [NameInMap("CheckId")]
            [Validation(Required=false)]
            public long? CheckId { get; set; }

            /// <summary>
            /// <para>The check item policies.</para>
            /// </summary>
            [NameInMap("CheckPolicies")]
            [Validation(Required=false)]
            public List<ListCheckResultResponseBodyChecksCheckPolicies> CheckPolicies { get; set; }
            public class ListCheckResultResponseBodyChecksCheckPolicies : TeaModel {
                /// <summary>
                /// <para>The requirement ID of the check item.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2</para>
                /// </summary>
                [NameInMap("RequirementId")]
                [Validation(Required=false)]
                public long? RequirementId { get; set; }

                /// <summary>
                /// <para>The display name of the requirement for the check item.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Alibaba cloud OSS best security practices</para>
                /// </summary>
                [NameInMap("RequirementShowName")]
                [Validation(Required=false)]
                public string RequirementShowName { get; set; }

                /// <summary>
                /// <para>The section ID of the check item.</para>
                /// 
                /// <b>Example:</b>
                /// <para>3</para>
                /// </summary>
                [NameInMap("SectionId")]
                [Validation(Required=false)]
                public long? SectionId { get; set; }

                /// <summary>
                /// <para>The display name of the section for the check item.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Log Audit</para>
                /// </summary>
                [NameInMap("SectionShowName")]
                [Validation(Required=false)]
                public string SectionShowName { get; set; }

                /// <summary>
                /// <para>The standard ID of the check item.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("StandardId")]
                [Validation(Required=false)]
                public long? StandardId { get; set; }

                /// <summary>
                /// <para>The display name of the standard for the check item.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Best security practices</para>
                /// </summary>
                [NameInMap("StandardShowName")]
                [Validation(Required=false)]
                public string StandardShowName { get; set; }

            }

            /// <summary>
            /// <para>The billing type of the check item. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>0</b>: Paid check item.</description></item>
            /// <item><description><b>1</b>: Free check item.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("CheckSaleType")]
            [Validation(Required=false)]
            public int? CheckSaleType { get; set; }

            /// <summary>
            /// <para>The name of the check item.</para>
            /// 
            /// <b>Example:</b>
            /// <para>OSS-PublicReadOpenManifestFileWithoutEncryption</para>
            /// </summary>
            [NameInMap("CheckShowName")]
            [Validation(Required=false)]
            public string CheckShowName { get; set; }

            /// <summary>
            /// <para>The source type of the Threat Detection Service check item. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>CUSTOM</b>: Custom.</description></item>
            /// <item><description><b>SYSTEM</b>: Predefined by the Threat Detection Service platform.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>SYSTEM</para>
            /// </summary>
            [NameInMap("CheckType")]
            [Validation(Required=false)]
            public string CheckType { get; set; }

            /// <summary>
            /// <para>The timestamp of the first check, in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1794153600000</para>
            /// </summary>
            [NameInMap("FirstCheckTime")]
            [Validation(Required=false)]
            public long? FirstCheckTime { get; set; }

            /// <summary>
            /// <para>The asset subtype of the cloud service. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>If <b>InstanceType</b> is set to <b>ECS</b>, valid values are:<list type="bullet">
            /// <item><description><b>INSTANCE</b></description></item>
            /// <item><description><b>DISK</b></description></item>
            /// <item><description><b>SECURITY_GROUP</b></description></item>
            /// </list>
            /// </description></item>
            /// <item><description>If <b>InstanceType</b> is set to <b>ACR</b>, valid values are:<list type="bullet">
            /// <item><description><b>REPOSITORY_ENTERPRISE</b></description></item>
            /// <item><description><b>REPOSITORY_PERSON</b></description></item>
            /// </list>
            /// </description></item>
            /// <item><description>If <b>InstanceType</b> is set to <b>RAM</b>, valid values are:<list type="bullet">
            /// <item><description><b>ALIAS</b></description></item>
            /// <item><description><b>USER</b></description></item>
            /// <item><description><b>POLICY</b></description></item>
            /// <item><description><b>GROUP</b></description></item>
            /// </list>
            /// </description></item>
            /// <item><description>If <b>InstanceType</b> is set to <b>WAF</b>, valid values are:<list type="bullet">
            /// <item><description><b>DOMAIN</b></description></item>
            /// </list>
            /// </description></item>
            /// <item><description>If <b>InstanceType</b> is set to other values, valid values are:<list type="bullet">
            /// <item><description><b>INSTANCE</b></description></item>
            /// </list>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>DISK</para>
            /// </summary>
            [NameInMap("InstanceSubType")]
            [Validation(Required=false)]
            public string InstanceSubType { get; set; }

            /// <summary>
            /// <para>The asset types of the cloud services. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>ECS</b>: Elastic Compute Service (ECS) server.</description></item>
            /// <item><description><b>SLB</b>: load balancing.</description></item>
            /// <item><description><b>RDS</b>: RDS database.</description></item>
            /// <item><description><b>MONGODB</b>: MongoDB database.</description></item>
            /// <item><description><b>KVSTORE</b>: Redis database.</description></item>
            /// <item><description><b>ACR</b>: Container Registry.</description></item>
            /// <item><description><b>CSK</b>: Container Service for Kubernetes.</description></item>
            /// <item><description><b>VPC</b>: Virtual Private Cloud (VPC).</description></item>
            /// <item><description><b>ACTIONTRAIL</b>: ActionTrail.</description></item>
            /// <item><description><b>CDN</b>: Content Delivery Network (CDN).</description></item>
            /// <item><description><b>CAS</b>: Certificate Management Service.</description></item>
            /// <item><description><b>RDC</b>: Apsara Devops.</description></item>
            /// <item><description><b>RAM</b>: Resource Access Management (RAM).</description></item>
            /// <item><description><b>DDOS</b>: distributed deny of service.</description></item>
            /// <item><description><b>WAF</b>: Web Application Firewall (WAF).</description></item>
            /// <item><description><b>OSS</b>: Object Storage Service (OSS).</description></item>
            /// <item><description><b>POLARDB</b>: PolarDB.</description></item>
            /// <item><description><b>POSTGRESQL</b>: PostgreSQL.</description></item>
            /// <item><description><b>MSE</b>: Microservices Engine (MSE).</description></item>
            /// <item><description><b>NAS</b>: File Storage NAS.</description></item>
            /// <item><description><b>SDDP</b>: Data Security Center.</description></item>
            /// <item><description><b>EIP</b>: Elastic IP Address (EIP).</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>ECS</para>
            /// </summary>
            [NameInMap("InstanceType")]
            [Validation(Required=false)]
            public string InstanceType { get; set; }

            /// <summary>
            /// <para>The timestamp of the latest check, in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1657793398000</para>
            /// </summary>
            [NameInMap("LastCheckTime")]
            [Validation(Required=false)]
            public long? LastCheckTime { get; set; }

            /// <summary>
            /// <para>Specifies whether repair is supported. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>SUPPORT_REPAIR</b>: Supported.</description></item>
            /// <item><description><b>NOT_SUPPORT_REPAIR</b>: Not supported.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>NOT_SUPPORT_REPAIR</para>
            /// </summary>
            [NameInMap("OperationType")]
            [Validation(Required=false)]
            public string OperationType { get; set; }

            /// <summary>
            /// <para>The risk level of the check item. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>HIGH</b>: High.</description></item>
            /// <item><description><b>MEDIUM</b>: Medium.</description></item>
            /// <item><description><b>LOW</b>: Low.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>HIGH</para>
            /// </summary>
            [NameInMap("RiskLevel")]
            [Validation(Required=false)]
            public string RiskLevel { get; set; }

            /// <summary>
            /// <para>The status of the check item. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>PASS</b>: Passed.</description></item>
            /// <item><description><b>NOT_PASS</b>: Not passed.</description></item>
            /// <item><description><b>CHECKING</b>: Checking.</description></item>
            /// <item><description><b>NOT_CHECK</b>: Not checked.</description></item>
            /// <item><description><b>WHITELIST</b>: Whitelisted.</description></item>
            /// <item><description><b>FAILED</b>: Failed.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>PASS</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The abnormal status message of the check item.</para>
            /// 
            /// <b>Example:</b>
            /// <para>TIMEOUT</para>
            /// </summary>
            [NameInMap("StatusMessage")]
            [Validation(Required=false)]
            public string StatusMessage { get; set; }

            /// <summary>
            /// <para>The ID of the check task.</para>
            /// 
            /// <b>Example:</b>
            /// <para>64</para>
            /// </summary>
            [NameInMap("TaskId")]
            [Validation(Required=false)]
            public string TaskId { get; set; }

            /// <summary>
            /// <para>Specifies whether the check depends on the TRIAL permission.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("TrialPermission")]
            [Validation(Required=false)]
            public bool? TrialPermission { get; set; }

            /// <summary>
            /// <para>Specifies whether the check item requires enabling ActionTrail data delivery for more than 30 days to build a behavior baseline. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>1</b>: Required.</description></item>
            /// <item><description><b>0</b>: Not required.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("TrialPermissionType")]
            [Validation(Required=false)]
            public int? TrialPermissionType { get; set; }

            /// <summary>
            /// <para>The cloud provider value.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ALIYUN</para>
            /// </summary>
            [NameInMap("Vendor")]
            [Validation(Required=false)]
            public string Vendor { get; set; }

            /// <summary>
            /// <para>The cloud provider name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Aliyun</para>
            /// </summary>
            [NameInMap("VendorShowName")]
            [Validation(Required=false)]
            public string VendorShowName { get; set; }

        }

        /// <summary>
        /// <para>The page information for a paging query.</para>
        /// </summary>
        [NameInMap("PageInfo")]
        [Validation(Required=false)]
        public ListCheckResultResponseBodyPageInfo PageInfo { get; set; }
        public class ListCheckResultResponseBodyPageInfo : TeaModel {
            /// <summary>
            /// <para>The number of entries returned on the current page for a paging query.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("Count")]
            [Validation(Required=false)]
            public int? Count { get; set; }

            /// <summary>
            /// <para>The page number of the current page for a paging query.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("CurrentPage")]
            [Validation(Required=false)]
            public int? CurrentPage { get; set; }

            /// <summary>
            /// <para>The maximum number of entries per page for a paging query.</para>
            /// 
            /// <b>Example:</b>
            /// <para>20</para>
            /// </summary>
            [NameInMap("PageSize")]
            [Validation(Required=false)]
            public int? PageSize { get; set; }

            /// <summary>
            /// <para>The total number of entries returned.</para>
            /// 
            /// <b>Example:</b>
            /// <para>100</para>
            /// </summary>
            [NameInMap("TotalCount")]
            [Validation(Required=false)]
            public int? TotalCount { get; set; }

        }

        /// <summary>
        /// <para>The unique identifier generated by Alibaba Cloud for the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>F9B6DD67-B289-5406-B35C-B0F4A217S23</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
