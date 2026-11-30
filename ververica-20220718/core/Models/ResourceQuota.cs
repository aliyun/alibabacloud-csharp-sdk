// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ververica20220718.Models
{
    public class ResourceQuota : TeaModel {
        /// <summary>
        /// <para>The allocated resources.</para>
        /// </summary>
        [NameInMap("limit")]
        [Validation(Required=false)]
        public ResourceSpec Limit { get; set; }

        /// <summary>
        /// <para>The guaranteed resources.</para>
        /// </summary>
        [NameInMap("request")]
        [Validation(Required=false)]
        public ResourceSpec Request { get; set; }

        /// <summary>
        /// <para>The used resources.</para>
        /// </summary>
        [NameInMap("used")]
        [Validation(Required=false)]
        public ResourceSpec Used { get; set; }

    }

}
