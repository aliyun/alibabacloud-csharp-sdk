// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Smc20190601.Models
{
    public class CutOverReplicationJobRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the incremental migration job.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>j-bp1fnx5y3djc4cop****</para>
        /// </summary>
        [NameInMap("JobId")]
        [Validation(Required=false)]
        public string JobId { get; set; }

        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public long? OwnerId { get; set; }

        [NameInMap("ResourceOwnerAccount")]
        [Validation(Required=false)]
        public string ResourceOwnerAccount { get; set; }

        /// <summary>
        /// <para>Specifies whether to perform a final full data migration. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>true: Performs a final full data migration.</para>
        /// </description></item>
        /// <item><description><para>false: Does not perform a final full data migration.</para>
        /// </description></item>
        /// </list>
        /// <para>Default value: false.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("SyncData")]
        [Validation(Required=false)]
        public bool? SyncData { get; set; }

    }

}
