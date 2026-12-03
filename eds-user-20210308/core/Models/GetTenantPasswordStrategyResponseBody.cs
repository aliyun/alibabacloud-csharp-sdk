// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Eds_user20210308.Models
{
    public class GetTenantPasswordStrategyResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of alternative characters in the password policy.</para>
        /// </summary>
        [NameInMap("AlternativeChars")]
        [Validation(Required=false)]
        public List<string> AlternativeChars { get; set; }

        /// <summary>
        /// <para>The password length required by the password policy.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PasswordLength")]
        [Validation(Required=false)]
        public string PasswordLength { get; set; }

        /// <summary>
        /// <para>The unique ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1CBAFFAB-B697-4049-A9B1-67E1FC5F****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
