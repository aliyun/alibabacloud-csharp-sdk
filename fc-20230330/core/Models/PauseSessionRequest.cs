// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.FC20230330.Models
{
    public class PauseSessionRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether to save only the file system.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("fileSystemOnly")]
        [Validation(Required=false)]
        public string FileSystemOnly { get; set; }

        /// <summary>
        /// <para>The alias or version of the function associated with the session ID to be saved.</para>
        /// 
        /// <b>Example:</b>
        /// <para>aliasName1</para>
        /// </summary>
        [NameInMap("qualifier")]
        [Validation(Required=false)]
        public string Qualifier { get; set; }

    }

}
