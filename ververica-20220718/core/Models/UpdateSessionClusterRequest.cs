// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ververica20220718.Models
{
    public class UpdateSessionClusterRequest : TeaModel {
        /// <summary>
        /// <para>The data structure representing the session cluster to be updated.</para>
        /// </summary>
        [NameInMap("body")]
        [Validation(Required=false)]
        public SessionCluster Body { get; set; }

    }

}
