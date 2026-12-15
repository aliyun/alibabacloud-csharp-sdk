// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sls20201230.Models
{
    public class PutCnameResponseBody : TeaModel {
        /// <summary>
        /// <para>The unique identifier of the associated certificate in Alibaba Cloud Certificate Management Service. This parameter is returned only when the managed certificate is associated through <c>certIdentifier</c> in the current request. In other modes, an empty JSON object <c>{}</c> is returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>12345678-cn-hangzhou</para>
        /// </summary>
        [NameInMap("certIdentifier")]
        [Validation(Required=false)]
        public string CertIdentifier { get; set; }

    }

}
