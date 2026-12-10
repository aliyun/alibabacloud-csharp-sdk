// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ims20190815.Models
{
    public class AddFingerprintToOIDCProviderRequest : TeaModel {
        /// <summary>
        /// <para>The verification fingerprint of the HTTPS CA certificate.</para>
        /// <para>Format: Only letters and digits are allowed.</para>
        /// <para>Length: Up to 128 characters.</para>
        /// 
        /// <b>Example:</b>
        /// <para>902ef2deeb3c5b13ea4c3d5193629309e231****</para>
        /// </summary>
        [NameInMap("Fingerprint")]
        [Validation(Required=false)]
        public string Fingerprint { get; set; }

        /// <summary>
        /// <para>The name of the OIDC IdP.</para>
        /// 
        /// <b>Example:</b>
        /// <para>TestOIDCProvider</para>
        /// </summary>
        [NameInMap("OIDCProviderName")]
        [Validation(Required=false)]
        public string OIDCProviderName { get; set; }

    }

}
