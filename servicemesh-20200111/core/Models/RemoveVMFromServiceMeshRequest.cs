// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Servicemesh20200111.Models
{
    public class RemoveVMFromServiceMeshRequest : TeaModel {
        /// <summary>
        /// <para>The virtual machine ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>i-2ze90ts4edj3650****</para>
        /// </summary>
        [NameInMap("EcsId")]
        [Validation(Required=false)]
        public string EcsId { get; set; }

        /// <summary>
        /// <para>The service mesh ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ccb37ff104caf419fbf48fb38e6f3****</para>
        /// </summary>
        [NameInMap("ServiceMeshId")]
        [Validation(Required=false)]
        public string ServiceMeshId { get; set; }

    }

}
