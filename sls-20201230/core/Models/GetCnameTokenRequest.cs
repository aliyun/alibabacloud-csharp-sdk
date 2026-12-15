// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sls20201230.Models
{
    public class GetCnameTokenRequest : TeaModel {
        /// <summary>
        /// <para>The custom domain name for which you want to query the verification token. Only standard lowercase ASCII domain names are supported. Uppercase letters and trailing periods (<c>.</c>) are not supported.</para>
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
