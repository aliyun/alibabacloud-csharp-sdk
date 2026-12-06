// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class GetCheckCountStatisticResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of statistical results for risk items.</para>
        /// </summary>
        [NameInMap("CheckCountStatisticDTO")]
        [Validation(Required=false)]
        public GetCheckCountStatisticResponseBodyCheckCountStatisticDTO CheckCountStatisticDTO { get; set; }
        public class GetCheckCountStatisticResponseBodyCheckCountStatisticDTO : TeaModel {
            /// <summary>
            /// <para>The statistical results for risk items.</para>
            /// </summary>
            [NameInMap("CheckCountStatisticItems")]
            [Validation(Required=false)]
            public List<GetCheckCountStatisticResponseBodyCheckCountStatisticDTOCheckCountStatisticItems> CheckCountStatisticItems { get; set; }
            public class GetCheckCountStatisticResponseBodyCheckCountStatisticDTOCheckCountStatisticItems : TeaModel {
                /// <summary>
                /// <para>The display name of the check item.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Enable public network access</para>
                /// </summary>
                [NameInMap("CheckShowName")]
                [Validation(Required=false)]
                public string CheckShowName { get; set; }

                /// <summary>
                /// <para>The number of CPU cores of the server instance.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2</para>
                /// </summary>
                [NameInMap("Cores")]
                [Validation(Required=false)]
                public int? Cores { get; set; }

                /// <summary>
                /// <para>The instance ID of the cloud service.</para>
                /// 
                /// <b>Example:</b>
                /// <para>i-wz9bpxyu6t74qn9g****</para>
                /// </summary>
                [NameInMap("InstanceId")]
                [Validation(Required=false)]
                public string InstanceId { get; set; }

                /// <summary>
                /// <para>The instance name of the asset.</para>
                /// 
                /// <b>Example:</b>
                /// <para>launch-advisor-2021****</para>
                /// </summary>
                [NameInMap("InstanceName")]
                [Validation(Required=false)]
                public string InstanceName { get; set; }

                /// <summary>
                /// <para>The subtype of the cloud service.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("InstanceSubType")]
                [Validation(Required=false)]
                public int? InstanceSubType { get; set; }

                /// <summary>
                /// <para>The asset subtype of the cloud service. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>If <b>InstanceType</b> is set to <b>ECS</b>, valid values:<list type="bullet">
                /// <item><description><b>INSTANCE</b></description></item>
                /// <item><description><b>DISK</b></description></item>
                /// <item><description><b>SECURITY_GROUP</b></description></item>
                /// </list>
                /// </description></item>
                /// <item><description>If <b>InstanceType</b> is set to <b>ACR</b>, valid values:<list type="bullet">
                /// <item><description><b>REPOSITORY_ENTERPRISE</b></description></item>
                /// <item><description><b>REPOSITORY_PERSON</b></description></item>
                /// </list>
                /// </description></item>
                /// <item><description>If <b>InstanceType</b> is set to <b>RAM</b>, valid values:<list type="bullet">
                /// <item><description><b>ALIAS</b></description></item>
                /// <item><description><b>USER</b></description></item>
                /// <item><description><b>POLICY</b></description></item>
                /// <item><description><b>GROUP</b></description></item>
                /// </list>
                /// </description></item>
                /// <item><description>If <b>InstanceType</b> is set to <b>WAF</b>, valid values:<list type="bullet">
                /// <item><description><b>DOMAIN</b></description></item>
                /// </list>
                /// </description></item>
                /// <item><description>If <b>InstanceType</b> is set to other values, valid values:<list type="bullet">
                /// <item><description><b>INSTANCE</b></description></item>
                /// </list>
                /// </description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>INSTANCE</para>
                /// </summary>
                [NameInMap("InstanceSubTypeName")]
                [Validation(Required=false)]
                public string InstanceSubTypeName { get; set; }

                /// <summary>
                /// <para>The asset type. Valid values:  </para>
                /// <list type="bullet">
                /// <item><description><b>0</b>: Cloud server</description></item>
                /// <item><description><b>1</b>: load balancing</description></item>
                /// <item><description><b>2</b>: NAT gateway</description></item>
                /// <item><description><b>3</b>: ApsaraDB RDS database</description></item>
                /// <item><description><b>4</b>: ApsaraDB for MongoDB database</description></item>
                /// <item><description><b>5</b>: ApsaraDB for Redis database</description></item>
                /// <item><description><b>6</b>: Container image</description></item>
                /// <item><description><b>7</b>: Container</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("InstanceType")]
                [Validation(Required=false)]
                public int? InstanceType { get; set; }

                /// <summary>
                /// <para>The asset type of the cloud service. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>ECS</b>: Elastic Compute Service (ECS)</description></item>
                /// <item><description><b>SLB</b>: Server Load Balancer (SLB)</description></item>
                /// <item><description><b>RDS</b>: ApsaraDB RDS</description></item>
                /// <item><description><b>MONGODB</b>: ApsaraDB for MongoDB</description></item>
                /// <item><description><b>KVSTORE</b>: ApsaraDB for Redis</description></item>
                /// <item><description><b>ACR</b>: Container Registry</description></item>
                /// <item><description><b>CSK</b>: Container Service for Kubernetes</description></item>
                /// <item><description><b>VPC</b>: Virtual Private Cloud</description></item>
                /// <item><description><b>ACTIONTRAIL</b>: ActionTrail</description></item>
                /// <item><description><b>CDN</b>: Content Delivery Network</description></item>
                /// <item><description><b>CAS</b>: Certificate Management Service (formerly SSL Certificates Service)</description></item>
                /// <item><description><b>RDC</b>: Apsara DevOps</description></item>
                /// <item><description><b>RAM</b>: Resource Access Management</description></item>
                /// <item><description><b>DDOS</b>: Anti-DDoS</description></item>
                /// <item><description><b>WAF</b>: Web Application Firewall</description></item>
                /// <item><description><b>OSS</b>: Object Storage Service</description></item>
                /// <item><description><b>POLARDB</b>: PolarDB</description></item>
                /// <item><description><b>POSTGRESQL</b>: PostgreSQL</description></item>
                /// <item><description><b>MSE</b>: Microservices Engine</description></item>
                /// <item><description><b>NAS</b>: Apsara File Storage NAS</description></item>
                /// <item><description><b>SDDP</b>: Sensitive Data Discovery and Protection</description></item>
                /// <item><description><b>EIP</b>: Elastic IP Address</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>ECS</para>
                /// </summary>
                [NameInMap("InstanceTypeName")]
                [Validation(Required=false)]
                public string InstanceTypeName { get; set; }

                /// <summary>
                /// <para>The public IP address of the server instance.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1.2.XX.XX</para>
                /// </summary>
                [NameInMap("InternetIp")]
                [Validation(Required=false)]
                public string InternetIp { get; set; }

                /// <summary>
                /// <para>The private IP address of the server instance.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1.2.XX.XX</para>
                /// </summary>
                [NameInMap("IntranetIp")]
                [Validation(Required=false)]
                public string IntranetIp { get; set; }

                /// <summary>
                /// <para>The kernel version of the instance.</para>
                /// 
                /// <b>Example:</b>
                /// <para>linux</para>
                /// </summary>
                [NameInMap("Os")]
                [Validation(Required=false)]
                public string Os { get; set; }

                /// <summary>
                /// <para>The region ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>cn-shanghai</para>
                /// </summary>
                [NameInMap("RegionId")]
                [Validation(Required=false)]
                public string RegionId { get; set; }

                /// <summary>
                /// <para>The number of risks.</para>
                /// 
                /// <b>Example:</b>
                /// <para>22</para>
                /// </summary>
                [NameInMap("RiskCount")]
                [Validation(Required=false)]
                public int? RiskCount { get; set; }

                /// <summary>
                /// <para>The UUID of the server instance.</para>
                /// 
                /// <b>Example:</b>
                /// <para>c9107c04-942f-40c1-981a-f1c1****</para>
                /// </summary>
                [NameInMap("Uuid")]
                [Validation(Required=false)]
                public string Uuid { get; set; }

                /// <summary>
                /// <para>The cloud service provider. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>0</b>: Alibaba Cloud</description></item>
                /// <item><description><b>3</b>: Tencent Cloud</description></item>
                /// <item><description><b>4</b>: Huawei Cloud</description></item>
                /// <item><description><b>5</b>: Microsoft Azure</description></item>
                /// <item><description><b>7</b>: Amazon Web Services (AWS)</description></item>
                /// <item><description><b>14</b>: Volcengine</description></item>
                /// <item><description><b>16</b>: Google Cloud</description></item>
                /// <item><description><b>17</b>: CTyun</description></item>
                /// <item><description><b>18</b>: Baidu Cloud</description></item>
                /// <item><description><b>19</b>: UCloud</description></item>
                /// <item><description><b>20</b>: Kingsoft Cloud</description></item>
                /// <item><description><b>21</b>: Oracle Cloud</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("Vendor")]
                [Validation(Required=false)]
                public int? Vendor { get; set; }

                /// <summary>
                /// <para>The name of the cloud service provider.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Alibaba Cloud</para>
                /// </summary>
                [NameInMap("VendorShowName")]
                [Validation(Required=false)]
                public string VendorShowName { get; set; }

                /// <summary>
                /// <para>The ID of the VPC to which the server instance belongs.</para>
                /// 
                /// <b>Example:</b>
                /// <para>vpc-uf60agqq65bs98zoo****</para>
                /// </summary>
                [NameInMap("VpcInstanceId")]
                [Validation(Required=false)]
                public string VpcInstanceId { get; set; }

            }

            /// <summary>
            /// <para>The data statistics type. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>user</b>: The top 5 over-authorized users.</description></item>
            /// <item><description><b>role</b>: The top 5 over-authorized roles.</description></item>
            /// <item><description><b>instance</b>: The top 5 risky cloud services.</description></item>
            /// <item><description><b>host</b>: The top 5 servers with baseline risks.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>instance</para>
            /// </summary>
            [NameInMap("StatisticType")]
            [Validation(Required=false)]
            public string StatisticType { get; set; }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20456DD5-5CBF-5015-9173-12CA4246B***</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
