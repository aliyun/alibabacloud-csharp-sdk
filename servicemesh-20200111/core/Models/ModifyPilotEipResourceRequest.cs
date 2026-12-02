// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Servicemesh20200111.Models
{
    public class ModifyPilotEipResourceRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the Elastic IP Address (EIP) instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>eip-hp36jpqq5eged********</para>
        /// </summary>
        [NameInMap("EipId")]
        [Validation(Required=false)]
        public string EipId { get; set; }

        /// <summary>
        /// <para>The type of pilot to which the EIP is attached. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><c>true</c>: The EIP is attached to a canary pilot. This value is valid only during a canary release.</para>
        /// </description></item>
        /// <item><description><para><c>false</c>: The EIP is attached to a stable pilot.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("IsCanary")]
        [Validation(Required=false)]
        public bool? IsCanary { get; set; }

        /// <summary>
        /// <para>The operation to perform. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><c>UnBindEip</c>: Detach an EIP.</para>
        /// </description></item>
        /// <item><description><para><c>BindEip</c>: Attach an EIP.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>BindEip</para>
        /// </summary>
        [NameInMap("Operation")]
        [Validation(Required=false)]
        public string Operation { get; set; }

        /// <summary>
        /// <para>The Service Mesh instance ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>c1f5a67154bec40629c2698ec********</para>
        /// </summary>
        [NameInMap("ServiceMeshId")]
        [Validation(Required=false)]
        public string ServiceMeshId { get; set; }

    }

}
