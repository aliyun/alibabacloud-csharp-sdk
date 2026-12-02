// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class WriteEntityPortraitResponseBody : TeaModel {
        /// <summary>
        /// <para>The cognitive dimension identifier.</para>
        /// 
        /// <b>Example:</b>
        /// <para>infrastructure</para>
        /// </summary>
        [NameInMap("dimension")]
        [Validation(Required=false)]
        public string Dimension { get; set; }

        /// <summary>
        /// <para>The material type.</para>
        /// 
        /// <b>Example:</b>
        /// <para>inspection</para>
        /// </summary>
        [NameInMap("kind")]
        [Validation(Required=false)]
        public string Kind { get; set; }

        /// <summary>
        /// <para>The workspace.</para>
        /// 
        /// <b>Example:</b>
        /// <para>prod-cn-beijing</para>
        /// </summary>
        [NameInMap("workspace")]
        [Validation(Required=false)]
        public string Workspace { get; set; }

    }

}
