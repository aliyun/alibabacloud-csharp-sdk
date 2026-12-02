// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Servicemesh20200111.Models
{
    public class RevokeKubeconfigRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether to return a Kubeconfig for internal access. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><c>true</c>: Returns the Kubeconfig for internal access.</para>
        /// </description></item>
        /// <item><description><para><c>false</c>: Returns the Kubeconfig for Internet access.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("PrivateIpAddress")]
        [Validation(Required=false)]
        public bool? PrivateIpAddress { get; set; }

        /// <summary>
        /// <para>The ID of the Service Mesh instance.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cf08a11940e8c46c48bc791fcdb3****</para>
        /// </summary>
        [NameInMap("ServiceMeshId")]
        [Validation(Required=false)]
        public string ServiceMeshId { get; set; }

    }

}
