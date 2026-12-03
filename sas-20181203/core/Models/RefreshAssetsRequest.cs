// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class RefreshAssetsRequest : TeaModel {
        /// <summary>
        /// <para>The asset type for synchronization. Default value: <b>ecs</b>. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>cloud_product</b>: Cloud service</description></item>
        /// <item><description><b>ecs</b>: Server</description></item>
        /// <item><description><b>container_image</b>: Container image</description></item>
        /// <item><description><b>cloud_k8s</b>: Multi-cloud Kubernetes clusters and nodes. If you specify this value, you must also specify Vendor and ClientToken. The API only accepts asynchronous tasks. You can call the GetCloudK8sSyncTask operation to query the result.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>cloud_product</para>
        /// </summary>
        [NameInMap("AssetType")]
        [Validation(Required=false)]
        public string AssetType { get; set; }

        /// <summary>
        /// <para>The IDs of the authorization records. You can specify up to 1,000 IDs. This parameter is only used when AssetType is set to cloud_k8s. If you do not specify this parameter or specify an empty array, all available authorizations for the specified cloud provider under the current tenant are selected.</para>
        /// </summary>
        [NameInMap("AuthIds")]
        [Validation(Required=false)]
        public List<long?> AuthIds { get; set; }

        /// <summary>
        /// <para>The idempotency key that is 1 to 128 characters in length. This parameter is required when AssetType is set to cloud_k8s. For other asset types, this parameter is optional and validated by the backend based on specific conditions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cloud-k8s-sync-example-001</para>
        /// </summary>
        [NameInMap("ClientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>The subtype of the cloud service.</para>
        /// <remarks>
        /// <para>For more information about valid values, see the following list.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("CloudAssetSubType")]
        [Validation(Required=false)]
        public int? CloudAssetSubType { get; set; }

        /// <summary>
        /// <para>The type of the cloud service. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>0</b>: Elastic Compute Service (ECS) server</description></item>
        /// <item><description><b>1</b>: Server Load Balancer (SLB)</description></item>
        /// <item><description><b>3</b>: ApsaraDB RDS</description></item>
        /// <item><description><b>4</b>: ApsaraDB for MongoDB</description></item>
        /// <item><description><b>5</b>: Tair (Redis® OSS-Compatible)</description></item>
        /// <item><description><b>6</b>: Container Registry</description></item>
        /// <item><description><b>8</b>: Container Service for Kubernetes (ACK)</description></item>
        /// <item><description><b>9</b>: Virtual Private Cloud (VPC)</description></item>
        /// <item><description><b>11</b>: ActionTrail</description></item>
        /// <item><description><b>12</b>: Content Delivery Network (CDN)</description></item>
        /// <item><description><b>13</b>: SSL Certificates Service</description></item>
        /// <item><description><b>14</b>: Apsara DevOps</description></item>
        /// <item><description><b>15</b>: Resource Access Management (RAM)</description></item>
        /// <item><description><b>16</b>: Anti-DDoS</description></item>
        /// <item><description><b>17</b>: Web Application Firewall (WAF)</description></item>
        /// <item><description><b>18</b>: Object Storage Service (OSS)</description></item>
        /// <item><description><b>19</b>: PolarDB</description></item>
        /// <item><description><b>20</b>: ApsaraDB RDS for PostgreSQL</description></item>
        /// <item><description><b>21</b>: Microservices Engine (MSE)</description></item>
        /// <item><description><b>22</b>: Apsara File Storage NAS</description></item>
        /// <item><description><b>23</b>: Data Security Center (DSC)</description></item>
        /// <item><description><b>24</b>: Elastic IP Address (EIP)</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("CloudAssetType")]
        [Validation(Required=false)]
        public int? CloudAssetType { get; set; }

        /// <summary>
        /// <para>The locators of the cloud provider clusters. You can specify up to 1,000 locators. This parameter is only used when AssetType is set to cloud_k8s. If you do not specify this parameter or specify an empty array, it indicates full coverage of the region.</para>
        /// </summary>
        [NameInMap("ClusterIds")]
        [Validation(Required=false)]
        public List<string> ClusterIds { get; set; }

        /// <summary>
        /// <para>The ID of the Alibaba Cloud account that is one of the resource directory member accounts.</para>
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
        /// <para>The regions of the cloud provider. You can specify up to 1,000 regions. This parameter is only used when AssetType is set to cloud_k8s. If you do not specify this parameter or specify an empty array, the regions are expanded by using the region API.</para>
        /// </summary>
        [NameInMap("ScopeIds")]
        [Validation(Required=false)]
        public List<string> ScopeIds { get; set; }

        /// <summary>
        /// <para>The cloud provider of the server. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>0</b>: Alibaba Cloud assets</description></item>
        /// <item><description><b>1</b>: Assets outside Alibaba Cloud</description></item>
        /// <item><description><b>2</b>: IDC assets</description></item>
        /// <item><description><b>3</b>, <b>4</b>, <b>5</b>, and <b>7</b>: Assets on other cloud platforms</description></item>
        /// <item><description><b>8</b>: Simple Application Server assets</description></item>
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
