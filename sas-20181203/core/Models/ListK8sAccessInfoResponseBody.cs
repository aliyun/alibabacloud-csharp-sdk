// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class ListK8sAccessInfoResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of Kubernetes access information.</para>
        /// </summary>
        [NameInMap("K8sAccessInfos")]
        [Validation(Required=false)]
        public List<ListK8sAccessInfoResponseBodyK8sAccessInfos> K8sAccessInfos { get; set; }
        public class ListK8sAccessInfoResponseBodyK8sAccessInfos : TeaModel {
            /// <summary>
            /// <para>The Alibaba Cloud account ID of the user.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1960721413485****</para>
            /// </summary>
            [NameInMap("AliUid")]
            [Validation(Required=false)]
            public long? AliUid { get; set; }

            /// <summary>
            /// <para>The Simple Log Service Logstore for audit logs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>audit-cf6baf6afa106eca665296fdf68b****</para>
            /// </summary>
            [NameInMap("AuditLogStore")]
            [Validation(Required=false)]
            public string AuditLogStore { get; set; }

            /// <summary>
            /// <para>The Simple Log Service project for audit logs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>k8s-log-custom-your-project-sd89eh****</para>
            /// </summary>
            [NameInMap("AuditProject")]
            [Validation(Required=false)]
            public string AuditProject { get; set; }

            /// <summary>
            /// <para>The ID of the region where the server is located.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-hangzhou</para>
            /// </summary>
            [NameInMap("AuditRegionId")]
            [Validation(Required=false)]
            public string AuditRegionId { get; set; }

            /// <summary>
            /// <para>The ID of the cluster.</para>
            /// 
            /// <b>Example:</b>
            /// <para>c0da5e4cb82a848c4a57c4dc9f49a****</para>
            /// </summary>
            [NameInMap("ClusterId")]
            [Validation(Required=false)]
            public string ClusterId { get; set; }

            /// <summary>
            /// <para>The name of the cluster.</para>
            /// 
            /// <b>Example:</b>
            /// <para>sas-test-cnnf</para>
            /// </summary>
            [NameInMap("ClusterName")]
            [Validation(Required=false)]
            public string ClusterName { get; set; }

            /// <summary>
            /// <para>The CPU architecture, which includes ARM architecture and x86 architecture.</para>
            /// 
            /// <b>Example:</b>
            /// <para>arm</para>
            /// </summary>
            [NameInMap("CpuArch")]
            [Validation(Required=false)]
            public string CpuArch { get; set; }

            /// <summary>
            /// <para>The canonicalized deployment JSON snapshot, which includes the template version, deployment form, and declarative node selection expressions.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;templateVersion&quot;:&quot;cloud-k8s-compat-v2&quot;,&quot;profileCodes&quot;:[&quot;EKS_STANDARD&quot;],&quot;nodeMatchExpressions&quot;:[{&quot;key&quot;:&quot;kubernetes.io/os&quot;,&quot;operator&quot;:&quot;In&quot;,&quot;values&quot;:[&quot;linux&quot;]}]}</para>
            /// </summary>
            [NameInMap("DeploymentConfig")]
            [Validation(Required=false)]
            public string DeploymentConfig { get; set; }

            /// <summary>
            /// <para>The expiration time. The value is a UNIX timestamp in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1690596321613</para>
            /// </summary>
            [NameInMap("ExpireDate")]
            [Validation(Required=false)]
            public long? ExpireDate { get; set; }

            /// <summary>
            /// <para>The ID of the server group.</para>
            /// 
            /// <b>Example:</b>
            /// <para>11088522</para>
            /// </summary>
            [NameInMap("GroupId")]
            [Validation(Required=false)]
            public string GroupId { get; set; }

            /// <summary>
            /// <para>The name of the server group.</para>
            /// 
            /// <b>Example:</b>
            /// <para>sas-demo-group</para>
            /// </summary>
            [NameInMap("GroupName")]
            [Validation(Required=false)]
            public string GroupName { get; set; }

            /// <summary>
            /// <para>The host grouping policy. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>ASSIGN_SELECTED_GROUP</b>: Uses the selected group.</description></item>
            /// <item><description><b>KEEP_EXISTING_DEFAULT_FOR_NEW</b>: Retains the existing group or uses the default group.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>KEEP_EXISTING_DEFAULT_FOR_NEW</para>
            /// </summary>
            [NameInMap("GroupPolicy")]
            [Validation(Required=false)]
            public string GroupPolicy { get; set; }

            /// <summary>
            /// <para>The unique ID of the access information.</para>
            /// 
            /// <b>Example:</b>
            /// <para>67070</para>
            /// </summary>
            [NameInMap("Id")]
            [Validation(Required=false)]
            public long? Id { get; set; }

            /// <summary>
            /// <para>The Kubernetes installation key.</para>
            /// 
            /// <b>Example:</b>
            /// <para>demo****installkey</para>
            /// </summary>
            [NameInMap("InstallKey")]
            [Validation(Required=false)]
            public string InstallKey { get; set; }

            /// <summary>
            /// <para>The version of the installation policy. By default, historical records maintain the v1 semantics.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cloud-k8s-install-v2</para>
            /// </summary>
            [NameInMap("InstallPolicyVersion")]
            [Validation(Required=false)]
            public string InstallPolicyVersion { get; set; }

            /// <summary>
            /// <para>The ID of the independent multi-cloud installation record. This ID does not replace ClusterId.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("InstallationId")]
            [Validation(Required=false)]
            public long? InstallationId { get; set; }

            /// <summary>
            /// <para>The vendor.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ALIYUN</para>
            /// </summary>
            [NameInMap("Vendor")]
            [Validation(Required=false)]
            public string Vendor { get; set; }

        }

        /// <summary>
        /// <para>The ID of the request. This ID is a unique identifier generated by Alibaba Cloud for the request and can be used to troubleshoot and locate issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0B48AB3C-84FC-424D-A01D-B9270EF46038</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
