// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class DisableProjectExtensionResponseBody : TeaModel {
        /// <summary>
        /// <para>The request ID of the operation. This operation does not return the extension list. You can call ListEnabledExtensionsForProject to verify the result.</para>
        /// 
        /// <b>Example:</b>
        /// <para>4BFA702A-9F6B-4ACF-81B5-0E6EF10EE824</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
