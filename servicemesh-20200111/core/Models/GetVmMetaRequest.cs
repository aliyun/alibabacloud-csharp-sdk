// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Servicemesh20200111.Models
{
    public class GetVmMetaRequest : TeaModel {
        /// <summary>
        /// <para>The namespace. This parameter takes effect only when both the namespace and the service account are specified. Otherwise, it is ignored.</para>
        /// 
        /// <b>Example:</b>
        /// <para>hello</para>
        /// </summary>
        [NameInMap("Namespace")]
        [Validation(Required=false)]
        public string Namespace { get; set; }

        /// <summary>
        /// <para>The service account. This parameter takes effect only when both the namespace and the service account are specified. Otherwise, it is ignored.</para>
        /// 
        /// <b>Example:</b>
        /// <para>http-sa</para>
        /// </summary>
        [NameInMap("ServiceAccount")]
        [Validation(Required=false)]
        public string ServiceAccount { get; set; }

        /// <summary>
        /// <para>The ID of the Service Mesh (ASM) instance.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ce51a7de4a5144db88a864ed91****</para>
        /// </summary>
        [NameInMap("ServiceMeshId")]
        [Validation(Required=false)]
        public string ServiceMeshId { get; set; }

        /// <summary>
        /// <para>The trust domain. If both the namespace and the service account are specified, the default value is cluster.local. Otherwise, this parameter is ignored.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cluster.local</para>
        /// </summary>
        [NameInMap("TrustDomain")]
        [Validation(Required=false)]
        public string TrustDomain { get; set; }

    }

}
