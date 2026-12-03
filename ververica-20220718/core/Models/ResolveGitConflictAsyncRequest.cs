// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ververica20220718.Models
{
    public class ResolveGitConflictAsyncRequest : TeaModel {
        /// <summary>
        /// <para>The list of conflicting files. The list must include the resolved file content.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("conflicts")]
        [Validation(Required=false)]
        public List<Conflict> Conflicts { get; set; }

        /// <summary>
        /// <para>The latest commit ID returned in the pull result.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>a1b2c3d4e5f6a7b8c9d0e1f2a3b4c5d6e7f8****</para>
        /// </summary>
        [NameInMap("latestCommitId")]
        [Validation(Required=false)]
        public string LatestCommitId { get; set; }

    }

}
