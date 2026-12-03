// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class DescribeGroupedContainerInstancesResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of container assets returned.</para>
        /// </summary>
        [NameInMap("GroupedContainerInstanceList")]
        [Validation(Required=false)]
        public List<DescribeGroupedContainerInstancesResponseBodyGroupedContainerInstanceList> GroupedContainerInstanceList { get; set; }
        public class DescribeGroupedContainerInstancesResponseBodyGroupedContainerInstanceList : TeaModel {
            /// <summary>
            /// <para>The list of node deployment profiles verified by the server.</para>
            /// </summary>
            [NameInMap("AgentDeploymentProfiles")]
            [Validation(Required=false)]
            public List<string> AgentDeploymentProfiles { get; set; }

            /// <summary>
            /// <para>The client detection status. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>NOT_INSTALLED</b>: Not installed.</description></item>
            /// <item><description><b>DETECTED</b>: Client detected.</description></item>
            /// <item><description><b>UNKNOWN</b>: Unknown.</description></item>
            /// <item><description><b>UNSUPPORTED</b>: Not supported.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>DETECTED</para>
            /// </summary>
            [NameInMap("AgentInstallState")]
            [Validation(Required=false)]
            public string AgentInstallState { get; set; }

            /// <summary>
            /// <para>Specifies whether the current version meets the verifiable agent deployment conditions.</para>
            /// </summary>
            [NameInMap("AgentInstallSupported")]
            [Validation(Required=false)]
            public bool? AgentInstallSupported { get; set; }

            /// <summary>
            /// <para>The number of alerts generated for the current pod, application, namespace, or cluster.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("AlarmCount")]
            [Validation(Required=false)]
            public int? AlarmCount { get; set; }

            /// <summary>
            /// <para>The name of the application.</para>
            /// 
            /// <b>Example:</b>
            /// <para>oss-liveness-probe</para>
            /// </summary>
            [NameInMap("AppName")]
            [Validation(Required=false)]
            public string AppName { get; set; }

            /// <summary>
            /// <para>The audit status. For multi-cloud managed clusters, the value is <b>UNSUPPORTED</b> in the current phase. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>DISABLED</b>: Disabled.</description></item>
            /// <item><description><b>SYNC_SUCCEEDED</b>: Synchronization succeeded.</description></item>
            /// <item><description><b>SYNC_FAILED</b>: Synchronization failed.</description></item>
            /// <item><description><b>UNSUPPORTED</b>: Not supported.</description></item>
            /// <item><description><b>UNKNOWN</b>: Unknown.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>UNSUPPORTED</para>
            /// </summary>
            [NameInMap("AuditLogStatus")]
            [Validation(Required=false)]
            public string AuditLogStatus { get; set; }

            /// <summary>
            /// <para>The audit capability. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>SUPPORTED</b>: Supported.</description></item>
            /// <item><description><b>UNSUPPORTED_CURRENT_PHASE</b>: Not supported in the current phase.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>UNSUPPORTED_CURRENT_PHASE</para>
            /// </summary>
            [NameInMap("AuditLogSupport")]
            [Validation(Required=false)]
            public string AuditLogSupport { get; set; }

            /// <summary>
            /// <para>The ID of the cluster.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cf3824769c85441b4bf3****</para>
            /// </summary>
            [NameInMap("ClusterId")]
            [Validation(Required=false)]
            public string ClusterId { get; set; }

            /// <summary>
            /// <para>The display category of the cluster. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>MANAGED</b>: Managed cluster.</description></item>
            /// <item><description><b>SELF_MANAGED</b>: Self-managed cluster.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>MANAGED</para>
            /// </summary>
            [NameInMap("ClusterKind")]
            [Validation(Required=false)]
            public string ClusterKind { get; set; }

            /// <summary>
            /// <para>The name of the cluster.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test</para>
            /// </summary>
            [NameInMap("ClusterName")]
            [Validation(Required=false)]
            public string ClusterName { get; set; }

            /// <summary>
            /// <para>The cluster product. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>ACK</b>: Container Service for Kubernetes (ACK).</description></item>
            /// <item><description><b>EKS</b>: Amazon Elastic Kubernetes Service (EKS).</description></item>
            /// <item><description><b>AKS</b>: Azure Kubernetes Service (AKS).</description></item>
            /// <item><description><b>GKE</b>: Google Kubernetes Engine (GKE).</description></item>
            /// <item><description><b>TKE</b>: Tencent Kubernetes Engine (TKE).</description></item>
            /// <item><description><b>VKE</b>: Volcengine Kubernetes Engine (VKE).</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>EKS</para>
            /// </summary>
            [NameInMap("ClusterProduct")]
            [Validation(Required=false)]
            public string ClusterProduct { get; set; }

            /// <summary>
            /// <para>The type of the cluster. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>Kubernetes</b>: Dedicated Kubernetes cluster.</description></item>
            /// <item><description><b>ManagedKubernetes</b>: Standard managed cluster (edge cluster).</description></item>
            /// <item><description><b>Ask</b>: Standard serverless cluster.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>ManagedKubernetes</para>
            /// </summary>
            [NameInMap("ClusterType")]
            [Validation(Required=false)]
            public string ClusterType { get; set; }

            /// <summary>
            /// <para>The timestamp when the cluster was created. Unit: milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1600076893000</para>
            /// </summary>
            [NameInMap("CreateTime")]
            [Validation(Required=false)]
            public long? CreateTime { get; set; }

            /// <summary>
            /// <para>The running status of the cluster. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>running</b>: The cluster is running.</description></item>
            /// <item><description><b>stopped</b>: The cluster is stopped.</description></item>
            /// <item><description><b>deleted</b>: The cluster is deleted.</description></item>
            /// <item><description><b>delete_failed</b>: The cluster failed to be deleted.</description></item>
            /// <item><description><b>failed</b>: The cluster failed to be created.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>running</para>
            /// </summary>
            [NameInMap("CusterState")]
            [Validation(Required=false)]
            public string CusterState { get; set; }

            /// <summary>
            /// <para>The total number of baselines detected in the current pod, application, namespace, or cluster.</para>
            /// 
            /// <b>Example:</b>
            /// <para>20</para>
            /// </summary>
            [NameInMap("HcCount")]
            [Validation(Required=false)]
            public int? HcCount { get; set; }

            /// <summary>
            /// <para>The number of unique host UUIDs in the union of hosts associated with the trusted cloud and the agent.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("HostCount")]
            [Validation(Required=false)]
            public int? HostCount { get; set; }

            /// <summary>
            /// <para>The IP address of the host in the container cluster.</para>
            /// 
            /// <b>Example:</b>
            /// <para>172.114.XX.XX</para>
            /// </summary>
            [NameInMap("HostIp")]
            [Validation(Required=false)]
            public string HostIp { get; set; }

            /// <summary>
            /// <para>The container image.</para>
            /// 
            /// <b>Example:</b>
            /// <para>registry-vpc.ap-southeast-5.aliyuncs.com/log-service-release/sls-connector:1.1.77</para>
            /// </summary>
            [NameInMap("Image")]
            [Validation(Required=false)]
            public string Image { get; set; }

            /// <summary>
            /// <para>The digest value of the image.</para>
            /// 
            /// <b>Example:</b>
            /// <para>58e58c013f70bbfde140c8a55c1078074b3483479428d4069aa946827fd566cf</para>
            /// </summary>
            [NameInMap("ImageDigest")]
            [Validation(Required=false)]
            public string ImageDigest { get; set; }

            /// <summary>
            /// <para>The name of the image repository.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test-003</para>
            /// </summary>
            [NameInMap("ImageRepoName")]
            [Validation(Required=false)]
            public string ImageRepoName { get; set; }

            /// <summary>
            /// <para>The namespace of the image repository.</para>
            /// 
            /// <b>Example:</b>
            /// <para>name001</para>
            /// </summary>
            [NameInMap("ImageRepoNamespace")]
            [Validation(Required=false)]
            public string ImageRepoNamespace { get; set; }

            /// <summary>
            /// <para>The tag of the image repository.</para>
            /// 
            /// <b>Example:</b>
            /// <para>dev-20220512-2</para>
            /// </summary>
            [NameInMap("ImageRepoTag")]
            [Validation(Required=false)]
            public string ImageRepoTag { get; set; }

            /// <summary>
            /// <para>The UUID of the image.</para>
            /// 
            /// <b>Example:</b>
            /// <para>e4bdec1d9ba7e0967111a7ea467c****</para>
            /// </summary>
            [NameInMap("ImageUuid")]
            [Validation(Required=false)]
            public string ImageUuid { get; set; }

            /// <summary>
            /// <para>The reason why the agent cannot be installed or the deployment conditions are not verified. Credentials are not included.</para>
            /// 
            /// <b>Example:</b>
            /// <para>PROFILE_UNSUPPORTED</para>
            /// </summary>
            [NameInMap("InstallUnsupportedReason")]
            [Validation(Required=false)]
            public string InstallUnsupportedReason { get; set; }

            /// <summary>
            /// <para>The number of hosts that have trusted client evidence. If the number is unknown, the value is empty.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("InstalledHostCount")]
            [Validation(Required=false)]
            public int? InstalledHostCount { get; set; }

            /// <summary>
            /// <para>The number of pods, applications, clusters, or namespaces returned.</para>
            /// 
            /// <b>Example:</b>
            /// <para>9</para>
            /// </summary>
            [NameInMap("InstanceCount")]
            [Validation(Required=false)]
            public int? InstanceCount { get; set; }

            /// <summary>
            /// <para>The ID of the server instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>i-8vb9ul5xec4tua4q****</para>
            /// </summary>
            [NameInMap("InstanceId")]
            [Validation(Required=false)]
            public string InstanceId { get; set; }

            /// <summary>
            /// <para>The namespace of the cluster.</para>
            /// 
            /// <b>Example:</b>
            /// <para>kube-system</para>
            /// </summary>
            [NameInMap("Namespace")]
            [Validation(Required=false)]
            public string Namespace { get; set; }

            /// <summary>
            /// <para>The number of independent cloud node directories. This does not represent the number of hosts or clients.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("NodeCount")]
            [Validation(Required=false)]
            public int? NodeCount { get; set; }

            /// <summary>
            /// <para>The name of the pod.</para>
            /// 
            /// <b>Example:</b>
            /// <para>csi-plugin-2n****</para>
            /// </summary>
            [NameInMap("Pod")]
            [Validation(Required=false)]
            public string Pod { get; set; }

            /// <summary>
            /// <para>The IP address of the pod.</para>
            /// 
            /// <b>Example:</b>
            /// <para>172.114.XX.XX</para>
            /// </summary>
            [NameInMap("PodIp")]
            [Validation(Required=false)]
            public string PodIp { get; set; }

            /// <summary>
            /// <para>The stable account, subscription, or project identifier of the vendor. Credentials are not included.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1234567890**</para>
            /// </summary>
            [NameInMap("ProviderAccountId")]
            [Validation(Required=false)]
            public string ProviderAccountId { get; set; }

            /// <summary>
            /// <para>The complete cluster resource identifier of the vendor.</para>
            /// 
            /// <b>Example:</b>
            /// <para>arn:aws-cn:eks:cn-north-1:1234567890**:cluster/example-cluster</para>
            /// </summary>
            [NameInMap("ProviderClusterId")]
            [Validation(Required=false)]
            public string ProviderClusterId { get; set; }

            /// <summary>
            /// <para>The actual time when the cluster was created in the cloud. The value is a UNIX timestamp in milliseconds in UTC. If the time is unknown, the value is empty.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1735689600000</para>
            /// </summary>
            [NameInMap("ProviderCreatedAt")]
            [Validation(Required=false)]
            public long? ProviderCreatedAt { get; set; }

            /// <summary>
            /// <para>The region of the cloud vendor. This is different from the public RegionId of POP.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-north-1</para>
            /// </summary>
            [NameInMap("ProviderRegionId")]
            [Validation(Required=false)]
            public string ProviderRegionId { get; set; }

            /// <summary>
            /// <para>The region ID of the instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-hangzhou</para>
            /// </summary>
            [NameInMap("RegionId")]
            [Validation(Required=false)]
            public string RegionId { get; set; }

            /// <summary>
            /// <para>The risk assessment status. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>ASSESSED</b>: Assessed.</description></item>
            /// <item><description><b>UNKNOWN</b>: Unknown.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>UNKNOWN</para>
            /// </summary>
            [NameInMap("RiskAssessmentState")]
            [Validation(Required=false)]
            public string RiskAssessmentState { get; set; }

            /// <summary>
            /// <para>The number of at-risk instances.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("RiskInstanceCount")]
            [Validation(Required=false)]
            public int? RiskInstanceCount { get; set; }

            /// <summary>
            /// <para>The risk level. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>high</b>: High risk.</description></item>
            /// <item><description><b>medium</b>: Medium risk.</description></item>
            /// <item><description><b>low</b>: Low risk.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>low</para>
            /// </summary>
            [NameInMap("RiskLevel")]
            [Validation(Required=false)]
            public string RiskLevel { get; set; }

            /// <summary>
            /// <para>The risk status. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>NO</b>: No risk.</description></item>
            /// <item><description><b>YES</b>: Risk exists.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>NO</para>
            /// </summary>
            [NameInMap("RiskStatus")]
            [Validation(Required=false)]
            public string RiskStatus { get; set; }

            /// <summary>
            /// <para>The source of the cluster. The value is not inferred based on the host vendor. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>ACK</b>: ACK cluster.</description></item>
            /// <item><description><b>SELF_MANAGED</b>: Self-managed cluster.</description></item>
            /// <item><description><b>MULTICLOUD</b>: Multi-cloud cluster.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>MULTICLOUD</para>
            /// </summary>
            [NameInMap("SourceType")]
            [Validation(Required=false)]
            public string SourceType { get; set; }

            /// <summary>
            /// <para>Specifies whether log audit synchronization is enabled for the cluster. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>0</b>: Disabled.</description></item>
            /// <item><description><b>1</b>: Enabled.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("SyncOpen")]
            [Validation(Required=false)]
            public int? SyncOpen { get; set; }

            /// <summary>
            /// <para>The log audit synchronization status of the cluster. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>0</b>: Synchronization failed.</description></item>
            /// <item><description><b>1</b>: Synchronization succeeded.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("SyncStatus")]
            [Validation(Required=false)]
            public int? SyncStatus { get; set; }

            /// <summary>
            /// <para>The identifier of the cloud vendor. For multi-cloud clusters, the original identifier is used.</para>
            /// 
            /// <b>Example:</b>
            /// <para>7</para>
            /// </summary>
            [NameInMap("Vendor")]
            [Validation(Required=false)]
            public int? Vendor { get; set; }

            /// <summary>
            /// <para>The number of vulnerabilities detected in the current pod, application, namespace, or cluster.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("VulCount")]
            [Validation(Required=false)]
            public int? VulCount { get; set; }

        }

        /// <summary>
        /// <para>The pagination information.</para>
        /// </summary>
        [NameInMap("PageInfo")]
        [Validation(Required=false)]
        public DescribeGroupedContainerInstancesResponseBodyPageInfo PageInfo { get; set; }
        public class DescribeGroupedContainerInstancesResponseBodyPageInfo : TeaModel {
            /// <summary>
            /// <para>The number of container assets displayed on the current page in a paging query.</para>
            /// 
            /// <b>Example:</b>
            /// <para>20</para>
            /// </summary>
            [NameInMap("Count")]
            [Validation(Required=false)]
            public int? Count { get; set; }

            /// <summary>
            /// <para>The page number of the current page in a paging query.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("CurrentPage")]
            [Validation(Required=false)]
            public int? CurrentPage { get; set; }

            /// <summary>
            /// <para>The number of container assets displayed per page in a paging query. Default value: <b>20</b>, which indicates that 20 container assets are displayed on each page.</para>
            /// 
            /// <b>Example:</b>
            /// <para>20</para>
            /// </summary>
            [NameInMap("PageSize")]
            [Validation(Required=false)]
            public int? PageSize { get; set; }

            /// <summary>
            /// <para>The total number of container assets returned.</para>
            /// 
            /// <b>Example:</b>
            /// <para>25</para>
            /// </summary>
            [NameInMap("TotalCount")]
            [Validation(Required=false)]
            public int? TotalCount { get; set; }

        }

        /// <summary>
        /// <para>The ID of the request. This unique identifier is generated by Alibaba Cloud for the request and can be used for troubleshooting.</para>
        /// 
        /// <b>Example:</b>
        /// <para>4E5BFDCF-B9DD-430D-9DA4-151BCB581C9D</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
