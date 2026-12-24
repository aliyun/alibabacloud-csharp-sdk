// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.FC20230330.Models
{
    public class JuiceFsConfig : TeaModel {
        /// <summary>
        /// <para>The custom environment variables.</para>
        /// </summary>
        [NameInMap("envs")]
        [Validation(Required=false)]
        public Dictionary<string, string> Envs { get; set; }

        /// <summary>
        /// <para>The list of JuiceFS mount point configurations, where each item represents the configuration of a mount point.</para>
        /// </summary>
        [NameInMap("mountPoints")]
        [Validation(Required=false)]
        public List<JuiceFsMountConfig> MountPoints { get; set; }

    }

}
