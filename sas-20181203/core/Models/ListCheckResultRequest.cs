// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class ListCheckResultRequest : TeaModel {
        /// <summary>
        /// <para>The list of check item IDs.</para>
        /// </summary>
        [NameInMap("CheckIds")]
        [Validation(Required=false)]
        public List<long?> CheckIds { get; set; }

        /// <summary>
        /// <para>The keyword for fuzzy search of check items.</para>
        /// 
        /// <b>Example:</b>
        /// <para>OSS</para>
        /// </summary>
        [NameInMap("CheckKey")]
        [Validation(Required=false)]
        public string CheckKey { get; set; }

        /// <summary>
        /// <para>The source type of the Threat Detection Service check item.</para>
        /// </summary>
        [NameInMap("CheckTypes")]
        [Validation(Required=false)]
        public List<string> CheckTypes { get; set; }

        /// <summary>
        /// <para>The list of policy IDs.</para>
        /// </summary>
        [NameInMap("ConfigIds")]
        [Validation(Required=false)]
        public List<string> ConfigIds { get; set; }

        /// <summary>
        /// <para>The page number of the current page for a paging query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("CurrentPage")]
        [Validation(Required=false)]
        public int? CurrentPage { get; set; }

        /// <summary>
        /// <para>Specifies whether the check item supports custom parameters. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: Supported.</description></item>
        /// <item><description><b>false</b>: Not supported.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("CustomParam")]
        [Validation(Required=false)]
        public bool? CustomParam { get; set; }

        /// <summary>
        /// <para>The instance IDs of the cloud services to query. Separate multiple instance IDs with commas (,).</para>
        /// </summary>
        [NameInMap("InstanceIds")]
        [Validation(Required=false)]
        public List<string> InstanceIds { get; set; }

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
        /// </summary>
        [NameInMap("InstanceTypes")]
        [Validation(Required=false)]
        public List<string> InstanceTypes { get; set; }

        /// <summary>
        /// <para>The language of the request and response. Default value: <b>zh</b>. Valid values:</para>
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
        /// <para>The end time for the last check filter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1794153700000</para>
        /// </summary>
        [NameInMap("LastCheckTimeEnd")]
        [Validation(Required=false)]
        public long? LastCheckTimeEnd { get; set; }

        /// <summary>
        /// <para>The start time for the last check filter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1794153600000</para>
        /// </summary>
        [NameInMap("LastCheckTimeStart")]
        [Validation(Required=false)]
        public long? LastCheckTimeStart { get; set; }

        /// <summary>
        /// <para>Specifies whether repair is supported. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>SUPPORT_REPAIR</b>: Supported.</description></item>
        /// <item><description><b>NOT_SUPPORT_REPAIR</b>: Not supported.</description></item>
        /// </list>
        /// </summary>
        [NameInMap("OperationTypes")]
        [Validation(Required=false)]
        public List<string> OperationTypes { get; set; }

        /// <summary>
        /// <para>The maximum number of entries per page for a paging query. Maximum value: 100.</para>
        /// 
        /// <b>Example:</b>
        /// <para>50</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The region ID of the instance. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>cn-hangzhou</b>: China (Hangzhou).</description></item>
        /// <item><description><b>ap-southeast-1</b>: Singapore.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>The list of requirement IDs.</para>
        /// </summary>
        [NameInMap("RequirementIds")]
        [Validation(Required=false)]
        public List<long?> RequirementIds { get; set; }

        /// <summary>
        /// <para>The ID of the resource folder member accounts (Alibaba Cloud account).</para>
        /// <remarks>
        /// <para>You can invoke the <a href="~~DescribeMonitorAccounts~~">DescribeMonitorAccounts</a> operation to obtain this parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>127608589417****</para>
        /// </summary>
        [NameInMap("ResourceDirectoryAccountId")]
        [Validation(Required=false)]
        public long? ResourceDirectoryAccountId { get; set; }

        /// <summary>
        /// <para>The risk levels of the check items. Separate multiple risk levels with commas (,). Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>HIGH</b>: High.</description></item>
        /// <item><description><b>MEDIUM</b>: Medium.</description></item>
        /// <item><description><b>LOW</b>: Low.</description></item>
        /// </list>
        /// </summary>
        [NameInMap("RiskLevels")]
        [Validation(Required=false)]
        public List<string> RiskLevels { get; set; }

        /// <summary>
        /// <para>The sort type for check items. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>RISK_LEVEL</b>: Risk level.</description></item>
        /// <item><description><b>STATUS</b>: Check item status.</description></item>
        /// </list>
        /// </summary>
        [NameInMap("SortTypes")]
        [Validation(Required=false)]
        public List<string> SortTypes { get; set; }

        /// <summary>
        /// <para>The list of standard IDs.</para>
        /// </summary>
        [NameInMap("StandardIds")]
        [Validation(Required=false)]
        public List<long?> StandardIds { get; set; }

        /// <summary>
        /// <para>The list of check item statuses. Separate multiple statuses with commas (,). Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>PASS</b>: Passed.</description></item>
        /// <item><description><b>NOT_PASS</b>: Not passed.</description></item>
        /// <item><description><b>CHECKING</b>: Checking.</description></item>
        /// <item><description><b>NOT_CHECK</b>: Not checked.</description></item>
        /// <item><description><b>WHITELIST</b>: Whitelisted.</description></item>
        /// <item><description><b>FAILED</b>: Failed.</description></item>
        /// </list>
        /// </summary>
        [NameInMap("Statuses")]
        [Validation(Required=false)]
        public List<string> Statuses { get; set; }

        /// <summary>
        /// <para>Deletes the custom category in custom check items.</para>
        /// </summary>
        [NameInMap("TaskSources")]
        [Validation(Required=false)]
        public List<string> TaskSources { get; set; }

        /// <summary>
        /// <para>The list of check standard types.</para>
        /// </summary>
        [NameInMap("Types")]
        [Validation(Required=false)]
        public List<string> Types { get; set; }

        /// <summary>
        /// <para>The cloud provider. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>ALIYUN</b>: Alibaba Cloud.</description></item>
        /// <item><description><b>TENCENT</b>: Other cloud providers.</description></item>
        /// <item><description><b>AWS</b>: Other cloud providers.</description></item>
        /// <item><description><b>MICROSOFT</b>: Other cloud providers.</description></item>
        /// </list>
        /// </summary>
        [NameInMap("Vendors")]
        [Validation(Required=false)]
        public List<string> Vendors { get; set; }

    }

}
