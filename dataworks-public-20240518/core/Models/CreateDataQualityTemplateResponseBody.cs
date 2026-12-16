// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class CreateDataQualityTemplateResponseBody : TeaModel {
        /// <summary>
        /// <para>The ID of the created rule template. If <c>identity</c> is specified in <c>Spec</c>, this identifier is returned. The format of a system-generated template ID is <c>USER_DEFINED:&lt;number&gt;</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>USER_DEFINED:2001</para>
        /// </summary>
        [NameInMap("Id")]
        [Validation(Required=false)]
        public string Id { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0bc14115***159376359</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
