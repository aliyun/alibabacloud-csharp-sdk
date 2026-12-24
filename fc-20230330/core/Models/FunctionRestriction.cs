// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.FC20230330.Models
{
    public class FunctionRestriction : TeaModel {
        /// <summary>
        /// <para>Specifies whether invocations are disabled.</para>
        /// </summary>
        [NameInMap("disable")]
        [Validation(Required=false)]
        public bool? Disable { get; set; }

        /// <summary>
        /// <para>The last modification time of the function invocation limit configuration.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-10-01T10:00:00Z</para>
        /// </summary>
        [NameInMap("lastModifiedTime")]
        [Validation(Required=false)]
        public string LastModifiedTime { get; set; }

        /// <summary>
        /// <para>The reason for disabling function invocations.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Function invocation is disabled.</para>
        /// </summary>
        [NameInMap("reason")]
        [Validation(Required=false)]
        public string Reason { get; set; }

    }

}
