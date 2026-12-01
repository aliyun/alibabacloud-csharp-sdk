// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.VpcIpam20230228.Models
{
    public class CreateIpamResponseBody : TeaModel {
        /// <summary>
        /// <para>The ID of the default resource discovery association.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ipam-res-disco-assoc-jt5fac8twugdbbgip****</para>
        /// </summary>
        [NameInMap("DefaultResourceDiscoveryAssociationId")]
        [Validation(Required=false)]
        public string DefaultResourceDiscoveryAssociationId { get; set; }

        /// <summary>
        /// <para>The instance ID of the default resource discovery.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ipam-res-disco-jt5f2af2u6nk2z321****</para>
        /// </summary>
        [NameInMap("DefaultResourceDiscoveryId")]
        [Validation(Required=false)]
        public string DefaultResourceDiscoveryId { get; set; }

        /// <summary>
        /// <para>The instance ID of the IPAM.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ipam-ccxbnsbhew0d6t****</para>
        /// </summary>
        [NameInMap("IpamId")]
        [Validation(Required=false)]
        public string IpamId { get; set; }

        /// <summary>
        /// <para>The ID of the default private IPAM scope created by the system after the IPAM instance is created.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ipam-scope-8wiontzmiy6cg0****</para>
        /// </summary>
        [NameInMap("PrivateDefaultScopeId")]
        [Validation(Required=false)]
        public string PrivateDefaultScopeId { get; set; }

        /// <summary>
        /// <para>The ID of the default public IPAM scope created by the system after the IPAM instance is created.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ipam-scope-r5c5c7bmym1brc****</para>
        /// </summary>
        [NameInMap("PublicDefaultScopeId")]
        [Validation(Required=false)]
        public string PublicDefaultScopeId { get; set; }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0ED8D006-F706-4D23-88ED-E11ED39DCAC0</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The number of resource discovery associations.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("ResourceDiscoveryAssociationCount")]
        [Validation(Required=false)]
        public int? ResourceDiscoveryAssociationCount { get; set; }

    }

}
