// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class GenerateK8sAccessInfoRequest : TeaModel {
        /// <term><b>Obsolete</b></term>
        /// 
        /// <summary>
        /// <para><b>[Deprecated]</b> This parameter is deprecated and can be ignored.</para>
        /// 
        /// <b>Example:</b>
        /// <para>None</para>
        /// </summary>
        [NameInMap("AliyunYundunGatewayApiName")]
        [Validation(Required=false)]
        [Obsolete]
        public string AliyunYundunGatewayApiName { get; set; }

        /// <term><b>Obsolete</b></term>
        /// 
        /// <summary>
        /// <para><b>[Deprecated]</b> This parameter is deprecated and can be ignored.</para>
        /// 
        /// <b>Example:</b>
        /// <para>None</para>
        /// </summary>
        [NameInMap("AliyunYundunGatewayPopName")]
        [Validation(Required=false)]
        [Obsolete]
        public string AliyunYundunGatewayPopName { get; set; }

        /// <term><b>Obsolete</b></term>
        /// 
        /// <summary>
        /// <para><b>[Deprecated]</b> This parameter is deprecated and can be ignored.</para>
        /// 
        /// <b>Example:</b>
        /// <para>None</para>
        /// </summary>
        [NameInMap("AliyunYundunGatewayProjectName")]
        [Validation(Required=false)]
        [Obsolete]
        public string AliyunYundunGatewayProjectName { get; set; }

        /// <summary>
        /// <para>The SLS Logstore for the audit log.</para>
        /// 
        /// <b>Example:</b>
        /// <para>audit-cf6baf6afa106eca665296fdf68b65bf</para>
        /// </summary>
        [NameInMap("AuditLogStore")]
        [Validation(Required=false)]
        public string AuditLogStore { get; set; }

        /// <summary>
        /// <para>The Simple Log Service (SLS) project for the audit log.</para>
        /// 
        /// <b>Example:</b>
        /// <para>k8s-log-custom-huxintest1018-2</para>
        /// </summary>
        [NameInMap("AuditProject")]
        [Validation(Required=false)]
        public string AuditProject { get; set; }

        /// <summary>
        /// <para>The region of the audit log.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("AuditRegionId")]
        [Validation(Required=false)]
        public string AuditRegionId { get; set; }

        /// <summary>
        /// <para>The multi-cloud cluster ID generated and synchronized by the server. This parameter is optional. If provided, the cluster must belong to the current trusted tenant and remain valid.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cf3824769c85441b4bf3****</para>
        /// </summary>
        [NameInMap("ClusterId")]
        [Validation(Required=false)]
        public string ClusterId { get; set; }

        /// <summary>
        /// <para>The name of the Kubernetes cluster.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test</para>
        /// </summary>
        [NameInMap("ClusterName")]
        [Validation(Required=false)]
        public string ClusterName { get; set; }

        /// <summary>
        /// <para>The CPU architecture, which can be the ARM architecture or the x86 architecture.</para>
        /// 
        /// <b>Example:</b>
        /// <para>arm</para>
        /// </summary>
        [NameInMap("CpuArch")]
        [Validation(Required=false)]
        public string CpuArch { get; set; }

        /// <summary>
        /// <para>The expected deployment profiles. The server re-verifies the authorization, directory, and actual capabilities.</para>
        /// </summary>
        [NameInMap("DeploymentProfileCodes")]
        [Validation(Required=false)]
        public List<string> DeploymentProfileCodes { get; set; }

        /// <summary>
        /// <para>The expiration time for container access. The value is a UNIX timestamp in milliseconds.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1711951508388</para>
        /// </summary>
        [NameInMap("ExpireDate")]
        [Validation(Required=false)]
        public long? ExpireDate { get; set; }

        /// <summary>
        /// <para>The ID of the host group.</para>
        /// 
        /// <b>Example:</b>
        /// <para>11341690</para>
        /// </summary>
        [NameInMap("GroupId")]
        [Validation(Required=false)]
        public long? GroupId { get; set; }

        /// <summary>
        /// <para>The new multi-cloud policy cloud-k8s-install-v2. If this parameter is omitted, the historical behavior is retained.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cloud-k8s-install-v2</para>
        /// </summary>
        [NameInMap("InstallPolicyVersion")]
        [Validation(Required=false)]
        public string InstallPolicyVersion { get; set; }

        /// <summary>
        /// <para>The cloud asset provider. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>Tencent</b></description></item>
        /// <item><description><b>HUAWEICLOUD</b></description></item>
        /// <item><description><b>Azure</b></description></item>
        /// <item><description><b>AWS</b> </description></item>
        /// <item><description><b>Other cloud assets</b></description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Tencent</para>
        /// </summary>
        [NameInMap("Vendor")]
        [Validation(Required=false)]
        public string Vendor { get; set; }

    }

}
