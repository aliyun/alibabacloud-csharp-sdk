// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sls20201230.Models
{
    public class CreateSourceModelResponseBody : TeaModel {
        /// <summary>
        /// <para>The status of the call result. If the request is accepted, the value is fixed to success. Modeling is an asynchronous process. A return value of success only indicates that the task has been submitted. To check whether the model is ready, call GetSourceModelStatus.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("status")]
        [Validation(Required=false)]
        public string Status { get; set; }

    }

}
