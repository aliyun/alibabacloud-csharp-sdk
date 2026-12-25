// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class GenerateK8sAccessInfoResponseBody : TeaModel {
        /// <summary>
        /// <para>The returned data.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public GenerateK8sAccessInfoResponseBodyData Data { get; set; }
        public class GenerateK8sAccessInfoResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The AliUid of the user.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1766185894104***</para>
            /// </summary>
            [NameInMap("AliUid")]
            [Validation(Required=false)]
            public long? AliUid { get; set; }

            /// <summary>
            /// <para>The Simple Log Service Logstore for audit logs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>audit-cf6baf6afa106eca665296fdf68b65bf</para>
            /// </summary>
            [NameInMap("AuditLogStore")]
            [Validation(Required=false)]
            public string AuditLogStore { get; set; }

            /// <summary>
            /// <para>The Simple Log Service project for audit logs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>k8s-log-custom-your-project-sd89ehaaa</para>
            /// </summary>
            [NameInMap("AuditProject")]
            [Validation(Required=false)]
            public string AuditProject { get; set; }

            /// <summary>
            /// <para>The region ID of the server.</para>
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
            /// <para>c8ca91e0907d94efaba7fb0827eb9****</para>
            /// </summary>
            [NameInMap("ClusterId")]
            [Validation(Required=false)]
            public string ClusterId { get; set; }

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
            /// <para>The CPU architecture, which can be ARM or x86 architecture. Examples:</para>
            /// <list type="bullet">
            /// <item><description><para>arm64</para>
            /// </description></item>
            /// <item><description><para>x86</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>x86</para>
            /// </summary>
            [NameInMap("CpuArch")]
            [Validation(Required=false)]
            public string CpuArch { get; set; }

            /// <summary>
            /// <para>The normalized deployment JSON snapshot, which includes the template version, profile, and declarative node selection expression.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;templateVersion&quot;:&quot;cloud-k8s-compat-v2&quot;,&quot;profileCodes&quot;:[&quot;EKS_STANDARD&quot;],&quot;nodeMatchExpressions&quot;:[{&quot;key&quot;:&quot;kubernetes.io/os&quot;,&quot;operator&quot;:&quot;In&quot;,&quot;values&quot;:[&quot;linux&quot;]}]}</para>
            /// </summary>
            [NameInMap("DeploymentConfig")]
            [Validation(Required=false)]
            public string DeploymentConfig { get; set; }

            /// <summary>
            /// <para>The expiration time, in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1804230578566</para>
            /// </summary>
            [NameInMap("ExpireDate")]
            [Validation(Required=false)]
            public long? ExpireDate { get; set; }

            /// <summary>
            /// <para>The ID of the server group.</para>
            /// 
            /// <b>Example:</b>
            /// <para>11618788</para>
            /// </summary>
            [NameInMap("GroupId")]
            [Validation(Required=false)]
            public string GroupId { get; set; }

            /// <summary>
            /// <para>The host group policy. Valid values:</para>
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
            /// <para>The installation key for the server.</para>
            /// 
            /// <b>Example:</b>
            /// <para>BC66185***</para>
            /// </summary>
            [NameInMap("InstallKey")]
            [Validation(Required=false)]
            public string InstallKey { get; set; }

            /// <summary>
            /// <para>The version of the installation policy. If this parameter is omitted, historical records maintain the v1 semantics.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cloud-k8s-install-v2</para>
            /// </summary>
            [NameInMap("InstallPolicyVersion")]
            [Validation(Required=false)]
            public string InstallPolicyVersion { get; set; }

            /// <summary>
            /// <para>The ID of the independent multi-cloud installation record. This ID does not replace the ClusterId.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("InstallationId")]
            [Validation(Required=false)]
            public long? InstallationId { get; set; }

        }

        /// <summary>
        /// <para>The unique identifier generated by Alibaba Cloud for the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>061955B2-BC40-589F-AF63-C40A901EE279</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the request is successful.</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
