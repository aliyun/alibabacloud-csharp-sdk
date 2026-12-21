// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class GetExtensionRequest : TeaModel {
        /// <summary>
        /// <para>The unique code of the extension. You can obtain the code of a custom extension from PagingInfo.Extensions returned by ListExtensions.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>a12bc3456789426e9f013ab456789def</para>
        /// </summary>
        [NameInMap("ExtensionCode")]
        [Validation(Required=false)]
        public string ExtensionCode { get; set; }

    }

}
