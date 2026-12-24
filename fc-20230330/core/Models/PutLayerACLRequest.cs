// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.FC20230330.Models
{
    public class PutLayerACLRequest : TeaModel {
        /// <summary>
        /// <para>Sets the access permissions for the layer. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>1: Public.</description></item>
        /// <item><description>0: Private.
        /// Default value: 0.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("acl")]
        [Validation(Required=false)]
        public string Acl { get; set; }

        /// <term><b>Obsolete</b></term>
        /// 
        /// <summary>
        /// <para>Specifies whether the layer is public. Valid values: true and false.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("public")]
        [Validation(Required=false)]
        [Obsolete]
        public string Public { get; set; }

    }

}
