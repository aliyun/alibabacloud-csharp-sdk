// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class ListCloudAssetSchemasRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether to filter out the properties that can be associated with other assets.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("AssociatedDataOnly")]
        [Validation(Required=false)]
        public bool? AssociatedDataOnly { get; set; }

        /// <summary>
        /// <para>The list of asset type information for cloud assets.</para>
        /// </summary>
        [NameInMap("CloudAssetTypes")]
        [Validation(Required=false)]
        public List<ListCloudAssetSchemasRequestCloudAssetTypes> CloudAssetTypes { get; set; }
        public class ListCloudAssetSchemasRequestCloudAssetTypes : TeaModel {
            /// <summary>
            /// <para>The child class of the cloud service. Asset type-child class. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>0</b>: Elastic Compute Service (ECS) <list type="bullet">
            /// <item><description><b>1</b>: Disk (storage)</description></item>
            /// <item><description><b>2</b>: Security group</description></item>
            /// <item><description><b>100</b>: Instance</description></item>
            /// </list>
            /// </description></item>
            /// <item><description><b>1</b>: load balancing<list type="bullet">
            /// <item><description><b>0</b>: Server Load Balancer</description></item>
            /// <item><description><b>1</b>: Application Load Balancer</description></item>
            /// </list>
            /// </description></item>
            /// <item><description><b>3</b>: ApsaraDB RDS database<list type="bullet">
            /// <item><description><b>0</b>: Instance</description></item>
            /// </list>
            /// </description></item>
            /// <item><description><b>4</b>: ApsaraDB for MongoDB database<list type="bullet">
            /// <item><description><b>0</b>: Instance</description></item>
            /// </list>
            /// </description></item>
            /// <item><description><b>5</b>: Tair (Redis® OSS-Compatible) database<list type="bullet">
            /// <item><description><b>0</b>: Instance</description></item>
            /// </list>
            /// </description></item>
            /// <item><description><b>6</b>: Container Registry<list type="bullet">
            /// <item><description><b>1</b>: Enterprise Edition</description></item>
            /// <item><description><b>2</b>: Personal Edition</description></item>
            /// </list>
            /// </description></item>
            /// <item><description><b>8</b>: Container Service for Kubernetes<list type="bullet">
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
            /// <item><description><b>14</b>: Yunxiao<list type="bullet">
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
            /// <item><description><b>19</b>: PolarDB cloud-native relational database<list type="bullet">
            /// <item><description><b>0</b>: Cluster</description></item>
            /// </list>
            /// </description></item>
            /// <item><description><b>20</b>: ApsaraDB RDS for PostgreSQL database<list type="bullet">
            /// <item><description><b>0</b>: Instance</description></item>
            /// </list>
            /// </description></item>
            /// <item><description><b>21</b>: Microservices DPI engine<list type="bullet">
            /// <item><description><b>0</b>: Cluster</description></item>
            /// </list>
            /// </description></item>
            /// <item><description><b>22</b>: File Storage NAS<list type="bullet">
            /// <item><description><b>0</b>: File system</description></item>
            /// </list>
            /// </description></item>
            /// <item><description><b>23</b>: Data Security Center<list type="bullet">
            /// <item><description><b>0</b>: Instance</description></item>
            /// </list>
            /// </description></item>
            /// <item><description><b>24</b>: Elastic IP Address<list type="bullet">
            /// <item><description><b>0</b>: Anycast EIP</description></item>
            /// </list>
            /// </description></item>
            /// <item><description><b>25</b>: EIAM<list type="bullet">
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
            /// <para>0</para>
            /// </summary>
            [NameInMap("AssetSubType")]
            [Validation(Required=false)]
            public int? AssetSubType { get; set; }

            /// <summary>
            /// <para>The type of the asset. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>0</b>: Elastic Compute Service (ECS) server</description></item>
            /// <item><description><b>1</b>: load balancing</description></item>
            /// <item><description><b>3</b>: ApsaraDB RDS database</description></item>
            /// <item><description><b>4</b>: ApsaraDB for MongoDB database</description></item>
            /// <item><description><b>5</b>: Tair (Redis® OSS-Compatible) database</description></item>
            /// <item><description><b>6</b>: Container Registry</description></item>
            /// <item><description><b>8</b>: Container Service for Kubernetes</description></item>
            /// <item><description><b>9</b>: Virtual Private Cloud (VPC)</description></item>
            /// <item><description><b>11</b>: ActionTrail</description></item>
            /// <item><description><b>12</b>: Alibaba Cloud CDN</description></item>
            /// <item><description><b>13</b>: Certificate Management Service</description></item>
            /// <item><description><b>14</b>: Yunxiao</description></item>
            /// <item><description><b>16</b>: Anti-DDoS</description></item>
            /// <item><description><b>17</b>: Web Application Firewall (WAF)</description></item>
            /// <item><description><b>18</b>: Object Storage Service (OSS)</description></item>
            /// <item><description><b>19</b>: PolarDB cloud-native relational database</description></item>
            /// <item><description><b>20</b>: ApsaraDB RDS for PostgreSQL database</description></item>
            /// <item><description><b>21</b>: Microservices DPI engine</description></item>
            /// <item><description><b>22</b>: File Storage NAS</description></item>
            /// <item><description><b>23</b>: Data Security Center</description></item>
            /// <item><description><b>24</b>: Elastic IP Address</description></item>
            /// <item><description><b>25</b>: EIAM</description></item>
            /// <item><description><b>26</b>: PolarDB-X</description></item>
            /// <item><description><b>27</b>: Elasticsearch</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("AssetType")]
            [Validation(Required=false)]
            public int? AssetType { get; set; }

            /// <summary>
            /// <para>The server vendor. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>0</b>: Alibaba Cloud asset</description></item>
            /// <item><description><b>1</b>: Non-cloud asset</description></item>
            /// <item><description><b>2</b>: IDC asset</description></item>
            /// <item><description><b>3</b>, <b>4</b>, <b>5</b>, <b>7</b>: Other cloud assets</description></item>
            /// <item><description><b>8</b>: Lightweight asset</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("Vendor")]
            [Validation(Required=false)]
            public int? Vendor { get; set; }

        }

        /// <summary>
        /// <para>The page number of the current page in a paging query. Default value: <b>1</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("CurrentPage")]
        [Validation(Required=false)]
        public int? CurrentPage { get; set; }

        /// <summary>
        /// <para>The list of asset data names.</para>
        /// </summary>
        [NameInMap("DataNames")]
        [Validation(Required=false)]
        public List<string> DataNames { get; set; }

        /// <summary>
        /// <para>The language of the request and response. Default value: <b>zh</b>. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>zh</b>: Chinese</description></item>
        /// <item><description><b>en</b>: English</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>zh</para>
        /// </summary>
        [NameInMap("Lang")]
        [Validation(Required=false)]
        public string Lang { get; set; }

        /// <summary>
        /// <para>The number of whitelist rules to return on each page in a paging query. Default value: <b>10</b>, which indicates that 10 whitelist rules are displayed on each page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The ID of the member accounts in the resource folder (Alibaba Cloud account).</para>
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

    }

}
