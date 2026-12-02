// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Servicemesh20200111.Models
{
    public class DescribeCensRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the Service Mesh (ASM) instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ce134b0727aa2492db69f6c3880e1****</para>
        /// </summary>
        [NameInMap("ServiceMeshId")]
        [Validation(Required=false)]
        public string ServiceMeshId { get; set; }

    }

}
