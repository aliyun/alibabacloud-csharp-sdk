// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Pai_dlc20201203.Models
{
    public class PaiDashboard : TeaModel {
        /// <summary>
        /// <para>实例创建时间，采用 RFC 3339 格式</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-12-01T00:00:00Z</para>
        /// </summary>
        [NameInMap("CreationTime")]
        [Validation(Required=false)]
        public string CreationTime { get; set; }

        /// <summary>
        /// <para>实例创建人的用户 ID</para>
        /// 
        /// <b>Example:</b>
        /// <para>123456789</para>
        /// </summary>
        [NameInMap("CreatorId")]
        [Validation(Required=false)]
        public string CreatorId { get; set; }

        /// <summary>
        /// <para>托管 Dashboard 实例 ID</para>
        /// 
        /// <b>Example:</b>
        /// <para>pdb0123456789abc</para>
        /// </summary>
        [NameInMap("DashboardId")]
        [Validation(Required=false)]
        public string DashboardId { get; set; }

        /// <summary>
        /// <para>用户指定的实例名称</para>
        /// 
        /// <b>Example:</b>
        /// <para>training-dashboard</para>
        /// </summary>
        [NameInMap("DisplayName")]
        [Validation(Required=false)]
        public string DisplayName { get; set; }

        /// <summary>
        /// <para>是否申请开启公网写入；不等同于公网入口已就绪</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("EnablePublicIngest")]
        [Validation(Required=false)]
        public bool? EnablePublicIngest { get; set; }

        /// <summary>
        /// <para>实例操作或资源准备失败的原因，有失败时返回</para>
        /// 
        /// <b>Example:</b>
        /// <para>Insufficient quota</para>
        /// </summary>
        [NameInMap("FailureReason")]
        [Validation(Required=false)]
        public string FailureReason { get; set; }

        /// <summary>
        /// <para>仅 GetPaiDashboard 返回白名单明细。空数组关闭路径导入。</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;/mnt/imports/a1b2c3d4e5f6/experiments/2026&quot;]</para>
        /// </summary>
        [NameInMap("ImportAllowlist")]
        [Validation(Required=false)]
        public List<string> ImportAllowlist { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>The imported dataset version is not published yet.</para>
        /// </summary>
        [NameInMap("ImportFailureReason")]
        [Validation(Required=false)]
        public string ImportFailureReason { get; set; }

        /// <summary>
        /// <para>包含数量、存储类型和发布状态。</para>
        /// </summary>
        [NameInMap("ImportMountSummary")]
        [Validation(Required=false)]
        public PaiDashboardImportMountSummary ImportMountSummary { get; set; }

        /// <summary>
        /// <para>仅 GetPaiDashboard 返回挂载明细。</para>
        /// </summary>
        [NameInMap("ImportMounts")]
        [Validation(Required=false)]
        public List<PaiDashboardImportMount> ImportMounts { get; set; }

        /// <summary>
        /// <para>Published 表示配置已向工作负载发布。</para>
        /// 
        /// <b>Example:</b>
        /// <para>Published</para>
        /// </summary>
        [NameInMap("ImportStatus")]
        [Validation(Required=false)]
        public string ImportStatus { get; set; }

        /// <summary>
        /// <para>列表中的实例记录更新时间，采用 RFC 3339 格式</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-12-21T00:00:00Z</para>
        /// </summary>
        [NameInMap("ModifiedTime")]
        [Validation(Required=false)]
        public string ModifiedTime { get; set; }

        /// <summary>
        /// <para>工作空间内用于持久化的 NAS 数据源 ID</para>
        /// 
        /// <b>Example:</b>
        /// <para>d-nasexample</para>
        /// </summary>
        [NameInMap("NasDataSourceId")]
        [Validation(Required=false)]
        public string NasDataSourceId { get; set; }

        /// <summary>
        /// <para>NAS 内专供该实例使用的绝对子目录</para>
        /// 
        /// <b>Example:</b>
        /// <para>/dashboards/training-dashboard</para>
        /// </summary>
        [NameInMap("NasPath")]
        [Validation(Required=false)]
        public string NasPath { get; set; }

        /// <summary>
        /// <para>主目录使用 URI 直挂时，由 GetPaiDashboard 返回。</para>
        /// 
        /// <b>Example:</b>
        /// <para>nas://0b7974854d.cn-hangzhou/training/</para>
        /// </summary>
        [NameInMap("NasUri")]
        [Validation(Required=false)]
        public string NasUri { get; set; }

        /// <summary>
        /// <para>单个 Pod 的资源配置</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;Cpu&quot;:2,&quot;MemoryGiB&quot;:4,&quot;Gpu&quot;:0}</para>
        /// </summary>
        [NameInMap("PodResources")]
        [Validation(Required=false)]
        public PaiDashboardPodResources PodResources { get; set; }

        /// <summary>
        /// <para>Dashboard 的 Quota 队列优先级，取值 1–9。未设置的实例使用 9。</para>
        /// 
        /// <b>Example:</b>
        /// <para>9</para>
        /// </summary>
        [NameInMap("Priority")]
        [Validation(Required=false)]
        public int? Priority { get; set; }

        /// <summary>
        /// <para>当前实例用户 VPC 网卡 IP，可随 Pod 重建变化</para>
        /// 
        /// <b>Example:</b>
        /// <para>192.0.2.10</para>
        /// </summary>
        [NameInMap("PrivateIp")]
        [Validation(Required=false)]
        public string PrivateIp { get; set; }

        /// <summary>
        /// <para>NAT 模式下的弹性公网 IP ID</para>
        /// 
        /// <b>Example:</b>
        /// <para>eip-bp1example</para>
        /// </summary>
        [NameInMap("PublicEipId")]
        [Validation(Required=false)]
        public string PublicEipId { get; set; }

        /// <summary>
        /// <para>配置的 NAT 网关或公网 NLB ID</para>
        /// 
        /// <b>Example:</b>
        /// <para>ngw-bp1example</para>
        /// </summary>
        [NameInMap("PublicGatewayId")]
        [Validation(Required=false)]
        public string PublicGatewayId { get; set; }

        /// <summary>
        /// <para>公网接入方式 NAT 或 NLB，未配置时默认为 NLB</para>
        /// 
        /// <b>Example:</b>
        /// <para>NAT</para>
        /// </summary>
        [NameInMap("PublicGatewayType")]
        [Validation(Required=false)]
        public string PublicGatewayType { get; set; }

        /// <summary>
        /// <para>已验证的公网转发地址：NAT 公网 IP 或 NLB 域名，供排查使用</para>
        /// 
        /// <b>Example:</b>
        /// <para>sdk.example.com</para>
        /// </summary>
        [NameInMap("PublicIngestEndpoint")]
        [Validation(Required=false)]
        public string PublicIngestEndpoint { get; set; }

        /// <summary>
        /// <para>已生效的实际公网访问端口，包含自动分配结果</para>
        /// 
        /// <b>Example:</b>
        /// <para>32097</para>
        /// </summary>
        [NameInMap("PublicIngestPort")]
        [Validation(Required=false)]
        public int? PublicIngestPort { get; set; }

        /// <summary>
        /// <para>公网写入状态的补充说明，可用于定位未就绪原因</para>
        /// 
        /// <b>Example:</b>
        /// <para>Listener is being prepared</para>
        /// </summary>
        [NameInMap("PublicIngestReason")]
        [Validation(Required=false)]
        public string PublicIngestReason { get; set; }

        /// <summary>
        /// <para>公网写入状态：Disabled、Pending、Invalid 或 Ready</para>
        /// 
        /// <b>Example:</b>
        /// <para>Ready</para>
        /// </summary>
        [NameInMap("PublicIngestStatus")]
        [Validation(Required=false)]
        public string PublicIngestStatus { get; set; }

        /// <summary>
        /// <para>仅当公网监听、证书、来源限制和路由均就绪时返回完整 HTTPS 地址</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="https://sdk.example.com:32097/">https://sdk.example.com:32097/</a></para>
        /// </summary>
        [NameInMap("PublicIngestUrl")]
        [Validation(Required=false)]
        public string PublicIngestUrl { get; set; }

        /// <summary>
        /// <para>配置中要求的公网端口，0 表示自动分配</para>
        /// 
        /// <b>Example:</b>
        /// <para>32097</para>
        /// </summary>
        [NameInMap("PublicPort")]
        [Validation(Required=false)]
        public int? PublicPort { get; set; }

        /// <summary>
        /// <para>实例使用的 quota ID</para>
        /// 
        /// <b>Example:</b>
        /// <para>quota-example01</para>
        /// </summary>
        [NameInMap("QuotaId")]
        [Validation(Required=false)]
        public string QuotaId { get; set; }

        /// <summary>
        /// <para>实例配置版本，写入前从详情获取最新值</para>
        /// 
        /// <b>Example:</b>
        /// <para>3</para>
        /// </summary>
        [NameInMap("Revision")]
        [Validation(Required=false)]
        public long? Revision { get; set; }

        /// <summary>
        /// <para>Dashboard SDK 容器监听端口，默认 8197</para>
        /// 
        /// <b>Example:</b>
        /// <para>8197</para>
        /// </summary>
        [NameInMap("SdkPort")]
        [Validation(Required=false)]
        public int? SdkPort { get; set; }

        /// <summary>
        /// <para>SDK 服务名称，默认 Dashboard SDK</para>
        /// 
        /// <b>Example:</b>
        /// <para>Dashboard SDK</para>
        /// </summary>
        [NameInMap("SdkServiceName")]
        [Validation(Required=false)]
        public string SdkServiceName { get; set; }

        /// <summary>
        /// <para>实例使用的安全组 ID</para>
        /// 
        /// <b>Example:</b>
        /// <para>sg-bp1example</para>
        /// </summary>
        [NameInMap("SecurityGroupId")]
        [Validation(Required=false)]
        public string SecurityGroupId { get; set; }

        /// <summary>
        /// <para>实例当前的生命周期状态</para>
        /// 
        /// <b>Example:</b>
        /// <para>Running</para>
        /// </summary>
        [NameInMap("Status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <para>实例使用的交换机 ID</para>
        /// 
        /// <b>Example:</b>
        /// <para>vsw-bp1example</para>
        /// </summary>
        [NameInMap("VSwitchId")]
        [Validation(Required=false)]
        public string VSwitchId { get; set; }

        /// <summary>
        /// <para>实例运行且私网 DNS 就绪时返回，供用户 VPC 内的 SDK 写入数据。</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="http://pdb0123456789abc-sdk.pai.internal:8197">http://pdb0123456789abc-sdk.pai.internal:8197</a></para>
        /// </summary>
        [NameInMap("VpcDomainIngestUrl")]
        [Validation(Required=false)]
        public string VpcDomainIngestUrl { get; set; }

        /// <summary>
        /// <para>实例所属专有网络 ID</para>
        /// 
        /// <b>Example:</b>
        /// <para>vpc-bp1example</para>
        /// </summary>
        [NameInMap("VpcId")]
        [Validation(Required=false)]
        public string VpcId { get; set; }

        /// <summary>
        /// <para>VPC SDK 写入的完整 HTTPS 地址</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="https://sdk-internal.example.com/">https://sdk-internal.example.com/</a></para>
        /// </summary>
        [NameInMap("VpcIngestUrl")]
        [Validation(Required=false)]
        public string VpcIngestUrl { get; set; }

        /// <summary>
        /// <para>PAI 网页代理的后端端口，不对训练客户端暴露</para>
        /// 
        /// <b>Example:</b>
        /// <para>8196</para>
        /// </summary>
        [NameInMap("WebPort")]
        [Validation(Required=false)]
        public int? WebPort { get; set; }

        /// <summary>
        /// <para>需要 PAI 登录和工作空间授权的网页地址</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="https://dashboard.example.com/">https://dashboard.example.com/</a></para>
        /// </summary>
        [NameInMap("WebUrl")]
        [Validation(Required=false)]
        public string WebUrl { get; set; }

        /// <summary>
        /// <para>实例所属工作空间 ID</para>
        /// 
        /// <b>Example:</b>
        /// <para>123456</para>
        /// </summary>
        [NameInMap("WorkspaceId")]
        [Validation(Required=false)]
        public string WorkspaceId { get; set; }

    }

}
