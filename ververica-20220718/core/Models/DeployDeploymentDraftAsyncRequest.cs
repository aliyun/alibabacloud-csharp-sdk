// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ververica20220718.Models
{
    public class DeployDeploymentDraftAsyncRequest : TeaModel {
        /// <summary>
        /// <para>The job draft and deployment stage information.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("body")]
        [Validation(Required=false)]
        public DraftDeployParams Body { get; set; }

    }

}
