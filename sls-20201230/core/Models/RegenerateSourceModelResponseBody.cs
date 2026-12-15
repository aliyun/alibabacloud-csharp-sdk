// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sls20201230.Models
{
    public class RegenerateSourceModelResponseBody : TeaModel {
        /// <summary>
        /// <para>The status of the operation. If the request is accepted, success is returned. Regeneration is an asynchronous process. A success response only indicates that the task has been submitted. To check whether the model is ready, call GetSourceModelStatus.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("status")]
        [Validation(Required=false)]
        public string Status { get; set; }

    }

}
