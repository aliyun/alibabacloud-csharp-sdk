// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Servicemesh20200111.Models
{
    public class UpdateMeshMultiClusterNetworkRequest : TeaModel {
        /// <summary>
        /// <para>A map that contains the network partition configurations for multiple Kubernetes clusters. The key is the cluster ID and the value is the network partition configuration.</para>
        /// </summary>
        [NameInMap("MultiClusterNetworks")]
        [Validation(Required=false)]
        public Dictionary<string, MultiClusterNetworksValue> MultiClusterNetworks { get; set; }

        /// <summary>
        /// <para>The ID of the Service Mesh instance.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cb8963379255149cb98c8686f274x****</para>
        /// </summary>
        [NameInMap("ServiceMeshId")]
        [Validation(Required=false)]
        public string ServiceMeshId { get; set; }

    }

}
