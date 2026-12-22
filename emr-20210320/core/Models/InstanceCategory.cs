// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Emr20210320.Models
{
    public class InstanceCategory : TeaModel {
        /// <summary>
        /// <para>The default value.</para>
        /// 
        /// <b>Example:</b>
        /// <para>CLUSTER</para>
        /// </summary>
        [NameInMap("DefaultValue")]
        [Validation(Required=false)]
        public string DefaultValue { get; set; }

        /// <summary>
        /// <para>The list of applicable instance families.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;BIG_DATA&quot;]</para>
        /// </summary>
        [NameInMap("Keys")]
        [Validation(Required=false)]
        public List<string> Keys { get; set; }

        /// <summary>
        /// <para>The list of deployment set strategies available for these instance families.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;CLUSTER&quot;]</para>
        /// </summary>
        [NameInMap("Values")]
        [Validation(Required=false)]
        public List<string> Values { get; set; }

    }

}
