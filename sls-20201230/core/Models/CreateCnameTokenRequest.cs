// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sls20201230.Models
{
    public class CreateCnameTokenRequest : TeaModel {
        /// <summary>
        /// <para>The custom domain name for which ownership is to be verified.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>logs.example.com</para>
        /// </summary>
        [NameInMap("cname")]
        [Validation(Required=false)]
        public string Cname { get; set; }

    }

}
