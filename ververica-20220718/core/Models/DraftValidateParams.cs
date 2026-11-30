// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ververica20220718.Models
{
    public class DraftValidateParams : TeaModel {
        /// <summary>
        /// <para>The ID of the job draft to be validated.</para>
        /// 
        /// <b>Example:</b>
        /// <para>c84d73be-40ad-4627-8bdd-fa1eba51b234</para>
        /// </summary>
        [NameInMap("deploymentDraftId")]
        [Validation(Required=false)]
        public string DeploymentDraftId { get; set; }

        /// <summary>
        /// <para>The name of the deployment target used for validation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test-dt</para>
        /// </summary>
        [NameInMap("deploymentTargetName")]
        [Validation(Required=false)]
        public string DeploymentTargetName { get; set; }

    }

}
