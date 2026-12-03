// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dm20151123.Models
{
    public class CreateDomainRequest : TeaModel {
        /// <summary>
        /// <para>The domain name. The value must be 1 to 50 characters in length and can contain digits, uppercase letters, lowercase letters, periods (.), and hyphens (-).</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sub.example.com</para>
        /// </summary>
        [NameInMap("DomainName")]
        [Validation(Required=false)]
        public string DomainName { get; set; }

        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public long? OwnerId { get; set; }

        [NameInMap("ResourceOwnerAccount")]
        [Validation(Required=false)]
        public string ResourceOwnerAccount { get; set; }

        [NameInMap("ResourceOwnerId")]
        [Validation(Required=false)]
        public long? ResourceOwnerId { get; set; }

        /// <summary>
        /// <para>The selector field in the DomainKeys Identified Mail (DKIM) protocol, which is used to identify a specific public key.
        /// Leave this parameter empty. The system automatically generates a value based on the cluster information.
        /// If you manually specify a value, for example, if the sending domain name is sub.example.com and the dkimSelector is set to default, the host record is default._domainkey.sub.</para>
        /// <para>Constraints:</para>
        /// <ol>
        /// <item><description>The value can be up to 60 characters in length.</description></item>
        /// <item><description>The value must consist of visible characters.</description></item>
        /// <item><description>The value cannot start with a hyphen (-).</description></item>
        /// <item><description>The value cannot end with a hyphen (-).</description></item>
        /// <item><description>The value cannot contain the following characters: _ :;/!*~.@#$%^&amp;()+=[{]}|?&lt;&gt;,&quot;&quot;\</description></item>
        /// </ol>
        /// 
        /// <b>Example:</b>
        /// <para>default</para>
        /// </summary>
        [NameInMap("dkimSelector")]
        [Validation(Required=false)]
        public string DkimSelector { get; set; }

    }

}
