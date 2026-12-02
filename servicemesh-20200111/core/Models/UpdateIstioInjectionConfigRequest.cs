// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Servicemesh20200111.Models
{
    public class UpdateIstioInjectionConfigRequest : TeaModel {
        /// <summary>
        /// <para>The data plane mode of the namespace. This parameter is valid only if Ambient Mesh mode is enabled for the Service Mesh instance. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>ambient: Sets the data plane mode of the namespace to ambient.</para>
        /// </description></item>
        /// <item><description><para>sidecar: Sets the data plane mode of the namespace to sidecar.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>ambient</para>
        /// </summary>
        [NameInMap("DataPlaneMode")]
        [Validation(Required=false)]
        public string DataPlaneMode { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable automatic injection.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("EnableIstioInjection")]
        [Validation(Required=false)]
        public bool? EnableIstioInjection { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable SidecarSet injection.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("EnableSidecarSetInjection")]
        [Validation(Required=false)]
        public bool? EnableSidecarSetInjection { get; set; }

        /// <summary>
        /// <para>The injection version for the namespace. This parameter is valid only during a canary upgrade of the service mesh. If you specify IstioRev, do not specify EnableIstioInjection or EnableSidecarSetInjection.</para>
        /// 
        /// <b>Example:</b>
        /// <para>canary</para>
        /// </summary>
        [NameInMap("IstioRev")]
        [Validation(Required=false)]
        public string IstioRev { get; set; }

        /// <summary>
        /// <para>The namespace.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>default</para>
        /// </summary>
        [NameInMap("Namespace")]
        [Validation(Required=false)]
        public string Namespace { get; set; }

        /// <summary>
        /// <para>The service mesh ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ce2cdbb9d013f447180cf5ca8bb******</para>
        /// </summary>
        [NameInMap("ServiceMeshId")]
        [Validation(Required=false)]
        public string ServiceMeshId { get; set; }

    }

}
