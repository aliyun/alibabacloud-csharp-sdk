// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class UpdateAutoMvProjectRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether to enable automatic materialized views. Default value: false, which indicates that automatic materialized views are disabled.</para>
        /// </summary>
        [NameInMap("enable")]
        [Validation(Required=false)]
        public bool? Enable { get; set; }

        /// <summary>
        /// <para>The storage quota for automatic materialized views, in GB. If this parameter is omitted or set to -1, the existing quota is not adjusted.</para>
        /// 
        /// <b>Example:</b>
        /// <para>100</para>
        /// </summary>
        [NameInMap("storageSize")]
        [Validation(Required=false)]
        public long? StorageSize { get; set; }

    }

}
