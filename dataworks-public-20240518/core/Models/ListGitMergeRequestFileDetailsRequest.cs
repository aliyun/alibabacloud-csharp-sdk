// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class ListGitMergeRequestFileDetailsRequest : TeaModel {
        /// <summary>
        /// <para>The merge request identifier.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example</para>
        /// </summary>
        [NameInMap("GitMergeRequestId")]
        [Validation(Required=false)]
        public string GitMergeRequestId { get; set; }

        /// <summary>
        /// <para>The configuration identifier of the repository to which the merge request belongs.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>8b723a9e8bd443af920b77e39aeb4f63</para>
        /// </summary>
        [NameInMap("GitRepositoryId")]
        [Validation(Required=false)]
        public string GitRepositoryId { get; set; }

        /// <summary>
        /// <para>The comma-separated logical identifiers of the objects. You can specify up to 50 identifiers at a time.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example</para>
        /// </summary>
        [NameInMap("LogicalNames")]
        [Validation(Required=false)]
        public string LogicalNames { get; set; }

        /// <summary>
        /// <para>The workspace identifier used for execution context and permission validation.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>12345</para>
        /// </summary>
        [NameInMap("ProjectId")]
        [Validation(Required=false)]
        public long? ProjectId { get; set; }

    }

}
