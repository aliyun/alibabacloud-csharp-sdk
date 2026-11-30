// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ververica20220718.Models
{
    public class ValidateDeploymentDraftAsyncRequest : TeaModel {
        /// <summary>
        /// <para>The job draft parameter object.</para>
        /// </summary>
        [NameInMap("body")]
        [Validation(Required=false)]
        public DraftValidateParams Body { get; set; }

    }

}
