// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Waf_openapi20190910.Models
{
    public class CreateDomainResponseBody : TeaModel {
        /// <summary>
        /// <para>The CNAME address assigned by WAF to the domain name.</para>
        /// <remarks>
        /// <para>This parameter is returned only when the domain name is added to WAF in CNAME mode, which means the <b>AccessType</b> request parameter is set to <b>waf-cloud-dns</b>.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>mmspx7qhfvnfzggheh1g2wnbhog66vcv.****.com</para>
        /// </summary>
        [NameInMap("Cname")]
        [Validation(Required=false)]
        public string Cname { get; set; }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>D7861F61-5B61-46CE-A47C-6B19****5EB0</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
