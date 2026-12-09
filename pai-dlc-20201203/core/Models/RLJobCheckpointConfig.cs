// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Pai_dlc20201203.Models
{
    public class RLJobCheckpointConfig : TeaModel {
        /// <summary>
        /// <para>The absolute path in the working container, which must be located in a read/write data source mount directory.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>/mnt/output</para>
        /// </summary>
        [NameInMap("Path")]
        [Validation(Required=false)]
        public string Path { get; set; }

        /// <summary>
        /// <para>The checkpoint save interval. A value of -1 disables this feature, and a positive integer specifies that a checkpoint is saved every N training steps.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("SaveIntervalSteps")]
        [Validation(Required=false)]
        public int? SaveIntervalSteps { get; set; }

    }

}
