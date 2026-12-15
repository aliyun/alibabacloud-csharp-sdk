// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sls20201230.Models
{
    public class DeleteSourceModelResponseBody : TeaModel {
        /// <summary>
        /// <para>The status of the call result. If the deletion is successful, success is returned. After the model is deleted, the model data of the project is no longer available, but you can recreate it. If no model has been created for the project, this operation returns 404.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("status")]
        [Validation(Required=false)]
        public string Status { get; set; }

    }

}
