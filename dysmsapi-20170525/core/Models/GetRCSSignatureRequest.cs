// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dysmsapi20170525.Models
{
    public class GetRCSSignatureRequest : TeaModel {
        /// <summary>
        /// <para>The name of the 5G message signature.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Chinese name example</para>
        /// </summary>
        [NameInMap("SignName")]
        [Validation(Required=false)]
        public string SignName { get; set; }

    }

}
