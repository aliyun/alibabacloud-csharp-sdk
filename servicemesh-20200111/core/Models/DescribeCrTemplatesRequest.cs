// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Servicemesh20200111.Models
{
    public class DescribeCrTemplatesRequest : TeaModel {
        /// <summary>
        /// <para>The Istio version that the service mesh uses.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>v1.18.0.160-gcc1f41cd-aliyun</para>
        /// </summary>
        [NameInMap("IstioVersion")]
        [Validation(Required=false)]
        public string IstioVersion { get; set; }

        /// <summary>
        /// <para>The type of Istio resource for which you want to obtain common templates. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>AuthorizationPolicy</para>
        /// </description></item>
        /// <item><description><para>RequestAuthentication</para>
        /// </description></item>
        /// <item><description><para>PeerAuthentication</para>
        /// </description></item>
        /// <item><description><para>WorkloadGroup</para>
        /// </description></item>
        /// <item><description><para>WorkloadEntry</para>
        /// </description></item>
        /// <item><description><para>Sidecar</para>
        /// </description></item>
        /// <item><description><para>EnvoyFilter</para>
        /// </description></item>
        /// <item><description><para>ServiceEntry</para>
        /// </description></item>
        /// <item><description><para>Gateway</para>
        /// </description></item>
        /// <item><description><para>DestinationRule</para>
        /// </description></item>
        /// <item><description><para>VirtualService</para>
        /// </description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>VirtualService</para>
        /// </summary>
        [NameInMap("Kind")]
        [Validation(Required=false)]
        public string Kind { get; set; }

    }

}
