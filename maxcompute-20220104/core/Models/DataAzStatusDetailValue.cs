// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class DataAzStatusDetailValue : TeaModel {
        /// <summary>
        /// <para>The storage disaster recovery status of the zone. The valid values are the same as those of drStatus.</para>
        /// 
        /// <b>Example:</b>
        /// <para>inuse</para>
        /// </summary>
        [NameInMap("storageAzStatus")]
        [Validation(Required=false)]
        public string StorageAzStatus { get; set; }

        /// <summary>
        /// <para>The compute disaster recovery status of the zone. If the status is enabled, inuse is returned. Otherwise, this field is empty.</para>
        /// 
        /// <b>Example:</b>
        /// <para>inuse</para>
        /// </summary>
        [NameInMap("computeAzStatus")]
        [Validation(Required=false)]
        public string ComputeAzStatus { get; set; }

    }

}
