// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class GetModuleConfigStatusShrinkRequest : TeaModel {
        /// <summary>
        /// <para>The list of product modules to query.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("ModuleNames")]
        [Validation(Required=false)]
        public string ModuleNamesShrink { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>127608589417****</para>
        /// </summary>
        [NameInMap("ResourceDirectoryAccountId")]
        [Validation(Required=false)]
        public long? ResourceDirectoryAccountId { get; set; }

    }

}
