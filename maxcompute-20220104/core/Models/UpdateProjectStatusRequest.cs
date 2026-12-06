// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class UpdateProjectStatusRequest : TeaModel {
        /// <summary>
        /// <para>The target status of the project. Set this parameter to READONLY to set the project to read-only. Set this parameter to AVAILABLE to restore a user-frozen project. If you specify FROZEN, the project is frozen by the user and the status is recorded as FROZEN_BY_USER. You cannot use this API operation to unfreeze a project that is frozen by the system.</para>
        /// 
        /// <b>Example:</b>
        /// <para>READONLY</para>
        /// </summary>
        [NameInMap("status")]
        [Validation(Required=false)]
        public string Status { get; set; }

    }

}
