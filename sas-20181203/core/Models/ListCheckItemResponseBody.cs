// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class ListCheckItemResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of check items.</para>
        /// </summary>
        [NameInMap("CheckItems")]
        [Validation(Required=false)]
        public List<ListCheckItemResponseBodyCheckItems> CheckItems { get; set; }
        public class ListCheckItemResponseBodyCheckItems : TeaModel {
            /// <summary>
            /// <para>The ID of the check item.</para>
            /// 
            /// <b>Example:</b>
            /// <para>21</para>
            /// </summary>
            [NameInMap("CheckId")]
            [Validation(Required=false)]
            public long? CheckId { get; set; }

            /// <summary>
            /// <para>The name of the check item.</para>
            /// 
            /// <b>Example:</b>
            /// <para>IPv4 Access Control</para>
            /// </summary>
            [NameInMap("CheckShowName")]
            [Validation(Required=false)]
            public string CheckShowName { get; set; }

            /// <summary>
            /// <para>The source type of the Threat Detection Service check item. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>CUSTOM</b>: Custom</description></item>
            /// <item><description><b>SYSTEM</b>: Predefined by the Threat Detection Service platform</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>SYSTEM</para>
            /// </summary>
            [NameInMap("CheckType")]
            [Validation(Required=false)]
            public string CheckType { get; set; }

            /// <summary>
            /// <para>The list of custom check configurations.</para>
            /// </summary>
            [NameInMap("CustomConfigs")]
            [Validation(Required=false)]
            public List<ListCheckItemResponseBodyCheckItemsCustomConfigs> CustomConfigs { get; set; }
            public class ListCheckItemResponseBodyCheckItemsCustomConfigs : TeaModel {
                /// <summary>
                /// <para>The default value of the custom configuration item.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("DefaultValue")]
                [Validation(Required=false)]
                public string DefaultValue { get; set; }

                /// <summary>
                /// <para>The name of the custom check configuration.</para>
                /// 
                /// <b>Example:</b>
                /// <para>IPList</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The display name of the custom check configuration.</para>
                /// 
                /// <b>Example:</b>
                /// <para>IP list</para>
                /// </summary>
                [NameInMap("ShowName")]
                [Validation(Required=false)]
                public string ShowName { get; set; }

                /// <summary>
                /// <para>The JSON string that defines the type of the custom configuration item.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{&quot;type&quot;:&quot;LIST&quot;,&quot;range&quot;:[1,512],&quot;listType&quot;:{&quot;type&quot;:&quot;STRING&quot;,&quot;range&quot;:[0,22]}}</para>
                /// </summary>
                [NameInMap("TypeDefine")]
                [Validation(Required=false)]
                public string TypeDefine { get; set; }

                /// <summary>
                /// <para>The user-configured value of the custom configuration item.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("Value")]
                [Validation(Required=false)]
                public string Value { get; set; }

            }

            /// <summary>
            /// <para>The description of the check item.</para>
            /// </summary>
            [NameInMap("Description")]
            [Validation(Required=false)]
            public ListCheckItemResponseBodyCheckItemsDescription Description { get; set; }
            public class ListCheckItemResponseBodyCheckItemsDescription : TeaModel {
                /// <summary>
                /// <para>The type of the check item description. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>text</b>: Text</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>text</para>
                /// </summary>
                [NameInMap("Type")]
                [Validation(Required=false)]
                public string Type { get; set; }

                /// <summary>
                /// <para>The text content of the check item risk description when the description type is text.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Checks whether strict access control policies are configured. Requirements: 1. If no blacklists and whitelist are configured, configure a whitelist first. 2. If a blacklist is configured, find the blacklist in the list of access control policies. We recommend that you do not configure an empty blacklist. 3. If a whitelist is configured, find the whitelist in the list of access control policies. We recommend that you do not configure an empty whitelist. Make sure that the whitelist does not contain 0.0.0.0. You can add the following IP addresses to the whitelist: ${IPList}.</para>
                /// </summary>
                [NameInMap("Value")]
                [Validation(Required=false)]
                public string Value { get; set; }

            }

            /// <summary>
            /// <para>The estimated number of authorizations to be consumed by the check item.</para>
            /// 
            /// <b>Example:</b>
            /// <para>30</para>
            /// </summary>
            [NameInMap("EstimatedCount")]
            [Validation(Required=false)]
            public int? EstimatedCount { get; set; }

            /// <summary>
            /// <para>The estimated number of instances affected by the check item.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("InstanceEstimatedCount")]
            [Validation(Required=false)]
            public int? InstanceEstimatedCount { get; set; }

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
            /// <para>INSTANCE</para>
            /// </summary>
            [NameInMap("InstanceSubType")]
            [Validation(Required=false)]
            public string InstanceSubType { get; set; }

            /// <summary>
            /// <para>The asset type of the cloud service. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>ECS</b>: cloud server</description></item>
            /// <item><description><b>SLB</b>: Server Load Balancer (SLB)</description></item>
            /// <item><description><b>RDS</b>: ApsaraDB RDS database</description></item>
            /// <item><description><b>MONGODB</b>: ApsaraDB for MongoDB database</description></item>
            /// <item><description><b>KVSTORE</b>: ApsaraDB for Redis database</description></item>
            /// <item><description><b>ACR</b>: Container Registry</description></item>
            /// <item><description><b>CSK</b>: CSK</description></item>
            /// <item><description><b>VPC</b>: Virtual Private Cloud (VPC)</description></item>
            /// <item><description><b>ACTIONTRAIL</b>: ActionTrail</description></item>
            /// <item><description><b>CDN</b>: Content Delivery Network (CDN)</description></item>
            /// <item><description><b>CAS</b>: Certificate Management Service</description></item>
            /// <item><description><b>RDC</b>: Apsara DevOps</description></item>
            /// <item><description><b>RAM</b>: Resource Access Management (RAM)</description></item>
            /// <item><description><b>DDOS</b>: Distributed Denial of Service (DDoS)</description></item>
            /// <item><description><b>WAF</b>: Web Application Firewall (WAF)</description></item>
            /// <item><description><b>OSS</b>: Object Storage Service (OSS)</description></item>
            /// <item><description><b>POLARDB</b>: PolarDB</description></item>
            /// <item><description><b>POSTGRESQL</b>: PostgreSQL</description></item>
            /// <item><description><b>MSE</b>: Microservices Engine (MSE)</description></item>
            /// <item><description><b>NAS</b>: File Storage NAS</description></item>
            /// <item><description><b>SDDP</b>: Sensitive Data Discovery and Protection (SDDP)</description></item>
            /// <item><description><b>EIP</b>: Elastic IP Address (EIP)</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>API_GATEWAY</para>
            /// </summary>
            [NameInMap("InstanceType")]
            [Validation(Required=false)]
            public string InstanceType { get; set; }

            /// <summary>
            /// <para>The risk level of the check item. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>HIGH</b>: High</description></item>
            /// <item><description><b>MEDIUM</b>: Medium</description></item>
            /// <item><description><b>LOW</b>: Low</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>HIGH</para>
            /// </summary>
            [NameInMap("RiskLevel")]
            [Validation(Required=false)]
            public string RiskLevel { get; set; }

            /// <summary>
            /// <para>The list of sections associated with the check item.</para>
            /// </summary>
            [NameInMap("SectionIds")]
            [Validation(Required=false)]
            public List<long?> SectionIds { get; set; }

            /// <summary>
            /// <para>The vendor of the cloud asset. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>0</b>: Alibaba Cloud asset</description></item>
            /// <item><description><b>1</b>: Non-cloud asset</description></item>
            /// <item><description><b>2</b>: IDC asset</description></item>
            /// <item><description><b>3</b>, <b>4</b>, <b>5</b>, and <b>7</b>: Assets of other cloud providers</description></item>
            /// <item><description><b>8</b>: Simple Application Server</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("Vendor")]
            [Validation(Required=false)]
            public string Vendor { get; set; }

        }

        /// <summary>
        /// <para>The page information for a paged query.</para>
        /// </summary>
        [NameInMap("PageInfo")]
        [Validation(Required=false)]
        public ListCheckItemResponseBodyPageInfo PageInfo { get; set; }
        public class ListCheckItemResponseBodyPageInfo : TeaModel {
            /// <summary>
            /// <para>The number of entries displayed on the current page in a paged query.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("Count")]
            [Validation(Required=false)]
            public int? Count { get; set; }

            /// <summary>
            /// <para>The current page number displayed in a paged query.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("CurrentPage")]
            [Validation(Required=false)]
            public int? CurrentPage { get; set; }

            /// <summary>
            /// <para>The number of entries per page.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("PageSize")]
            [Validation(Required=false)]
            public int? PageSize { get; set; }

            /// <summary>
            /// <para>The total number of returned entries.</para>
            /// 
            /// <b>Example:</b>
            /// <para>149</para>
            /// </summary>
            [NameInMap("TotalCount")]
            [Validation(Required=false)]
            public int? TotalCount { get; set; }

        }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>9F4E6157-9600-5588-86B9-38F09067****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
