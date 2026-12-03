// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class GetCloudAssetCriteriaRequest : TeaModel {
        /// <summary>
        /// <para>The list of asset type information for cloud assets.</para>
        /// </summary>
        [NameInMap("CloudAssetTypes")]
        [Validation(Required=false)]
        public List<GetCloudAssetCriteriaRequestCloudAssetTypes> CloudAssetTypes { get; set; }
        public class GetCloudAssetCriteriaRequestCloudAssetTypes : TeaModel {
            /// <summary>
            /// <para>The subtype of the cloud service. The asset type and subtype. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>0</b>: cloud server ECS <list type="bullet">
            /// <item><description><b>1</b>: Disk (storage)</description></item>
            /// <item><description><b>2</b>: Security group</description></item>
            /// <item><description><b>100</b>: Instance</description></item>
            /// </list>
            /// </description></item>
            /// <item><description><b>1</b>: Server Load Balancer<list type="bullet">
            /// <item><description><b>0</b>: Server Load Balancer</description></item>
            /// <item><description><b>1</b>: Application Load Balancer</description></item>
            /// </list>
            /// </description></item>
            /// <item><description><b>3</b>: ApsaraDB RDS<list type="bullet">
            /// <item><description><b>0</b>: Instance</description></item>
            /// </list>
            /// </description></item>
            /// <item><description><b>4</b>: ApsaraDB for MongoDB<list type="bullet">
            /// <item><description><b>0</b>: Instance</description></item>
            /// </list>
            /// </description></item>
            /// <item><description><b>5</b>: Tair (Redis® OSS-Compatible)<list type="bullet">
            /// <item><description><b>0</b>: Instance</description></item>
            /// </list>
            /// </description></item>
            /// <item><description><b>6</b>: Container Registry<list type="bullet">
            /// <item><description><b>1</b>: Enterprise Edition</description></item>
            /// <item><description><b>2</b>: Personal Edition</description></item>
            /// </list>
            /// </description></item>
            /// <item><description><b>8</b>: Container Service for Kubernetes (ACK)<list type="bullet">
            /// <item><description><b>0</b>: Cluster</description></item>
            /// </list>
            /// </description></item>
            /// <item><description><b>9</b>: Virtual Private Cloud (VPC)<list type="bullet">
            /// <item><description><b>0</b>: NAT gateway</description></item>
            /// <item><description><b>1</b>: EIP</description></item>
            /// <item><description><b>2</b>: VPN</description></item>
            /// <item><description><b>3</b>: Flow log</description></item>
            /// </list>
            /// </description></item>
            /// <item><description><b>11</b>: ActionTrail<list type="bullet">
            /// <item><description><b>0</b>: Trail</description></item>
            /// </list>
            /// </description></item>
            /// <item><description><b>12</b>: Alibaba Cloud CDN<list type="bullet">
            /// <item><description><b>0</b>: Instance</description></item>
            /// </list>
            /// </description></item>
            /// <item><description><b>13</b>: Certificate Management Service<list type="bullet">
            /// <item><description><b>0</b>: Certificate</description></item>
            /// </list>
            /// </description></item>
            /// <item><description><b>14</b>: Apsara DevOps<list type="bullet">
            /// <item><description><b>0</b>: Organization</description></item>
            /// </list>
            /// </description></item>
            /// <item><description><b>16</b>: Anti-DDoS<list type="bullet">
            /// <item><description><b>0</b>: Instance</description></item>
            /// </list>
            /// </description></item>
            /// <item><description><b>17</b>: Web Application Firewall (WAF)<list type="bullet">
            /// <item><description><b>0</b>: Domain name</description></item>
            /// </list>
            /// </description></item>
            /// <item><description><b>18</b>: Object Storage Service (OSS)<list type="bullet">
            /// <item><description><b>0</b>: Bucket</description></item>
            /// </list>
            /// </description></item>
            /// <item><description><b>19</b>: PolarDB<list type="bullet">
            /// <item><description><b>0</b>: Cluster</description></item>
            /// </list>
            /// </description></item>
            /// <item><description><b>20</b>: ApsaraDB for PostgreSQL<list type="bullet">
            /// <item><description><b>0</b>: Instance</description></item>
            /// </list>
            /// </description></item>
            /// <item><description><b>21</b>: Microservices Engine<list type="bullet">
            /// <item><description><b>0</b>: Cluster</description></item>
            /// </list>
            /// </description></item>
            /// <item><description><b>22</b>: File Storage NAS<list type="bullet">
            /// <item><description><b>0</b>: File system</description></item>
            /// </list>
            /// </description></item>
            /// <item><description><b>23</b>: Data Security Center (DSC)<list type="bullet">
            /// <item><description><b>0</b>: Instance</description></item>
            /// </list>
            /// </description></item>
            /// <item><description><b>24</b>: Elastic IP Address (EIP)<list type="bullet">
            /// <item><description><b>0</b>: Anycast EIP</description></item>
            /// </list>
            /// </description></item>
            /// <item><description><b>25</b>: Identity as a Service (IDaaS) EIAM<list type="bullet">
            /// <item><description><b>0</b>: Instance</description></item>
            /// </list>
            /// </description></item>
            /// <item><description><b>26</b>: PolarDB-X<list type="bullet">
            /// <item><description><b>0</b>: Instance</description></item>
            /// </list>
            /// </description></item>
            /// <item><description><b>27</b>: Elasticsearch<list type="bullet">
            /// <item><description><b>0</b>: Instance</description></item>
            /// </list>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("AssetSubType")]
            [Validation(Required=false)]
            public int? AssetSubType { get; set; }

            /// <summary>
            /// <para>The type of the asset. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>0</b>: cloud server ECS</description></item>
            /// <item><description><b>1</b>: Server Load Balancer</description></item>
            /// <item><description><b>3</b>: ApsaraDB RDS</description></item>
            /// <item><description><b>4</b>: ApsaraDB for MongoDB</description></item>
            /// <item><description><b>5</b>: Tair (Redis® OSS-Compatible)</description></item>
            /// <item><description><b>6</b>: Container Registry</description></item>
            /// <item><description><b>8</b>: Container Service for Kubernetes (ACK)</description></item>
            /// <item><description><b>9</b>: Virtual Private Cloud (VPC)</description></item>
            /// <item><description><b>11</b>: ActionTrail</description></item>
            /// <item><description><b>12</b>: Alibaba Cloud CDN</description></item>
            /// <item><description><b>13</b>: Certificate Management Service</description></item>
            /// <item><description><b>14</b>: Apsara DevOps</description></item>
            /// <item><description><b>16</b>: Anti-DDoS</description></item>
            /// <item><description><b>17</b>: Web Application Firewall (WAF)</description></item>
            /// <item><description><b>18</b>: Object Storage Service (OSS)</description></item>
            /// <item><description><b>19</b>: PolarDB</description></item>
            /// <item><description><b>20</b>: ApsaraDB for PostgreSQL</description></item>
            /// <item><description><b>21</b>: Microservices Engine</description></item>
            /// <item><description><b>22</b>: File Storage NAS</description></item>
            /// <item><description><b>23</b>: Data Security Center (DSC)</description></item>
            /// <item><description><b>24</b>: Elastic IP Address (EIP)</description></item>
            /// <item><description><b>25</b>: Identity as a Service (IDaaS) EIAM</description></item>
            /// <item><description><b>26</b>: PolarDB-X</description></item>
            /// <item><description><b>27</b>: Elasticsearch</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>9</para>
            /// </summary>
            [NameInMap("AssetType")]
            [Validation(Required=false)]
            public int? AssetType { get; set; }

        }

        /// <summary>
        /// <para>The ID of the member account in the resource directory (Alibaba Cloud account).</para>
        /// <remarks>
        /// <para>You can call the <a href="~~DescribeMonitorAccounts~~">DescribeMonitorAccounts</a> operation to obtain this parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>127608589417****</para>
        /// </summary>
        [NameInMap("ResourceDirectoryAccountId")]
        [Validation(Required=false)]
        public long? ResourceDirectoryAccountId { get; set; }

        /// <summary>
        /// <para>The fuzzy match value entered when querying cloud assets.</para>
        /// 
        /// <b>Example:</b>
        /// <para>testwww</para>
        /// </summary>
        [NameInMap("Value")]
        [Validation(Required=false)]
        public string Value { get; set; }

    }

}
