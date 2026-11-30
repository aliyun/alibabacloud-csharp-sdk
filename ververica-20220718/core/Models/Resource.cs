// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ververica20220718.Models
{
    public class Resource : TeaModel {
        /// <summary>
        /// <para>The specification configuration of the elastic resource.</para>
        /// </summary>
        [NameInMap("elasticResource")]
        [Validation(Required=false)]
        public ResourceSpec ElasticResource { get; set; }

        /// <summary>
        /// <para>The fixed resource.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("fixedResource")]
        [Validation(Required=false)]
        public ResourceSpec FixedResource { get; set; }

    }

}
