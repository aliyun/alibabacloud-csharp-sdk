// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Pai_dlc20201203.Models
{
    public class PaiDashboard : TeaModel {
        /// <summary>
        /// <para>The ID of the managed Dashboard instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>pdb0123456789abc</para>
        /// </summary>
        [NameInMap("DashboardId")]
        [Validation(Required=false)]
        public string DashboardId { get; set; }

        /// <summary>
        /// <para>The user-specified name of the instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>training-dashboard</para>
        /// </summary>
        [NameInMap("DisplayName")]
        [Validation(Required=false)]
        public string DisplayName { get; set; }

        /// <summary>
        /// <para>Specifies whether to request enabling public network write access. This does not mean that the public network endpoint is ready.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("EnablePublicIngest")]
        [Validation(Required=false)]
        public bool? EnablePublicIngest { get; set; }

        /// <summary>
        /// <para>The reason for the instance operation or resource preparation failure. This is returned only when a failure occurs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Insufficient quota</para>
        /// </summary>
        [NameInMap("FailureReason")]
        [Validation(Required=false)]
        public string FailureReason { get; set; }

        /// <summary>
        /// <para>The server-side import path whitelist. Whitelist details are returned only by GetPaiDashboard. An empty array disables path import.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;/mnt/imports/a1b2c3d4e5f6/experiments/2026&quot;]</para>
        /// </summary>
        [NameInMap("ImportAllowlist")]
        [Validation(Required=false)]
        public List<string> ImportAllowlist { get; set; }

        /// <summary>
        /// <para>The reason why the import configuration is incomplete or rolled back.</para>
        /// 
        /// <b>Example:</b>
        /// <para>The imported dataset version is not published yet.</para>
        /// </summary>
        [NameInMap("ImportFailureReason")]
        [Validation(Required=false)]
        public string ImportFailureReason { get; set; }

        /// <summary>
        /// <para>The import mount summary, including the count, storage type, and publish status.</para>
        /// </summary>
        [NameInMap("ImportMountSummary")]
        [Validation(Required=false)]
        public PaiDashboardImportMountSummary ImportMountSummary { get; set; }

        /// <summary>
        /// <para>The read-only mounts and container paths. Mount details are returned only by GetPaiDashboard.</para>
        /// </summary>
        [NameInMap("ImportMounts")]
        [Validation(Required=false)]
        public List<PaiDashboardImportMount> ImportMounts { get; set; }

        /// <summary>
        /// <para>The import configuration status. A value of Published indicates that the configuration has been published to the workload.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Published</para>
        /// </summary>
        [NameInMap("ImportStatus")]
        [Validation(Required=false)]
        public string ImportStatus { get; set; }

        /// <summary>
        /// <para>The ID of the NAS data source used for persistence in the workspace.</para>
        /// 
        /// <b>Example:</b>
        /// <para>d-nasexample</para>
        /// </summary>
        [NameInMap("NasDataSourceId")]
        [Validation(Required=false)]
        public string NasDataSourceId { get; set; }

        /// <summary>
        /// <para>The absolute subdirectory in NAS dedicated to the instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>/dashboards/training-dashboard</para>
        /// </summary>
        [NameInMap("NasPath")]
        [Validation(Required=false)]
        public string NasPath { get; set; }

        /// <summary>
        /// <para>The direct mount URI for the home directory. This is returned by GetPaiDashboard when URI direct mounting is used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>nas://0b7974854d.cn-hangzhou/training/</para>
        /// </summary>
        [NameInMap("NasUri")]
        [Validation(Required=false)]
        public string NasUri { get; set; }

        /// <summary>
        /// <para>The resource configuration for a single pod.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;Cpu&quot;:2,&quot;MemoryGiB&quot;:4,&quot;Gpu&quot;:0}</para>
        /// </summary>
        [NameInMap("PodResources")]
        [Validation(Required=false)]
        public PaiDashboardPodResources PodResources { get; set; }

        /// <summary>
        /// <para>The quota queue priority of the Dashboard. Valid values: 1 to 9. Default value: 9.</para>
        /// 
        /// <b>Example:</b>
        /// <para>9</para>
        /// </summary>
        [NameInMap("Priority")]
        [Validation(Required=false)]
        public int? Priority { get; set; }

        /// <summary>
        /// <para>The private IP address of the current instance in the user VPC. This may change when the pod is rebuilt.</para>
        /// 
        /// <b>Example:</b>
        /// <para>192.0.2.10</para>
        /// </summary>
        [NameInMap("PrivateIp")]
        [Validation(Required=false)]
        public string PrivateIp { get; set; }

        /// <summary>
        /// <para>The ID of the elastic IP address (EIP) in NAT mode.</para>
        /// 
        /// <b>Example:</b>
        /// <para>eip-bp1example</para>
        /// </summary>
        [NameInMap("PublicEipId")]
        [Validation(Required=false)]
        public string PublicEipId { get; set; }

        /// <summary>
        /// <para>The ID of the configured NAT gateway or public NLB.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ngw-bp1example</para>
        /// </summary>
        [NameInMap("PublicGatewayId")]
        [Validation(Required=false)]
        public string PublicGatewayId { get; set; }

        /// <summary>
        /// <para>The public network access method, which can be NAT or NLB. Default value: NLB.</para>
        /// 
        /// <b>Example:</b>
        /// <para>NAT</para>
        /// </summary>
        [NameInMap("PublicGatewayType")]
        [Validation(Required=false)]
        public string PublicGatewayType { get; set; }

        /// <summary>
        /// <para>The verified public network forwarding endpoint, which can be the public IP address of the NAT gateway or the NLB domain name. This is used for troubleshooting.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sdk.example.com</para>
        /// </summary>
        [NameInMap("PublicIngestEndpoint")]
        [Validation(Required=false)]
        public string PublicIngestEndpoint { get; set; }

        /// <summary>
        /// <para>The effective public network access port, including the automatically allocated port.</para>
        /// 
        /// <b>Example:</b>
        /// <para>32097</para>
        /// </summary>
        [NameInMap("PublicIngestPort")]
        [Validation(Required=false)]
        public int? PublicIngestPort { get; set; }

        /// <summary>
        /// <para>The supplementary description of the public network write status, which can be used to troubleshoot the cause of the not-ready state.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Listener is being prepared</para>
        /// </summary>
        [NameInMap("PublicIngestReason")]
        [Validation(Required=false)]
        public string PublicIngestReason { get; set; }

        /// <summary>
        /// <para>The public network write status. Valid values: Disabled, Pending, Invalid, and Ready.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Ready</para>
        /// </summary>
        [NameInMap("PublicIngestStatus")]
        [Validation(Required=false)]
        public string PublicIngestStatus { get; set; }

        /// <summary>
        /// <para>The full HTTPS URL for public network access. This is returned only when the public network listener, certificate, source restrictions, and routing are all ready.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="https://sdk.example.com:32097/">https://sdk.example.com:32097/</a></para>
        /// </summary>
        [NameInMap("PublicIngestUrl")]
        [Validation(Required=false)]
        public string PublicIngestUrl { get; set; }

        /// <summary>
        /// <para>The requested public port in the configuration. A value of 0 indicates automatic allocation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>32097</para>
        /// </summary>
        [NameInMap("PublicPort")]
        [Validation(Required=false)]
        public int? PublicPort { get; set; }

        /// <summary>
        /// <para>The ID of the quota used by the instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>quota-example01</para>
        /// </summary>
        [NameInMap("QuotaId")]
        [Validation(Required=false)]
        public string QuotaId { get; set; }

        /// <summary>
        /// <para>The configuration version of the instance. Obtain the latest value from the details before writing.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3</para>
        /// </summary>
        [NameInMap("Revision")]
        [Validation(Required=false)]
        public long? Revision { get; set; }

        /// <summary>
        /// <para>The listening port of the Dashboard SDK container. Default value: 8197.</para>
        /// 
        /// <b>Example:</b>
        /// <para>8197</para>
        /// </summary>
        [NameInMap("SdkPort")]
        [Validation(Required=false)]
        public int? SdkPort { get; set; }

        /// <summary>
        /// <para>The SDK service name. Default value: Dashboard SDK.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Dashboard SDK</para>
        /// </summary>
        [NameInMap("SdkServiceName")]
        [Validation(Required=false)]
        public string SdkServiceName { get; set; }

        /// <summary>
        /// <para>The ID of the security group used by the instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sg-bp1example</para>
        /// </summary>
        [NameInMap("SecurityGroupId")]
        [Validation(Required=false)]
        public string SecurityGroupId { get; set; }

        /// <summary>
        /// <para>The current lifecycle status of the instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Running</para>
        /// </summary>
        [NameInMap("Status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <para>The ID of the vSwitch used by the instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>vsw-bp1example</para>
        /// </summary>
        [NameInMap("VSwitchId")]
        [Validation(Required=false)]
        public string VSwitchId { get; set; }

        /// <summary>
        /// <para>The private DNS write URL for the Dashboard SDK. This is returned when the instance is running and the private DNS is ready, allowing SDKs in the user VPC to write data.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="http://pdb0123456789abc-sdk.pai.internal:8197">http://pdb0123456789abc-sdk.pai.internal:8197</a></para>
        /// </summary>
        [NameInMap("VpcDomainIngestUrl")]
        [Validation(Required=false)]
        public string VpcDomainIngestUrl { get; set; }

        /// <summary>
        /// <para>The ID of the virtual private cloud (VPC) to which the instance belongs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>vpc-bp1example</para>
        /// </summary>
        [NameInMap("VpcId")]
        [Validation(Required=false)]
        public string VpcId { get; set; }

        /// <summary>
        /// <para>The full HTTPS URL for VPC SDK write access.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="https://sdk-internal.example.com/">https://sdk-internal.example.com/</a></para>
        /// </summary>
        [NameInMap("VpcIngestUrl")]
        [Validation(Required=false)]
        public string VpcIngestUrl { get; set; }

        /// <summary>
        /// <para>The backend port of the PAI web proxy, which is not exposed to training clients.</para>
        /// 
        /// <b>Example:</b>
        /// <para>8196</para>
        /// </summary>
        [NameInMap("WebPort")]
        [Validation(Required=false)]
        public int? WebPort { get; set; }

        /// <summary>
        /// <para>The web URL that requires PAI logon and workspace authorization.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="https://dashboard.example.com/">https://dashboard.example.com/</a></para>
        /// </summary>
        [NameInMap("WebUrl")]
        [Validation(Required=false)]
        public string WebUrl { get; set; }

        /// <summary>
        /// <para>The ID of the workspace to which the instance belongs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>123456</para>
        /// </summary>
        [NameInMap("WorkspaceId")]
        [Validation(Required=false)]
        public string WorkspaceId { get; set; }

    }

}
