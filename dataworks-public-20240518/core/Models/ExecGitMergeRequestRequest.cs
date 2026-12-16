// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class ExecGitMergeRequestRequest : TeaModel {
        /// <summary>
        /// <para>The repository configuration identifier of the merge request.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>8b723a9e8bd443af920b77e39aeb4f63</para>
        /// </summary>
        [NameInMap("GitRepositoryId")]
        [Validation(Required=false)]
        public string GitRepositoryId { get; set; }

        /// <summary>
        /// <para>The resource identifier.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example</para>
        /// </summary>
        [NameInMap("Id")]
        [Validation(Required=false)]
        public string Id { get; set; }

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
