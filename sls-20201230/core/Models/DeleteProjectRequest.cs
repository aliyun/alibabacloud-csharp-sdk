// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sls20201230.Models
{
    public class DeleteProjectRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether to force delete the project. If this parameter is set to true, the project bypasses the recycle bin and is permanently deleted, skipping the revoke process.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("forceDelete")]
        [Validation(Required=false)]
        public bool? ForceDelete { get; set; }

        /// <summary>
        /// <para>Specifies whether to move the project to the recycle bin.</para>
        /// </summary>
        [NameInMap("moveToRecycleBin")]
        [Validation(Required=false)]
        public bool? MoveToRecycleBin { get; set; }

    }

}
