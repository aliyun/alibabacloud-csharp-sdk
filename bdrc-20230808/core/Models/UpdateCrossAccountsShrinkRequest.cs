// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.BDRC20230808.Models
{
    public class UpdateCrossAccountsShrinkRequest : TeaModel {
        /// <summary>
        /// <para>The cross-account management relationships to add.</para>
        /// </summary>
        [NameInMap("CreateTargets")]
        [Validation(Required=false)]
        public string CreateTargetsShrink { get; set; }

        /// <summary>
        /// <para>The cross-account management relationships to remove.</para>
        /// </summary>
        [NameInMap("DeleteTargets")]
        [Validation(Required=false)]
        public string DeleteTargetsShrink { get; set; }

    }

}
