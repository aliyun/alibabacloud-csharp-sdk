// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dms20250414.Models
{
    public class DataMountInfo : TeaModel {
        /// <summary>
        /// <para>The name of the mount directory. The actual mount path is prefixed with /Workspace/data/.</para>
        /// </summary>
        [NameInMap("MountFolderName")]
        [Validation(Required=false)]
        public string MountFolderName { get; set; }

        /// <summary>
        /// <para>The name of the OSS bucket.</para>
        /// </summary>
        [NameInMap("OssBucket")]
        [Validation(Required=false)]
        public string OssBucket { get; set; }

        /// <summary>
        /// <para>The prefix. If this parameter is not specified, the root directory is used.</para>
        /// </summary>
        [NameInMap("Prefix")]
        [Validation(Required=false)]
        public string Prefix { get; set; }

        /// <summary>
        /// <para>Whether to mount the data volume as read-only.</para>
        /// <para>Default value: false.</para>
        /// </summary>
        [NameInMap("ReadOnly")]
        [Validation(Required=false)]
        public bool? ReadOnly { get; set; }

    }

}
