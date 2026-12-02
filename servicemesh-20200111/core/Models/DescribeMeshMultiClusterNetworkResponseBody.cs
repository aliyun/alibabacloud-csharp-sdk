// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Servicemesh20200111.Models
{
    public class DescribeMeshMultiClusterNetworkResponseBody : TeaModel {
        /// <summary>
        /// <para>The network partition configurations for multiple Kubernetes clusters. The key is the cluster ID, and the value is the network partition configuration for the cluster.</para>
        /// </summary>
        [NameInMap("MultiClusterNetworks")]
        [Validation(Required=false)]
        public Dictionary<string, MultiClusterNetworksValue> MultiClusterNetworks { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>71680038-8009-5073-B43E-C057E9******</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
