// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Servicemesh20200111.Models
{
    public class DeleteServiceMeshRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether to force delete the ASM instance. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><c>true</c>: Force deletes the ASM instance.</para>
        /// </description></item>
        /// <item><description><para><c>false</c>: Does not force delete the ASM instance.</para>
        /// </description></item>
        /// </list>
        /// <para>Default value: false.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("Force")]
        [Validation(Required=false)]
        public bool? Force { get; set; }

        /// <summary>
        /// <para>A JSON string that can be parsed into an array of strings. The array contains the instance IDs of the resources to retain when you delete the Service Mesh instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot; lb-bp1fxvl3q8akbj6m*****&quot;, &quot;lb-bp1hoxkolggdw0y3*****&quot;]</para>
        /// </summary>
        [NameInMap("RetainResources")]
        [Validation(Required=false)]
        public string RetainResources { get; set; }

        /// <summary>
        /// <para>The Service Mesh instance ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>c08ba3fd1e6484b0f8cc1ad8fe10d****</para>
        /// </summary>
        [NameInMap("ServiceMeshId")]
        [Validation(Required=false)]
        public string ServiceMeshId { get; set; }

    }

}
