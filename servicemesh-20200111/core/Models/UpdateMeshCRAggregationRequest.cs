// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Servicemesh20200111.Models
{
    public class UpdateMeshCRAggregationRequest : TeaModel {
        /// <summary>
        /// <para>When KubeAPI-based access to Istio resources is enabled, a component is installed in the data plane cluster. This parameter specifies the CPU resource limit for the component. Use the standard Kubernetes format for CPU resources.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("CPULimit")]
        [Validation(Required=false)]
        public string CPULimit { get; set; }

        /// <summary>
        /// <para>When KubeAPI-based access to Istio resources is enabled, a component is installed in the data plane cluster. This parameter specifies the CPU resource request for the component. Use the standard Kubernetes format for CPU resources.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("CPURequirement")]
        [Validation(Required=false)]
        public string CPURequirement { get; set; }

        /// <summary>
        /// <para>Specifies whether the data plane can access Istio resources in ASM using the KubeAPI. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><c>true</c>: Enable the feature.</para>
        /// </description></item>
        /// <item><description><para><c>false</c>: Disable the feature.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Enabled")]
        [Validation(Required=false)]
        public bool? Enabled { get; set; }

        /// <summary>
        /// <para>When KubeAPI-based access to Istio resources is enabled, a component is installed in the data plane cluster. This parameter specifies the memory resource limit for the component. Use the standard Kubernetes format for memory resources. 1 Mi is equivalent to 1024 KiB.</para>
        /// 
        /// <b>Example:</b>
        /// <para>500Mi</para>
        /// </summary>
        [NameInMap("MemoryLimit")]
        [Validation(Required=false)]
        public string MemoryLimit { get; set; }

        /// <summary>
        /// <para>When KubeAPI-based access to Istio resources is enabled, a component is installed in the data plane cluster. This parameter specifies the memory resource request for the component. Use the standard Kubernetes format for memory resources. 1 Mi is equivalent to 1024 KiB.</para>
        /// 
        /// <b>Example:</b>
        /// <para>500Mi</para>
        /// </summary>
        [NameInMap("MemoryRequirement")]
        [Validation(Required=false)]
        public string MemoryRequirement { get; set; }

        /// <summary>
        /// <para>The ID of the ASM instance.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>c08ba3fd1e6484b0f8cc1ad8fe10d****</para>
        /// </summary>
        [NameInMap("ServiceMeshId")]
        [Validation(Required=false)]
        public string ServiceMeshId { get; set; }

        /// <summary>
        /// <para>Specifies whether the data plane uses the public endpoint of the ASM API server to access Istio resources. This parameter applies only when KubeAPI-based access is enabled. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><c>true</c>: The data plane uses the public endpoint of the ASM API server to access Istio resources.</para>
        /// </description></item>
        /// <item><description><para><c>false</c>: The data plane uses the private endpoint of the ASM API server to access Istio resources.</para>
        /// </description></item>
        /// </list>
        /// <para>The default value is <c>false</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("UsePublicApiServer")]
        [Validation(Required=false)]
        public bool? UsePublicApiServer { get; set; }

    }

}
