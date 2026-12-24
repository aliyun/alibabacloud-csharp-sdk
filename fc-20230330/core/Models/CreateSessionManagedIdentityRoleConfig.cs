// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.FC20230330.Models
{
    public class CreateSessionManagedIdentityRoleConfig : TeaModel {
        /// <summary>
        /// <para>The domains eligible for request signing. If omitted or set to null, the platform defaults are used. An empty array disables managed identity signing. Exact domains and wildcard suffixes such as *.aliyuncs.com are supported.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;*.aliyuncs.com&quot;]</para>
        /// </summary>
        [NameInMap("domains")]
        [Validation(Required=false)]
        public List<string> Domains { get; set; }

        /// <summary>
        /// <para>The behavior when managed identity credentials cannot be obtained. Valid values: Block and Allow.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Block</para>
        /// </summary>
        [NameInMap("failStrategy")]
        [Validation(Required=false)]
        public string FailStrategy { get; set; }

        /// <summary>
        /// <para>A JSON object string that further restricts the temporary credentials.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;Version&quot;:&quot;1&quot;,&quot;Statement&quot;:[{&quot;Effect&quot;:&quot;Allow&quot;,&quot;Action&quot;:[&quot;oss:GetObject&quot;],&quot;Resource&quot;:[&quot;acs:oss:<em>:</em>:example-bucket/*&quot;]}]}</para>
        /// </summary>
        [NameInMap("sessionPolicy")]
        [Validation(Required=false)]
        public string SessionPolicy { get; set; }

    }

}
